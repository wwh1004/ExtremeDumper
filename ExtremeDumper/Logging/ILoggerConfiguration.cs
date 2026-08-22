namespace ExtremeDumper.Logging;

/// <summary>
/// Configuration interface for logger
/// </summary>
public interface ILoggerConfiguration {
	/// <summary>
	/// Check if a log level is enabled
	/// </summary>
	bool IsLevelEnabled(LogLevel level);

	/// <summary>
	/// Get the log file path
	/// </summary>
	string? GetLogFilePath();

	/// <summary>
	/// Set the minimum log level
	/// </summary>
	void SetMinimumLevel(LogLevel level);

	/// <summary>
	/// Set the log file path
	/// </summary>
	void SetLogFilePath(string? filePath);
}
