using System;
using System.Diagnostics;

namespace ExtremeDumper.Utilities;

/// <summary>
/// Performance measurement utility
/// </summary>
public sealed class PerformanceTimer : IDisposable {
	private readonly Stopwatch stopwatch;
	private readonly string operationName;
	private readonly Action<TimeSpan>? onComplete;

	public PerformanceTimer(string operationName, Action<TimeSpan>? onComplete = null) {
		this.operationName = operationName;
		this.onComplete = onComplete;
		stopwatch = Stopwatch.StartNew();
	}

	/// <summary>
	/// Get elapsed time so far
	/// </summary>
	public TimeSpan Elapsed => stopwatch.Elapsed;

	/// <summary>
	/// Stop the timer and return elapsed time
	/// </summary>
	public TimeSpan Stop() {
		stopwatch.Stop();
		onComplete?.Invoke(stopwatch.Elapsed);
		return stopwatch.Elapsed;
	}

	public void Dispose() {
		if (stopwatch.IsRunning) {
			Stop();
		}
	}
}
