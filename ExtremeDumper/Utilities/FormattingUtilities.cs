using System;
using System.Globalization;

namespace ExtremeDumper.Utilities;

/// <summary>
/// Utility class for formatting values for display
/// </summary>
public static class FormattingUtilities {
	/// <summary>
	/// Format a hexadecimal value for display
	/// </summary>
	public static string FormatHex(nuint value) {
		return $"0x{value:X}";
	}

	/// <summary>
	/// Format bytes as human-readable size (B, KB, MB, GB)
	/// </summary>
	public static string FormatBytes(long bytes) {
		string[] sizes = { "B", "KB", "MB", "GB", "TB" };
		double len = bytes;
		int order = 0;

		while (len >= 1024 && order < sizes.Length - 1) {
			order++;
			len = len / 1024;
		}

		return $"{len:0.##} {sizes[order]}";
	}

	/// <summary>
	/// Format elapsed time in human-readable format
	/// </summary>
	public static string FormatTimespan(TimeSpan timespan) {
		if (timespan.TotalMilliseconds < 1000) {
			return $"{timespan.TotalMilliseconds:F0}ms";
		}

		if (timespan.TotalSeconds < 60) {
			return $"{timespan.TotalSeconds:F2}s";
		}

		if (timespan.TotalMinutes < 60) {
			return $"{timespan.TotalMinutes:F2}m";
		}

		return $"{timespan.TotalHours:F2}h";
	}

	/// <summary>
	/// Format throughput (MB/s)
	/// </summary>
	public static string FormatThroughput(long bytes, TimeSpan elapsed) {
		if (elapsed.TotalSeconds == 0) {
			return "N/A";
		}

		double mbps = (bytes / (1024.0 * 1024.0)) / elapsed.TotalSeconds;
		return $"{mbps:F2} MB/s";
	}
}
