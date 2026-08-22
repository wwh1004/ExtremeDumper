using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExtremeDumper.Logging;

/// <summary>
/// Implementation of structured logging for ExtremeDumper
/// </summary>
public sealed class DumperLogger : IDumperLogger {
	private readonly ILoggerConfiguration configuration;
	private readonly object lockObject = new();

	public DumperLogger(ILoggerConfiguration configuration) {
		this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
	}

	public void LogDebug(string message, params object?[] args) {
		Log(LogLevel.Debug, FormatMessage(message, args));
	}

	public void LogInformation(string message, params object?[] args) {
		Log(LogLevel.Information, FormatMessage(message, args));
	}

	public void LogWarning(string message, params object?[] args) {
		Log(LogLevel.Warning, FormatMessage(message, args));
	}

	public void LogError(string message, Exception? ex = null) {
		var logMessage = ex is null ? message : $"{message}\r\nException: {ex}";
		Log(LogLevel.Error, logMessage);
	}

	public void LogCritical(string message, Exception ex) {
		_ = ex ?? throw new ArgumentNullException(nameof(ex));
		Log(LogLevel.Critical, $"{message}\r\nException: {ex}");
	}

	public void LogPerformance(string operation, TimeSpan elapsed, long bytesProcessed = 0) {
		var performanceData = new {
			Operation = operation,
			ElapsedMs = elapsed.TotalMilliseconds,
			BytesProcessed = bytesProcessed,
			ThroughputMBps = bytesProcessed > 0 ? (bytesProcessed / (1024.0 * 1024.0)) / elapsed.TotalSeconds : 0
		};

		LogStructured("Performance", performanceData);
	}

	public void LogStructured(string message, object data) {
		try {
			var json = JsonSerializer.Serialize(new { Timestamp = DateTime.UtcNow, Message = message, Data = data },
				new JsonSerializerOptions { WriteIndented = false, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });

			Lock(() => {
				Console.WriteLine(json);
				WriteToFile(json);
			});
		}
		catch {
			LogError($"Failed to serialize structured log: {message}");
		}
	}

	private void Log(LogLevel level, string message) {
		if (!configuration.IsLevelEnabled(level)) {
			return;
		}

		var formattedMessage = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff}] [{level,-11}] {message}";

		Lock(() => {
			Console.WriteLine(formattedMessage);
			WriteToFile(formattedMessage);
		});
	}

	private string FormatMessage(string message, object?[] args) {
		if (args == null || args.Length == 0) {
			return message;
		}

		try {
			return string.Format(message, args);
		}
		catch {
			return $"{message} [{string.Join(", ", args ?? Array.Empty<object>())}]";
		}
	}

	private void WriteToFile(string message) {
		var logFilePath = configuration.GetLogFilePath();
		if (string.IsNullOrEmpty(logFilePath)) {
			return;
		}

		try {
			var directory = Path.GetDirectoryName(logFilePath);
			if (!string.IsNullOrEmpty(directory)) {
				Directory.CreateDirectory(directory);
			}

			File.AppendAllText(logFilePath, message + Environment.NewLine);
		}
		catch {
			// Prevent logging failures from crashing the application
		}
	}

	private void Lock(Action action) {
		lock (lockObject) {
			action();
		}
	}
}
