using System;
using System.Collections.Generic;

namespace ExtremeDumper.Validation;

/// <summary>
/// Result of validation operation
/// </summary>
public sealed class ValidationResult {
	/// <summary>
	/// Whether validation passed
	/// </summary>
	public bool IsValid { get; init; }

	/// <summary>
	/// Validation message
	/// </summary>
	public string Message { get; init; } = string.Empty;

	/// <summary>
	/// List of validation errors
	/// </summary>
	public List<string> Errors { get; init; } = new();

	/// <summary>
	/// Create a successful validation result
	/// </summary>
	public static ValidationResult Success(string message = "Validation passed") =>
		new() { IsValid = true, Message = message };

	/// <summary>
	/// Create a failed validation result
	/// </summary>
	public static ValidationResult Failure(string message, params string[] errors) =>
		new() { IsValid = false, Message = message, Errors = new List<string>(errors) };
}
