namespace ExtremeDumper.Exceptions;

/// <summary>
/// Thrown when process access is denied or process not found
/// </summary>
public sealed class ProcessAccessException : DumpingException {
	public ProcessAccessException(string message) : base(message) { }

	public ProcessAccessException(string message, Exception innerException)
		: base(message, innerException) { }

	public uint ProcessId { get; init; }
	public string? ProcessName { get; init; }
}
