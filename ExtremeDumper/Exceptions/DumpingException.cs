using System;

namespace ExtremeDumper.Exceptions;

/// <summary>
/// Base exception for all dumping-related errors
/// </summary>
public abstract class DumpingException : Exception {
	protected DumpingException(string message) : base(message) { }

	protected DumpingException(string message, Exception innerException)
		: base(message, innerException) { }
}
