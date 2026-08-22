using System;
using System.IO;
using System.Text;

namespace ExtremeDumper.Utilities;

/// <summary>
/// Utility class for path validation and sanitization
/// </summary>
public static class PathSanitizer {
	/// <summary>
	/// Validate and sanitize a file path
	/// </summary>
	public static bool TryValidatePath(string? path, out string? sanitizedPath) {
		sanitizedPath = null;

		if (string.IsNullOrWhiteSpace(path)) {
			return false;
		}

		// Check for path traversal
		if (path.Contains("..", StringComparison.Ordinal)) {
			return false;
		}

		// Check for invalid characters
		var invalidChars = Path.GetInvalidPathChars();
		foreach (var invalidChar in invalidChars) {
			if (path.Contains(invalidChar)) {
				return false;
			}
		}

		try {
			sanitizedPath = Path.GetFullPath(path);
			return true;
		}
		catch {
			return false;
		}
	}

	/// <summary>
	/// Sanitize a filename for safe usage
	/// </summary>
	public static string SanitizeFileName(string fileName) {
		if (string.IsNullOrEmpty(fileName)) {
			return string.Empty;
		}

		var invalidChars = Path.GetInvalidFileNameChars();
		var result = new StringBuilder();

		foreach (var chr in fileName) {
			if (!((IList<char>)invalidChars).Contains(chr)) {
				result.Append(chr);
			}
		}

		return result.ToString();
	}

	/// <summary>
	/// Get unique filename by appending counter if file exists
	/// </summary>
	public static string GetUniqueFileName(string directoryPath, string fileName) {
		var filePath = Path.Combine(directoryPath, fileName);

		if (!File.Exists(filePath)) {
			return filePath;
		}

		var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
		var extension = Path.GetExtension(fileName);
		int counter = 1;

		while (File.Exists(Path.Combine(directoryPath, $"{nameWithoutExt}_{counter}{extension}"))) {
			counter++;
		}

		return Path.Combine(directoryPath, $"{nameWithoutExt}_{counter}{extension}");
	}
}
