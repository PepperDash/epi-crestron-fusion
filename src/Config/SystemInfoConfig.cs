using System.Collections.Generic;
using Newtonsoft.Json;

namespace PepperDash.Essentials.Plugins.Config
{
	/// <summary>
	/// Optional processor and program information (ported from DynFusion). Each configured field
	/// is sent to SIMPL on its serial join and to Fusion as a user-defined serial attribute.
	/// When this section is absent the feature is off and the plugin behaves exactly as before.
	/// </summary>
	public class SystemInfoConfig
	{
		/// <summary>
		/// When true, SIMPL receives "FieldName: value" instead of the bare value.
		/// </summary>
		[JsonProperty("formatData")]
		public bool FormatData { get; set; }

		[JsonProperty("systemUptime")]
		public SystemInfoFieldConfig SystemUptime { get; set; }

		[JsonProperty("firmwareVersion")]
		public SystemInfoFieldConfig FirmwareVersion { get; set; }

		[JsonProperty("firmwareDate")]
		public SystemInfoFieldConfig FirmwareDate { get; set; }

		[JsonProperty("hostname")]
		public SystemInfoFieldConfig Hostname { get; set; }

		[JsonProperty("serialNumber")]
		public SystemInfoFieldConfig SerialNumber { get; set; }

		[JsonProperty("model")]
		public SystemInfoFieldConfig Model { get; set; }

		[JsonProperty("ipAddressMain")]
		public SystemInfoFieldConfig IpAddressMain { get; set; }

		[JsonProperty("ipAddressControlSubnet")]
		public SystemInfoFieldConfig IpAddressControlSubnet { get; set; }

		[JsonProperty("defaultRouter")]
		public SystemInfoFieldConfig DefaultRouter { get; set; }

		[JsonProperty("domain")]
		public SystemInfoFieldConfig Domain { get; set; }

		[JsonProperty("dnsServers")]
		public SystemInfoFieldConfig DnsServers { get; set; }

		[JsonProperty("macAddressMain")]
		public SystemInfoFieldConfig MacAddressMain { get; set; }

		[JsonProperty("macAddressControlSubnet")]
		public SystemInfoFieldConfig MacAddressControlSubnet { get; set; }

		[JsonProperty("subnetMaskMain")]
		public SystemInfoFieldConfig SubnetMaskMain { get; set; }

		[JsonProperty("subnetMaskControlSubnet")]
		public SystemInfoFieldConfig SubnetMaskControlSubnet { get; set; }

		/// <summary>
		/// Per program slot, keyed by slot number ("1".."10").
		/// </summary>
		[JsonProperty("programInfo")]
		public Dictionary<string, ProgramInfoConfig> ProgramInfo { get; set; }
	}

	public class ProgramInfoConfig
	{
		[JsonProperty("name")]
		public SystemInfoFieldConfig Name { get; set; }

		[JsonProperty("crestronDb")]
		public SystemInfoFieldConfig CrestronDb { get; set; }

		[JsonProperty("environment")]
		public SystemInfoFieldConfig Environment { get; set; }

		[JsonProperty("compileDate")]
		public SystemInfoFieldConfig CompileDate { get; set; }

		[JsonProperty("programmer")]
		public SystemInfoFieldConfig Programmer { get; set; }

		[JsonProperty("uptime")]
		public SystemInfoFieldConfig Uptime { get; set; }
	}

	public class SystemInfoFieldConfig
	{
		/// <summary>
		/// Fusion attribute name.
		/// </summary>
		[JsonProperty("name")]
		public string Name { get; set; }

		/// <summary>
		/// Serial join to SIMPL. The Fusion attribute uses joinNumber - 49 (joins must be above 49).
		/// </summary>
		[JsonProperty("joinNumber")]
		public uint JoinNumber { get; set; }
	}
}
