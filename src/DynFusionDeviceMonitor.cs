using System;
using System.Collections.Generic;
using System.Linq;
using Crestron.SimplSharp;
using PepperDash.Core;
using PepperDash.Core.Logging;
using PepperDash.Essentials.Core;
using PepperDash.Essentials.Plugins.Config;

namespace PepperDash.Essentials.Plugins
{
	/// <summary>
	/// Device monitoring ported from DynFusion. SIMPL reports each device on its input join
	/// (digital high = online, digital low or any serial = start or restart the timeout). If the
	/// timeout expires once the device is in warning, twice and it is in error. Each device's
	/// name (serial), status (analog) and OK state (digital) go back to SIMPL on its output join,
	/// and devices marked for room health drive the Fusion room error message.
	/// </summary>
	public class DynFusionDeviceMonitor
	{
		private readonly IKeyed _parent;
		private readonly Dictionary<uint, DynFusionMonitoredDevice> _devices = new Dictionary<uint, DynFusionMonitoredDevice>();

		/// <summary>
		/// Devices keyed by input join.
		/// </summary>
		public IReadOnlyDictionary<uint, DynFusionMonitoredDevice> Devices => _devices;

		/// <summary>
		/// The current room-health message ("0:Room OK" or "3: Error! name1,name2 offline.").
		/// </summary>
		public string RoomHealthMessage { get; private set; }

		/// <summary>
		/// Raised when <see cref="RoomHealthMessage"/> changes.
		/// </summary>
		public event EventHandler<string> RoomHealthMessageChanged;

		public DynFusionDeviceMonitor(IKeyed parent, DeviceMonitorConfig config)
		{
			_parent = parent;

			if (config?.Devices == null)
			{
				return;
			}

			foreach (var deviceConfig in config.Devices)
			{
				if (deviceConfig == null)
				{
					continue;
				}

				var inputJoin = DeviceMonitorRules.ResolveInputJoin(deviceConfig.InputJoin, deviceConfig.JoinNumber);
				if (inputJoin == 0)
				{
					_parent.LogError("Device Monitor device {name} has no join number in config", deviceConfig.Name);
					continue;
				}

				if (_devices.ContainsKey(inputJoin))
				{
					_parent.LogError("Device Monitor device {name}: input join {join} is already used", deviceConfig.Name, inputJoin);
					continue;
				}

				var outputJoin = DeviceMonitorRules.ResolveOutputJoin(deviceConfig.OutputJoin, inputJoin);
				var timeoutSeconds = DeviceMonitorRules.ResolveTimeoutSeconds(deviceConfig.Timeout, config.DefaultTimeout);

				var device = new DynFusionMonitoredDevice(deviceConfig.Name ?? string.Empty, inputJoin, outputJoin,
					deviceConfig.UseInRoomHealth, timeoutSeconds, OnDeviceStatusChanged);

				_devices.Add(inputJoin, device);
				_parent.LogDebug("Device Monitor created {name} in:{input} out:{output} timeout:{timeout}s roomHealth:{roomHealth}",
					device.Name, inputJoin, outputJoin, timeoutSeconds, device.UseInRoomHealth);
			}
		}

		/// <summary>
		/// Starts monitoring: every device starts as if it had just reported offline (DynFusion behaviour).
		/// </summary>
		public void Start()
		{
			foreach (var device in _devices.Values)
			{
				device.ReportOffline();
			}

			UpdateRoomHealth();
		}

		/// <summary>
		/// Digital report from SIMPL on an input join.
		/// </summary>
		public void DeviceOnline(uint inputJoin, bool online)
		{
			if (!_devices.TryGetValue(inputJoin, out var device))
			{
				return;
			}

			if (online)
			{
				device.ReportOnline();
			}
			else
			{
				device.ReportOffline();
			}
		}

		/// <summary>
		/// Serial heartbeat from SIMPL on an input join (DynFusion treats any serial as a restart of the timeout).
		/// </summary>
		public void DeviceHeartbeat(uint inputJoin)
		{
			DeviceOnline(inputJoin, false);
		}

		private void OnDeviceStatusChanged(DynFusionMonitoredDevice device)
		{
			_parent.LogDebug("Device Monitor {name} status {status}", device.Name, device.Status);
			UpdateRoomHealth();
		}

		private void UpdateRoomHealth()
		{
			var message = DeviceMonitorRules.BuildRoomHealthMessage(
				_devices.Values.Select(d => (d.Name, d.UseInRoomHealth, d.Status)));
			if (message == RoomHealthMessage)
			{
				return;
			}

			RoomHealthMessage = message;
			RoomHealthMessageChanged?.Invoke(this, message);
		}
	}

	/// <summary>
	/// One monitored device.
	/// </summary>
	public class DynFusionMonitoredDevice
	{
		private readonly Action<DynFusionMonitoredDevice> _statusChanged;
		private readonly object _lock = new object();
		private CTimer _timer;

		public string Name { get; }
		public uint InputJoin { get; }
		public uint OutputJoin { get; }
		public bool UseInRoomHealth { get; }
		public int TimeoutSeconds { get; }
		public DeviceMonitorStatus Status { get; private set; }

		public StringFeedback NameFeedback { get; }
		public IntFeedback StatusFeedback { get; }
		public BoolFeedback OkFeedback { get; }

		public DynFusionMonitoredDevice(string name, uint inputJoin, uint outputJoin, bool useInRoomHealth,
			int timeoutSeconds, Action<DynFusionMonitoredDevice> statusChanged)
		{
			Name = name;
			InputJoin = inputJoin;
			OutputJoin = outputJoin;
			UseInRoomHealth = useInRoomHealth;
			TimeoutSeconds = timeoutSeconds;
			Status = DeviceMonitorStatus.Unknown;
			_statusChanged = statusChanged;

			NameFeedback = new StringFeedback(() => Name);
			StatusFeedback = new IntFeedback(() => (int)Status);
			OkFeedback = new BoolFeedback(() => Status == DeviceMonitorStatus.Ok);

			// Essentials feedbacks cache their value and report nothing until FireUpdate is called.
			// The name never changes, so without this SIMPL would only ever receive an empty name.
			NameFeedback.FireUpdate();
			StatusFeedback.FireUpdate();
			OkFeedback.FireUpdate();
		}

		/// <summary>
		/// DynFusion "startTimer": status OK, then the timeout (re)starts.
		/// </summary>
		public void ReportOffline()
		{
			lock (_lock)
			{
				SetStatus(DeviceMonitorStatus.Ok);
				_timer?.Dispose();
				_timer = new CTimer(OnTimerExpired, TimeoutSeconds * 1000L);
			}
		}

		/// <summary>
		/// DynFusion "stopTimer": status OK, timeout stopped.
		/// </summary>
		public void ReportOnline()
		{
			lock (_lock)
			{
				SetStatus(DeviceMonitorStatus.Ok);
				_timer?.Dispose();
				_timer = null;
			}
		}

		private void OnTimerExpired(object unused)
		{
			lock (_lock)
			{
				var next = DeviceMonitorRules.StatusAfterTimeout(Status);
				SetStatus(next);
				if (next == DeviceMonitorStatus.Warning)
				{
					_timer?.Dispose();
					_timer = new CTimer(OnTimerExpired, TimeoutSeconds * 1000L);
				}
			}
		}

		private void SetStatus(DeviceMonitorStatus status)
		{
			if (Status == status)
			{
				return;
			}

			Status = status;
			StatusFeedback.FireUpdate();
			OkFeedback.FireUpdate();
			_statusChanged?.Invoke(this);
		}
	}
}
