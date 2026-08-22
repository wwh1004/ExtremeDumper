using System.Text.Json.Serialization;

namespace ExtremeDumper.Utilities;

/// <summary>
/// JSON converter options for ExtremeDumper serialization
/// </summary>
public static class JsonOptions {
	private static System.Text.Json.JsonSerializerOptions? defaultOptions;

	/// <summary>
	/// Get default JSON serializer options for ExtremeDumper
	/// </summary>
	public static System.Text.Json.JsonSerializerOptions Default {
		get {
			if (defaultOptions is null) {
				defaultOptions = new System.Text.Json.JsonSerializerOptions {
					WriteIndented = true,
					PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
					DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
					PropertyNameCaseInsensitive = true
				};
			}

			return defaultOptions;
		}
	}

	/// <summary>
	/// Get compact JSON serializer options (no indentation)
	/// </summary>
	public static System.Text.Json.JsonSerializerOptions Compact {
		get {
			return new System.Text.Json.JsonSerializerOptions {
				WriteIndented = false,
				PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
			};
		}
	}
}
