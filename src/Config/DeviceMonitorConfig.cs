using System.Collections.Generic;
using Newtonsoft.Json;

namespace PepperDash.Essentials.Plugins.Config
{
	/// <summary>
	/// Optional device monitoring (ported from DynFusion). When this section is absent the
	/// feature is off and the plugin behaves exactly as before.
	/// </summary>
	public class DeviceMonitorConfig
	{
		/// <summary>
		/// Timeout in seconds used when a device has no timeout of its own. 0 or absent = 180.
		/// </summary>
		[JsonProperty("defaultTimeout")]
		public int DefaultTimeout { get; set; }

		[JsonProperty("devices")]
		public List<DeviceMonitorDeviceConfig> Devices { get; set; }
	}

	public class DeviceMonitorDeviceConfig
	{
		/// <summary>
		/// Name shown in SIMPL and in the Fusion room-health error message.
		/// </summary>
		[JsonProperty("name")]
		public string Name { get; set; }

		/// <summary>
		/// Join SIMPL drives to report the device: digital high = online, any serial = heartbeat.
		/// Used when <see cref="InputJoin"/> is not set.
		/// </summary>
		[JsonProperty("joinNumber")]
		public uint JoinNumber { get; set; }

		/// <summary>
		/// Optional. Overrides <see cref="JoinNumber"/> as the input join.
		/// </summary>
		[JsonProperty("inputJoin")]
		public uint InputJoin { get; set; }

		/// <summary>
		/// Optional. Join the name (serial), status (analog) and OK (digital) are sent back on.
		/// Defaults to the input join.
		/// </summary>
		[JsonProperty("outputJoin")]
		public uint OutputJoin { get; set; }

		/// <summary>
		/// When true, an error on this device is included in the Fusion room-health error message.
		/// </summary>
		[JsonProperty("useInRoomHealth")]
		public bool UseInRoomHealth { get; set; }

		/// <summary>
		/// Timeout in seconds. One expiry = warning, two = error. 0 or absent = the default timeout.
		/// </summary>
		[JsonProperty("timeout")]
		public int Timeout { get; set; }
	}
}
