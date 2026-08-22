using System.Collections.Generic;

namespace ExtremeDumper.Exceptions;

/// <summary>
/// Thrown when validation fails
/// </summary>
public sealed class ValidationException : DumpingException {
	public ValidationException(string message) : base(message) { }

	public ValidationException(string message, Exception innerException)
		: base(message, innerException) { }

	public List<string> ValidationErrors { get; } = new();
}
