namespace ExtremeDumper.Exceptions;

/// <summary>
/// Thrown when a dump operation fails
/// </summary>
public sealed class DumpingFailedException : DumpingException {
	public DumpingFailedException(string message) : base(message) { }

	public DumpingFailedException(string message, Exception innerException)
		: base(message, innerException) { }

	public string? ModuleName { get; init; }
	public nuint ModuleHandle { get; init; }
	public string? FailureReason { get; init; }
}
