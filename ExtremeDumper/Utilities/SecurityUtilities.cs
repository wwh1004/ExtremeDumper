using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ExtremeDumper.Utilities;

/// <summary>
/// Security and cryptography utilities
/// </summary>
public static class SecurityUtilities {
	/// <summary>
	/// Compute SHA256 hash of a file
	/// </summary>
	public static async Task<string> ComputeFileHashAsync(string filePath) {
		if (string.IsNullOrWhiteSpace(filePath)) {
			throw new ArgumentException("File path cannot be empty", nameof(filePath));
		}

		if (!File.Exists(filePath)) {
			throw new FileNotFoundException($"File not found: {filePath}");
		}

		return await Task.Run(() => {
			using (var sha256 = SHA256.Create()) {
				using (var fileStream = File.OpenRead(filePath)) {
					var hash = sha256.ComputeHash(fileStream);
					return ConvertToHexString(hash);
				}
			}
		});
	}

	/// <summary>
	/// Compute SHA256 hash of bytes
	/// </summary>
	public static string ComputeBytesHash(byte[] data) {
		if (data is null) {
			throw new ArgumentNullException(nameof(data));
		}

		using (var sha256 = SHA256.Create()) {
			var hash = sha256.ComputeHash(data);
			return ConvertToHexString(hash);
		}
	}

	/// <summary>
	/// Verify file integrity using SHA256
	/// </summary>
	public static async Task<bool> VerifyFileIntegrityAsync(string filePath, string expectedHash) {
		if (string.IsNullOrWhiteSpace(filePath) || string.IsNullOrWhiteSpace(expectedHash)) {
			return false;
		}

		try {
			var computedHash = await ComputeFileHashAsync(filePath);
			return computedHash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase);
		}
		catch {
			return false;
		}
	}

	private static string ConvertToHexString(byte[] data) {
		var sb = new StringBuilder(data.Length * 2);
		foreach (var b in data) {
			sb.Append(b.ToString("x2"));
		}
		return sb.ToString();
	}
}
