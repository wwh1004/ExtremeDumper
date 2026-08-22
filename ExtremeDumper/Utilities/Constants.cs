namespace ExtremeDumper.Utilities;

/// <summary>
/// Constants used throughout ExtremeDumper
/// </summary>
public static class Constants {
	/// <summary>
	/// Minimum PE file size (DOS header + minimal headers)
	/// </summary>
	public const int MinPEFileSize = 64;

	/// <summary>
	/// DOS MZ signature
	/// </summary>
	public const ushort DOSSignature = 0x5A4D; // 'MZ'

	/// <summary>
	/// PE signature
	/// </summary>
	public const uint PESignature = 0x00004550; // 'PE\0\0'

	/// <summary>
	/// CLR header offset in optional header
	/// </summary>
	public const int CLRHeaderOffset = 0x208;

	/// <summary>
	/// Default operation timeout (30 seconds)
	/// </summary>
	public const int DefaultTimeoutMs = 30000;

	/// <summary>
	/// Maximum output file size (5 GB)
	/// </summary>
	public const long MaxOutputFileSize = 5L * 1024 * 1024 * 1024;

	/// <summary>
	/// Default max concurrent operations
	/// </summary>
	public static int DefaultMaxConcurrency => System.Environment.ProcessorCount;
}
