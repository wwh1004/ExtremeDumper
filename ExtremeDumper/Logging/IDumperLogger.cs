using System;

namespace ExtremeDumper.Logging;

/// <summary>
/// Structured logging interface for ExtremeDumper
/// </summary>
public interface IDumperLogger {
	/// <summary>
	/// Log debug message
	/// </summary>
	void LogDebug(string message, params object?[] args);

	/// <summary>
	/// Log informational message
	/// </summary>
	void LogInformation(string message, params object?[] args);

	/// <summary>
	/// Log warning message
	/// </summary>
	void LogWarning(string message, params object?[] args);

	/// <summary>
	/// Log error message
	/// </summary>
	void LogError(string message, Exception? ex = null);

	/// <summary>
	/// Log critical error
	/// </summary>
	void LogCritical(string message, Exception ex);

	/// <summary>
	/// Log performance metric
	/// </summary>
	void LogPerformance(string operation, TimeSpan elapsed, long bytesProcessed = 0);

	/// <summary>
	/// Log structured object
	/// </summary>
	void LogStructured(string message, object data);
}
