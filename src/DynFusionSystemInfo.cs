using System;
using System.Collections.Generic;
using System.Linq;
using Crestron.SimplSharp;
using Crestron.SimplSharpPro.Diagnostics;
using PepperDash.Core;
using PepperDash.Core.Logging;
using PepperDash.Essentials.Core;
using PepperDash.Essentials.Plugins.Config;

namespace PepperDash.Essentials.Plugins
{
	/// <summary>
	/// Processor and program information ported from DynFusion. Each configured field is published
	/// on two feedbacks: <see cref="DynFusionSystemInfoField.FusionFeedback"/> (raw value, for the
	/// Fusion user-defined serial attribute) and <see cref="DynFusionSystemInfoField.SimplFeedback"/>
	/// (for the SIMPL serial join; "Label: value" when formatData is on, for processor fields only,
	/// as DynFusion showed them). Uptime and program information refresh every five minutes.
	/// </summary>
	public class DynFusionSystemInfo : IDisposable
	{
		public const long PollIntervalMs = 300000;
		public const int MaxProgramSlots = 10;

		private readonly IKeyed _parent;
		private readonly SystemInfoConfig _config;
		private readonly List<DynFusionSystemInfoField> _fields = new List<DynFusionSystemInfoField>();
		private readonly Dictionary<string, DynFusionSystemInfoField> _byKey = new Dictionary<string, DynFusionSystemInfoField>();
		private CTimer _systemUptimeTimer;
		private CTimer _programInfoTimer;

		public IReadOnlyList<DynFusionSystemInfoField> Fields => _fields;

		public DynFusionSystemInfo(IKeyed parent, SystemInfoConfig config)
		{
			_parent = parent;
			_config = config;
			if (config == null)
			{
				return;
			}

			// Processor fields, labelled with DynFusion's property names so SIMPL text is unchanged.
			AddField("SystemUptime", config.SystemUptime, config.FormatData);
			AddField("FirmwareVersion", config.FirmwareVersion, config.FormatData);
			AddField("FirmwareDate", config.FirmwareDate, config.FormatData);
			AddField("Hostname", config.Hostname, config.FormatData);
			AddField("SerialNumber", config.SerialNumber, config.FormatData);
			AddField("Model", config.Model, config.FormatData);
			AddField("IPAddressMain", config.IpAddressMain, config.FormatData);
			AddField("IPAddressControlSubnet", config.IpAddressControlSubnet, config.FormatData);
			AddField("DefaultRouter", config.DefaultRouter, config.FormatData);
			AddField("Domain", config.Domain, config.FormatData);
			AddField("DnsServers", config.DnsServers, config.FormatData);
			AddField("MacAddressMain", config.MacAddressMain, config.FormatData);
			AddField("MacAddressControlSubnet", config.MacAddressControlSubnet, config.FormatData);
			AddField("SubnetMaskMain", config.SubnetMaskMain, config.FormatData);
			AddField("SubnetMaskControlSubnet", config.SubnetMaskControlSubnet, config.FormatData);

			if (config.ProgramInfo == null)
			{
				return;
			}

			foreach (var slot in config.ProgramInfo)
			{
				if (!int.TryParse(slot.Key, out var number) || number < 1 || number > MaxProgramSlots || slot.Value == null)
				{
					_parent.LogError("System Info: program slot '{slot}' is not 1-{max}; skipped", slot.Key, MaxProgramSlots);
					continue;
				}

				// DynFusion sent program fields to SIMPL unformatted once they were read.
				AddField(SystemInfoParsing.ProgramKey(number, "Name"), slot.Value.Name, false);
				AddField(SystemInfoParsing.ProgramKey(number, "CrestronDB"), slot.Value.CrestronDb, false);
				AddField(SystemInfoParsing.ProgramKey(number, "Environment"), slot.Value.Environment, false);
				AddField(SystemInfoParsing.ProgramKey(number, "CompileDate"), slot.Value.CompileDate, false);
				AddField(SystemInfoParsing.ProgramKey(number, "Programmer"), slot.Value.Programmer, false);
				AddField(SystemInfoParsing.ProgramKey(number, "Uptime"), slot.Value.Uptime, false);
			}
		}

		private void AddField(string key, SystemInfoFieldConfig fieldConfig, bool format)
		{
			if (fieldConfig == null || fieldConfig.JoinNumber == 0)
			{
				return;
			}

			if (fieldConfig.JoinNumber <= DynFusionDevice.FusionJoinOffset)
			{
				_parent.LogError("System Info {field}: join {join} must be above {offset}; skipped",
					key, fieldConfig.JoinNumber, DynFusionDevice.FusionJoinOffset);
				return;
			}

			var label = key.Contains('.') ? key.Substring(key.IndexOf('.') + 1) : key;
			var field = new DynFusionSystemInfoField(key, label, fieldConfig.Name ?? key, fieldConfig.JoinNumber, format);
			_fields.Add(field);
			_byKey[key] = field;
		}

