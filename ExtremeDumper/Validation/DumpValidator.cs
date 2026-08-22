using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using dnlib.DotNet;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Validation;

/// <summary>
/// Implementation of dump file and operation validation
/// </summary>
public sealed class DumpValidator : IDumpValidator {
	private readonly IDumperLogger logger;
	private const int MinPEFileSize = 64;
	private const byte MZSignatureByte0 = 0x4D; // 'M'
	private const byte MZSignatureByte1 = 0x5A; // 'Z'
	private const uint PESignature = 0x00004550; // 'PE\0\0'

	public DumpValidator(IDumperLogger logger) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task<ValidationResult> ValidateDumpFileAsync(string filePath) {
		if (string.IsNullOrWhiteSpace(filePath)) {
			return ValidationResult.Failure("File path cannot be empty");
		}

		if (!File.Exists(filePath)) {
			return ValidationResult.Failure($"File does not exist: {filePath}");
		}

		try {
			var fileInfo = new FileInfo(filePath);

			// Check file size
			if (fileInfo.Length < MinPEFileSize) {
				return ValidationResult.Failure(
					$"File too small ({fileInfo.Length} bytes) to be valid PE",
					"PE files must be at least 64 bytes");
			}

			// Check DOS header
			var dosHeaderValidation = await ValidateDOSHeaderAsync(filePath);
			if (!dosHeaderValidation.IsValid) {
				return dosHeaderValidation;
			}

			// Check PE header and .NET metadata
			if (IsDotNetAssembly(filePath)) {
				var metadataValidation = await ValidateMetadataAsync(filePath);
				if (!metadataValidation.IsValid) {
					return metadataValidation;
				}
			}

			return ValidationResult.Success($"File validated successfully: {Path.GetFileName(filePath)}");
		}
		catch (Exception ex) {
			logger.LogError("Validation error", ex);
			return ValidationResult.Failure(
				"Validation failed due to exception",
				ex.GetType().Name,
				ex.Message);
		}
	}

	public ValidationResult ValidateDumpParameters(nuint moduleHandle, string outputPath) {
		var errors = new StringBuilder();

		if (moduleHandle == 0) {
			errors.AppendLine("Module handle cannot be zero");
		}

		if (string.IsNullOrWhiteSpace(outputPath)) {
			errors.AppendLine("Output path cannot be empty");
		}
		else if (!IsSafeFilePath(outputPath)) {
			errors.AppendLine($"Output path contains invalid characters or path traversal attempts: {outputPath}");
		}

		if (errors.Length > 0) {
			return ValidationResult.Failure(
				"Invalid dump parameters",
				error: errors.ToString().TrimEnd());
		}

		return ValidationResult.Success("Dump parameters are valid");
	}

	public ValidationResult ValidateProcessAccess(uint processId) {
		if (processId == 0) {
			return ValidationResult.Failure("Process ID cannot be zero");
		}

		try {
			_ = Process.GetProcessById((int)processId);
			return ValidationResult.Success($"Process {processId} is accessible");
		}
		catch (ArgumentException) {
			return ValidationResult.Failure($"Process {processId} not found or not accessible");
		}
		catch (Exception ex) {
			return ValidationResult.Failure(
				$"Cannot access process {processId}",
				ex.Message);
		}
	}

	public ValidationResult ValidateOutputDirectory(string directoryPath) {
		if (string.IsNullOrWhiteSpace(directoryPath)) {
			return ValidationResult.Failure("Directory path cannot be empty");
		}

		try {
			if (!Directory.Exists(directoryPath)) {
				Directory.CreateDirectory(directoryPath);
			}

			// Test write access
			var testFile = Path.Combine(directoryPath, ".write_test");
			File.WriteAllText(testFile, "test");
			File.Delete(testFile);

			return ValidationResult.Success($"Directory is writable: {directoryPath}");
		}
		catch (UnauthorizedAccessException) {
			return ValidationResult.Failure(
				$"No write access to directory: {directoryPath}",
				"Please check directory permissions");
		}
		catch (Exception ex) {
			return ValidationResult.Failure(
				$"Cannot validate directory: {directoryPath}",
				ex.Message);
		}
	}

	private static async Task<ValidationResult> ValidateDOSHeaderAsync(string filePath) {
		return await Task.Run(() => {
			try {
				using var file = File.OpenRead(filePath);
				var buffer = new byte[2];

				if (file.Read(buffer, 0, 2) < 2) {
					return ValidationResult.Failure("Cannot read DOS header signature");
				}

				if (buffer[0] != MZSignatureByte0 || buffer[1] != MZSignatureByte1) {
					return ValidationResult.Failure(
						"Invalid DOS header signature",
						$"Expected: 4D 5A (MZ), Found: {buffer[0]:X2} {buffer[1]:X2}");
				}

				return ValidationResult.Success("DOS header is valid");
			}
			catch (Exception ex) {
				return ValidationResult.Failure(
					"DOS header validation failed",
					ex.Message);
			}
		});
	}

	private static async Task<ValidationResult> ValidateMetadataAsync(string filePath) {
		return await Task.Run(() => {
			try {
				using var module = ModuleDefMD.Load(filePath);

				if (module.TablesStream.MethodTable.Rows == 0) {
					return ValidationResult.Failure(
						"No methods found in assembly",
						"The assembly metadata may be corrupted");
				}

				return ValidationResult.Success("Metadata is valid");
			}
			catch (BadImageFormatException ex) {
				return ValidationResult.Failure(
					"Not a valid .NET assembly",
					ex.Message);
			}
			catch (Exception ex) {
				return ValidationResult.Failure(
					"Metadata validation failed",
					ex.Message);
			}
		});
	}

	private static bool IsDotNetAssembly(string filePath) {
		try {
			using var file = File.OpenRead(filePath);
			var buffer = new byte[4];

			// Read e_lfanew (offset to PE header)
			file.Seek(0x3C, SeekOrigin.Begin);
			file.Read(buffer, 0, 4);
			uint peOffset = BitConverter.ToUInt32(buffer, 0);

			// Read PE signature
			file.Seek(peOffset, SeekOrigin.Begin);
			file.Read(buffer, 0, 4);

			if (BitConverter.ToUInt32(buffer, 0) != PESignature) {
				return false;
			}

			// Check CLR header (at offset 0x208)
			file.Seek(peOffset + 0x208, SeekOrigin.Begin);
			file.Read(buffer, 0, 4);
			return BitConverter.ToUInt32(buffer, 0) != 0;
		}
		catch {
			return false;
		}
	}

	private static bool IsSafeFilePath(string filePath) {
		if (string.IsNullOrWhiteSpace(filePath)) {
			return false;
		}

		// Check for path traversal attempts
		if (filePath.Contains("..", StringComparison.Ordinal)) {
			return false;
		}

		// Check for invalid characters
		var invalidChars = Path.GetInvalidPathChars();
		foreach (var invalidChar in invalidChars) {
			if (filePath.Contains(invalidChar)) {
				return false;
			}
		}

		return true;
	}
}
