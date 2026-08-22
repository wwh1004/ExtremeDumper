using System;

namespace ExtremeDumper.Configuration;

/// <summary>
/// Configuration options for ExtremeDumper
/// </summary>
public sealed class DumperOptions {
	/// <summary>
	/// Maximum number of parallel dump operations
	/// </summary>
	public int MaxConcurrency { get; set; } = Environment.ProcessorCount;

	/// <summary>
	/// Default output directory for dumps
	/// </summary>
	public string OutputDirectory { get; set; } = "./dumps";

	/// <summary>
	/// Enable dump validation after completion
	/// </summary>
	public bool ValidateDumpsOnComplete { get; set; } = true;

	/// <summary>
	/// Enable obfuscation detection
	/// </summary>
	public bool DetectObfuscation { get; set; } = true;

	/// <summary>
	/// Export results to JSON
	/// </summary>
	public bool ExportToJson { get; set; } = false;

	/// <summary>
	/// Enable detailed logging
	/// </summary>
	public bool VerboseLogging { get; set; } = false;

	/// <summary>
	/// Log file path (null = console only)
	/// </summary>
	public string? LogFilePath { get; set; }

	/// <summary>
	/// Operation timeout in milliseconds
	/// </summary>
	public int OperationTimeoutMs { get; set; } = 30000;

	/// <summary>
	/// Enable secure memory handling
	/// </summary>
	public bool EnableSecureMemory { get; set; } = true;

	/// <summary>
	/// Auto-unpack protected assemblies
	/// </summary>
	public bool AutoUnpackProtected { get; set; } = false;
}
