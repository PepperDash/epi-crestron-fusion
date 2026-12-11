namespace PepperDash.Essentials.Plugins
{
	/// <summary>
	/// Parses a custom property's optional config "defaultValue". No Crestron dependencies, so it can be tested.
	/// </summary>
	public static class CustomPropertyDefaults
	{
		/// <summary>
		/// "true"/"false" (any case) or "1"/"0". False when absent or not recognised (no default is sent).
		/// </summary>
		public static bool TryParseDigital(string value, out bool result)
		{
			result = false;
			if (string.IsNullOrWhiteSpace(value))
			{
				return false;
			}

			var v = value.Trim();
			if (v == "1") { result = true; return true; }
			if (v == "0") { result = false; return true; }
			return bool.TryParse(v, out result);
		}

		/// <summary>
		/// A whole number 0-65535. False when absent or not a valid analog value (no default is sent).
		/// </summary>
		public static bool TryParseAnalog(string value, out uint result)
		{
			result = 0;
			return !string.IsNullOrWhiteSpace(value)
				&& uint.TryParse(value.Trim(), out result)
				&& result <= ushort.MaxValue;
		}
	}
}
