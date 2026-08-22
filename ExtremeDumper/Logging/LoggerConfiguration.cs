namespace ExtremeDumper.Logging;

/// <summary>
/// Logger configuration implementation
/// </summary>
public sealed class LoggerConfiguration : ILoggerConfiguration {
	private LogLevel minimumLevel = LogLevel.Information;
	private string? logFilePath;
	private readonly object lockObject = new();

	public bool IsLevelEnabled(LogLevel level) {
		lock (lockObject) {
			return level >= minimumLevel;
		}
	}

	public string? GetLogFilePath() {
		lock (lockObject) {
			return logFilePath;
		}
	}

	public void SetMinimumLevel(LogLevel level) {
		lock (lockObject) {
			minimumLevel = level;
		}
	}

	public void SetLogFilePath(string? filePath) {
		lock (lockObject) {
			logFilePath = filePath;
		}
	}
}