		/// <summary>
		/// Reads the processor information once, then starts the uptime and program polls.
		/// </summary>
		public void Start()
		{
			if (_fields.Count == 0)
			{
				return;
			}

			Set("FirmwareVersion", () => CrestronEnvironment.OSVersion.Firmware);
			Set("FirmwareDate", () => SystemInfoParsing.ParseBetween(SystemMonitor.VersionInformation.ControlSystemVersion, "(", ")"));
			Set("Model", () => SystemInfoParsing.ParseBetween(SystemMonitor.VersionInformation.ControlSystemVersion, "", " "));
			Set("SerialNumber", () => CrestronEnvironment.SystemInfo.SerialNumber);
			Set("Hostname", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_HOSTNAME, 0));
			Set("Domain", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_DOMAIN_NAME, 0));
			Set("DnsServers", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_DNS_SERVER, 0));
			Set("DefaultRouter", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_STATIC_ROUTER, 0));
			Set("IPAddressMain", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_CURRENT_IP_ADDRESS, 0));
			Set("IPAddressControlSubnet", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_CURRENT_IP_ADDRESS, 1));
			Set("MacAddressMain", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_MAC_ADDRESS, 0));
			Set("MacAddressControlSubnet", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_MAC_ADDRESS, 1));
			Set("SubnetMaskMain", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_CURRENT_IP_MASK, 0));
			Set("SubnetMaskControlSubnet", () => Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET.GET_CURRENT_IP_MASK, 1));

			if (_byKey.ContainsKey("SystemUptime"))
			{
				_systemUptimeTimer = new CTimer(_ => PollSystemUptime(), null, 0, PollIntervalMs);
			}

			if (_fields.Any(f => SystemInfoParsing.IsProgramKey(f.Key)))
			{
				_programInfoTimer = new CTimer(_ => PollPrograms(), null, 0, PollIntervalMs);
			}
		}

		private static string Ethernet(CrestronEthernetHelper.ETHERNET_PARAMETER_TO_GET parameter, short adapter)
		{
			return CrestronEthernetHelper.GetEthernetParameter(parameter, adapter);
		}

		private void Set(string key, Func<string> read)
		{
			if (!_byKey.TryGetValue(key, out var field))
			{
				return;
			}

			string value;
			try
			{
				value = read() ?? string.Empty;
			}
			catch (Exception ex)
			{
				// e.g. control-subnet fields on a processor without a control subnet
				_parent.LogDebug("System Info {field} unavailable: {message}", key, ex.Message);
				value = string.Empty;
			}

			field.SetValue(value);
		}

		private void PollSystemUptime()
		{
			Set("SystemUptime", () => SystemInfoParsing.ParseBetween(Console("uptime"), "for ", "\r"));
		}

		private void PollPrograms()
		{
			for (var slot = 1; slot <= MaxProgramSlots; slot++)
			{
				if (!_fields.Any(f => f.Key.StartsWith(SystemInfoParsing.ProgramKey(slot, string.Empty))))
				{
					continue;
				}

				try
				{
					var info = SystemInfoParsing.ParseProgramInfo(Console(string.Format("progcomments:{0}", slot)),
						Console(string.Format("proguptime:{0}", slot)));
					if (info == null)
					{
						continue;
					}

					Set(SystemInfoParsing.ProgramKey(slot, "Name"), () => info.Name);
					Set(SystemInfoParsing.ProgramKey(slot, "CrestronDB"), () => info.CrestronDb);
					Set(SystemInfoParsing.ProgramKey(slot, "Environment"), () => info.Environment);
					Set(SystemInfoParsing.ProgramKey(slot, "CompileDate"), () => info.CompileDate);
					Set(SystemInfoParsing.ProgramKey(slot, "Programmer"), () => info.Programmer);
					Set(SystemInfoParsing.ProgramKey(slot, "Uptime"), () => info.Uptime);
				}
				catch (Exception ex)
				{
					_parent.LogDebug("System Info program {slot} read failed: {message}", slot, ex.Message);
				}
			}
		}

		private string Console(string command)
		{
			string response = null;
			return CrestronConsole.SendControlSystemCommand(command, ref response) ? response ?? string.Empty : string.Empty;
		}

		public void Dispose()
		{
			_systemUptimeTimer?.Dispose();
			_programInfoTimer?.Dispose();
		}
	}

	/// <summary>
	/// One configured information field.
	/// </summary>
	public class DynFusionSystemInfoField
	{
		public string Key { get; }
		public string Label { get; }
		public string FusionName { get; }
		public uint JoinNumber { get; }
		public bool FormatForSimpl { get; }
		public string Value { get; private set; } = string.Empty;

		/// <summary>
		/// Raw value, for the Fusion attribute.
		/// </summary>
		public StringFeedback FusionFeedback { get; }

		/// <summary>
		/// Value for SIMPL: "Label: value" when formatted.
		/// </summary>
		public StringFeedback SimplFeedback { get; }

		public DynFusionSystemInfoField(string key, string label, string fusionName, uint joinNumber, bool formatForSimpl)
		{
			Key = key;
			Label = label;
			FusionName = fusionName;
			JoinNumber = joinNumber;
			FormatForSimpl = formatForSimpl;
			FusionFeedback = new StringFeedback(() => Value);
			SimplFeedback = new StringFeedback(() => FormatForSimpl ? string.Format("{0}: {1}", Label, Value) : Value);

			// Feedbacks report nothing until FireUpdate is called; start them at the empty value.
			FusionFeedback.FireUpdate();
			SimplFeedback.FireUpdate();
		}

		public void SetValue(string value)
		{
			Value = value ?? string.Empty;
			FusionFeedback.FireUpdate();
			SimplFeedback.FireUpdate();
		}
	}
}
