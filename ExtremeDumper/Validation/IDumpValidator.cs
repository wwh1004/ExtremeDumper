using System.Threading.Tasks;

namespace ExtremeDumper.Validation;

/// <summary>
/// Interface for validating dump files and operations
/// </summary>
public interface IDumpValidator {
	/// <summary>
	/// Validate a dump file for integrity and correctness
	/// </summary>
	Task<ValidationResult> ValidateDumpFileAsync(string filePath);

	/// <summary>
	/// Validate input parameters for dump operation
	/// </summary>
	ValidationResult ValidateDumpParameters(nuint moduleHandle, string outputPath);

	/// <summary>
	/// Validate process ID is accessible
	/// </summary>
	ValidationResult ValidateProcessAccess(uint processId);

	/// <summary>
	/// Validate output directory is writable
	/// </summary>
	ValidationResult ValidateOutputDirectory(string directoryPath);
}
