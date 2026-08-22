namespace ExtremeDumper.Exceptions;

/// <summary>
/// Thrown when configuration is invalid or missing
/// </summary>
public sealed class ConfigurationException : DumpingException {
	public ConfigurationException(string message) : base(message) { }

	public ConfigurationException(string message, Exception innerException)
		: base(message, innerException) { }

	public string? ConfigurationKey { get; init; }
	public string? ConfigurationValue { get; init; }
}
