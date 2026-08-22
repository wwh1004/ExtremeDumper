using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace ExtremeDumper.Configuration;

/// <summary>
/// Implementation of dumper configuration management
/// </summary>
public sealed class DumperConfiguration : IDumperConfiguration {
	private DumperOptions options = new();
	private readonly object lockObject = new();

	public DumperOptions GetOptions() {
		lock (lockObject) {
			return new DumperOptions {
				MaxConcurrency = options.MaxConcurrency,
				OutputDirectory = options.OutputDirectory,
				ValidateDumpsOnComplete = options.ValidateDumpsOnComplete,
				DetectObfuscation = options.DetectObfuscation,
				ExportToJson = options.ExportToJson,
				VerboseLogging = options.VerboseLogging,
				LogFilePath = options.LogFilePath,
				OperationTimeoutMs = options.OperationTimeoutMs,
				EnableSecureMemory = options.EnableSecureMemory,
				AutoUnpackProtected = options.AutoUnpackProtected
			};
		}
	}

	public async Task<DumperOptions> LoadFromFileAsync(string configFilePath) {
		if (string.IsNullOrWhiteSpace(configFilePath)) {
			throw new ArgumentException("Configuration file path cannot be empty", nameof(configFilePath));
		}

		if (!File.Exists(configFilePath)) {
			throw new FileNotFoundException($"Configuration file not found: {configFilePath}");
		}

		try {
			var json = await File.ReadAllTextAsync(configFilePath);
			var loadedOptions = JsonSerializer.Deserialize<DumperOptions>(json) ?? new DumperOptions();

			lock (lockObject) {
				options = loadedOptions;
			}

			return GetOptions();
		}
		catch (JsonException ex) {
			throw new InvalidOperationException($"Invalid JSON in configuration file: {configFilePath}", ex);
		}
	}

	public async Task SaveToFileAsync(string configFilePath) {
		if (string.IsNullOrWhiteSpace(configFilePath)) {
			throw new ArgumentException("Configuration file path cannot be empty", nameof(configFilePath));
		}

		try {
			var directoryPath = Path.GetDirectoryName(configFilePath);
			if (!string.IsNullOrEmpty(directoryPath)) {
				Directory.CreateDirectory(directoryPath);
			}

			var jsonOptions = new JsonSerializerOptions {
				WriteIndented = true,
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			};

			var json = JsonSerializer.Serialize(options, jsonOptions);
			await File.WriteAllTextAsync(configFilePath, json);
		}
		catch (Exception ex) {
			throw new InvalidOperationException($"Failed to save configuration to {configFilePath}", ex);
		}
	}

	public void UpdateOptions(DumperOptions newOptions) {
		if (newOptions is null) {
			throw new ArgumentNullException(nameof(newOptions));
		}

		lock (lockObject) {
			options = newOptions;
		}
	}
}
