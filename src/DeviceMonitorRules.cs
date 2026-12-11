using System.Collections.Generic;
using System.Linq;

namespace PepperDash.Essentials.Plugins
{
	/// <summary>
	/// Device status reported back to SIMPL on the analog output join (same values as DynFusion).
	/// </summary>
	public enum DeviceMonitorStatus
	{
		Unknown = 0,
		Warning = 1,
		Error = 2,
		Ok = 3
	}

	/// <summary>
	/// Device monitoring rules ported from DynFusion. No Crestron dependencies, so they can be unit tested.
	/// </summary>
	public static class DeviceMonitorRules
	{
		/// <summary>
		/// Timeout in seconds when neither the device nor the section sets one (DynFusion default).
		/// </summary>
		public const int FallbackTimeoutSeconds = 180;

		public const string RoomOkMessage = "0:Room OK";

		/// <summary>
		/// Same precedence as DynFusion: the device timeout, then the section default, then 180 seconds.
		/// </summary>
		public static int ResolveTimeoutSeconds(int deviceTimeout, int defaultTimeout)
		{
			if (deviceTimeout > 0)
			{
				return deviceTimeout;
			}

			return defaultTimeout > 0 ? defaultTimeout : FallbackTimeoutSeconds;
		}

		/// <summary>
		/// Input join: inputJoin when set, else joinNumber (0 = not configured).
		/// </summary>
		public static uint ResolveInputJoin(uint inputJoin, uint joinNumber) => inputJoin > 0 ? inputJoin : joinNumber;

		/// <summary>
		/// Output join: outputJoin when set, else the input join.
		/// </summary>
		public static uint ResolveOutputJoin(uint outputJoin, uint resolvedInputJoin) => outputJoin > 0 ? outputJoin : resolvedInputJoin;

		/// <summary>
		/// Status after the timeout expires: first expiry = warning, second = error (DynFusion).
		/// </summary>
		public static DeviceMonitorStatus StatusAfterTimeout(DeviceMonitorStatus current) =>
			current == DeviceMonitorStatus.Warning ? DeviceMonitorStatus.Error : DeviceMonitorStatus.Warning;

		/// <summary>
		/// The Fusion room-health message, in DynFusion's format: devices marked for room health and in error.
		/// </summary>
		public static string BuildRoomHealthMessage(IEnumerable<(string Name, bool UseInRoomHealth, DeviceMonitorStatus Status)> devices)
		{
			var inError = devices
				.Where(d => d.UseInRoomHealth && d.Status == DeviceMonitorStatus.Error)
				.Select(d => d.Name)
				.ToList();

			return inError.Count > 0
				? string.Format("3: Error! {0} offline.", string.Join(",", inError))
				: RoomOkMessage;
		}
	}
}
