using System;

namespace PepperDash.Essentials.Plugins
{
	/// <summary>
	/// Program information read from "progcomments" and "proguptime".
	/// </summary>
	public class ProgramInformation
	{
		public string Name { get; set; } = string.Empty;
		public string CrestronDb { get; set; } = string.Empty;
		public string Environment { get; set; } = string.Empty;
		public string CompileDate { get; set; } = string.Empty;
		public string Programmer { get; set; } = string.Empty;
		public string Uptime { get; set; } = string.Empty;
	}

	/// <summary>
	/// Console output parsing ported from DynFusion's PdtSystemInfo. Never throws.
	/// No Crestron dependencies, so it can be unit tested.
	/// </summary>
	public static class SystemInfoParsing
	{
		/// <summary>
		/// Key for a program field: "P01.Name".
		/// </summary>
		public static string ProgramKey(int slot, string field) => string.Format("P{0:D2}.{1}", slot, field);

		/// <summary>
		/// True for keys made by <see cref="ProgramKey"/>.
		/// </summary>
		public static bool IsProgramKey(string key) =>
			key != null && key.Length > 4 && key[0] == 'P' && char.IsDigit(key[1]) && char.IsDigit(key[2]) && key[3] == '.';

		/// <summary>
		/// Parses "progcomments" and "proguptime" output like DynFusion. Returns null for an empty slot
		/// (DynFusion skipped those and left the previous values).
		/// </summary>
		public static ProgramInformation ParseProgramInfo(string progComments, string progUptime)
		{
			if (string.IsNullOrEmpty(progComments) || progComments.IndexOf("bad or incomplete", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return null;
			}

			var info = new ProgramInformation();
			if (!string.IsNullOrEmpty(progUptime) && progUptime.IndexOf("bad or incomplete", StringComparison.OrdinalIgnoreCase) < 0)
			{
				info.Uptime = ParseLine(progUptime, string.Empty, "for", "\r");
			}

			info.Name = ParseLine(progComments, "Program File", ": ", "\n");
			if (info.Name.Contains(".dll"))
			{
				// SIMPL# Pro program
				info.Name = info.Name + "_v" + ParseLine(progComments, "Compiler Revision", ": ", "\n");
				info.CompileDate = ParseLine(progComments, "Compiled On", ": ", "\n");
				info.Environment = ParseLine(progComments, "Program Tool", ": ", "\n");
			}
			else
			{
				// SIMPL program
				info.CrestronDb = ParseLine(progComments, "CrestronDB", ": ", "\n");
				info.Environment = ParseLine(progComments, "Source Env", ": ", "\n");
				info.CompileDate = ParseLine(progComments, "Compiled On", ": ", "\n");
				info.Programmer = ParseLine(progComments, "Programmer", ": ", "\n");
			}

			return info;
		}

		/// <summary>
		/// Text between <paramref name="start"/> and <paramref name="end"/>, trimmed.
		/// </summary>
		public static string ParseBetween(string data, string start, string end) => ParseLine(data, string.Empty, start, end);

		/// <summary>
		/// Like DynFusion's ParseConsoleData: finds <paramref name="line"/>, then the text between
		/// <paramref name="start"/> and <paramref name="end"/> after it. An empty start means from the line;
		/// a missing end means to the end of the data; a missing line or start returns "".
		/// </summary>
		public static string ParseLine(string data, string line, string start, string end)
		{
			if (string.IsNullOrEmpty(data))
			{
				return string.Empty;
			}

			var linePosition = string.IsNullOrEmpty(line) ? 0 : data.IndexOf(line, StringComparison.Ordinal);
			if (linePosition < 0)
			{
				return string.Empty;
			}

			int startPosition;
			if (string.IsNullOrEmpty(start))
			{
				startPosition = linePosition;
			}
			else
			{
				var found = data.IndexOf(start, linePosition, StringComparison.Ordinal);
				if (found < 0)
				{
					return string.Empty;
				}
				startPosition = found + start.Length;
			}

			var endPosition = string.IsNullOrEmpty(end) ? -1 : data.IndexOf(end, startPosition, StringComparison.Ordinal);
			var text = endPosition < 0 ? data.Substring(startPosition) : data.Substring(startPosition, endPosition - startPosition);
			return text.Trim();
		}
	}
}
