using Newtonsoft.Json;

namespace PepperDash.Essentials.Plugins.Config
{
    public class FusionOccupancyAsset
    {
		[JsonProperty("key")]
        public string Key { get; set; }

		[JsonProperty("LinkToDeviceKey")]
        public string LinkToDeviceKey { get; set; }

		/// <summary>
		/// Optional. Serial join on the DynFusion bridge that carries this sensor's messages to and
		/// from SIMPL (as DynFusion's "join"). When absent the sensor is not linked to SIMPL (previous behaviour).
		/// </summary>
		[JsonProperty("joinNumber")]
		public uint JoinNumber { get; set; }

		/// <summary>
		/// Optional. Asset name shown in Fusion. When absent the generated sensor key is used (previous behaviour).
		/// </summary>
		[JsonProperty("name")]
		public string Name { get; set; }
    }
}