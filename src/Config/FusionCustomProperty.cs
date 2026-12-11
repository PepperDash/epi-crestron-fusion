using Newtonsoft.Json;

namespace PepperDash.Essentials.Plugins.Config
{
    public class FusionCustomProperty
    {
		[JsonProperty("id")]
        public string Id { get; set; }

		[JsonProperty("joinNumber")]
        public uint JoinNumber { get; set; }

		/// <summary>
		/// Optional. Value sent to SIMPL at startup until Fusion returns the room's real value
		/// ("true"/"false" for digital, a number for analog, text for serial). When absent nothing
		/// is sent until Fusion answers (previous behaviour).
		/// </summary>
		[JsonProperty("defaultValue")]
		public string DefaultValue { get; set; }
    }
}