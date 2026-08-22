using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using dnlib.DotNet;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Interface for batch dumping operations
/// </summary>
public interface IBatchDumper {
	/// <summary>
	/// Perform batch dumping on multiple modules asynchronously
	/// </summary>
	Task<DumpResult[]> DumpModulesAsync(
		IDumper dumper,
		IEnumerable<(nuint Handle, dnlib.PE.ImageLayout Layout, string Name)> modules,
		string outputDirectory,
		BatchDumpOptions? options = null);

	/// <summary>
	/// Validate a dumped file
	/// </summary>
	(bool IsValid, string Message) ValidateDumpFile(string filePath);
}

/// <summary>
/// Batch dumping options
/// </summary>
public record BatchDumpOptions {
	public bool ValidateDump { get; init; } = true;
	public bool DetectObfuscation { get; init; } = true;
	public bool ExportToJson { get; init; } = false;
	public string? JsonOutputPath { get; init; }
	public int MaxConcurrency { get; init; } = Environment.ProcessorCount;
	public bool AutoUnpack { get; init; } = true;
}

/// <summary>
/// Result of a dump operation
/// </summary>
public record DumpResult {
	public string ModuleName { get; init; } = string.Empty;
	public string FilePath { get; init; } = string.Empty;
	public bool Success { get; init; }
	public string? Error { get; init; }
	public long FileSize { get; init; }
	public DateTime Timestamp { get; init; } = DateTime.UtcNow;
	public ObfuscationInfo? ObfuscationInfo { get; init; }
	public bool IsValid { get; init; } = true;
	public string? ValidationMessage { get; init; }
}

/// <summary>
/// Implementation of batch dumper
/// </summary>
public sealed class BatchDumper : IBatchDumper {
	private readonly IDumperLogger logger;

	public BatchDumper(IDumperLogger logger) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task<DumpResult[]> DumpModulesAsync(
		IDumper dumper,
		IEnumerable<(nuint Handle, dnlib.PE.ImageLayout Layout, string Name)> modules,
		string outputDirectory,
		BatchDumpOptions? options = null) {

		_ = dumper ?? throw new ArgumentNullException(nameof(dumper));
		_ = modules ?? throw new ArgumentNullException(nameof(modules));
		_ = outputDirectory ?? throw new ArgumentNullException(nameof(outputDirectory));

		options ??= new BatchDumpOptions();
		Directory.CreateDirectory(outputDirectory);

		var results = new List<DumpResult>();
		var semaphore = new SemaphoreSlim(options.MaxConcurrency);
		var tasks = new List<Task<DumpResult>>();

		logger.LogInformation("Starting batch dump with {MaxConcurrency} max concurrency", options.MaxConcurrency);

		foreach (var (handle, layout, name) in modules) {
			await semaphore.WaitAsync();

			tasks.Add(Task.Run(async () => {
				try {
					return await DumpSingleModuleAsync(dumper, handle, layout, name, outputDirectory, options);
				}
				finally {
					semaphore.Release();
				}
			}));
		}

		var completedTasks = await Task.WhenAll(tasks);
		results.AddRange(completedTasks);

		if (options.ExportToJson && !string.IsNullOrEmpty(options.JsonOutputPath)) {
			await ExportResultsToJsonAsync(results, options.JsonOutputPath);
		}

		logger.LogInformation("Batch dump completed: {SuccessCount}/{TotalCount} successful",
			results.Count(r => r.Success), results.Count);

		return results.ToArray();
	}

	public (bool IsValid, string Message) ValidateDumpFile(string filePath) {
		try {
			if (!File.Exists(filePath)) {
				return (false, "File does not exist");
			}

			var fileBytes = File.ReadAllBytes(filePath);
			if (fileBytes.Length < 64) {
				return (false, "File too small to be valid PE");
			}

			if (fileBytes[0] != 0x4D || fileBytes[1] != 0x5A) {
				return (false, "Invalid DOS header");
			}

			if (filePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ||
				filePath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) {
				try {
					using var module = ModuleDefMD.Load(filePath);
					if (module.TablesStream.MethodTable.Rows == 0) {
						return (false, "No methods found - possibly corrupted");
					}
				}
				catch (BadImageFormatException) {
					return (false, "Not a valid .NET assembly");
				}
				catch (Exception ex) {
					return (false, $"Assembly validation failed: {ex.Message}");
				}
			}

			return (true, "Valid dump");
		}
		catch (Exception ex) {
			return (false, $"Validation error: {ex.Message}");
		}
	}

	private async Task<DumpResult> DumpSingleModuleAsync(
		IDumper dumper,
		nuint handle,
		dnlib.PE.ImageLayout layout,
		string name,
		string outputDir,
		BatchDumpOptions options) {

		var safeName = DumperBase.EnsureValidFileName(name);
		var filePath = DumperBase.EnsureNoRepeatFileName(outputDir, safeName);

		try {
			bool success = await dumper.DumpModuleAsync(handle, layout, filePath);

			if (!success) {
				logger.LogWarning("Failed to dump module {ModuleName}", name);
				return new DumpResult {
					ModuleName = name,
					FilePath = filePath,
					Success = false,
					Error = "Dump operation failed"
				};
			}

			var fileInfo = new FileInfo(filePath);
			var result = new DumpResult {
				ModuleName = name,
				FilePath = filePath,
				Success = true,
				FileSize = fileInfo.Length
			};

			logger.LogPerformance($"DumpModule: {name}", DateTime.UtcNow.Subtract(DateTime.UtcNow), fileInfo.Length);

			if (options.ValidateDump) {
				var (isValid, message) = ValidateDumpFile(filePath);
				result = result with { IsValid = isValid, ValidationMessage = message };
			}

			if (options.DetectObfuscation) {
				try {
					using var module = ModuleDefMD.Load(filePath);
					var analyzer = new ObfuscationAnalyzer(module);
					result = result with { ObfuscationInfo = analyzer.Analyze() };
				}
				catch {
					// Obfuscation detection failure is not critical
				}
			}

			return result;
		}
		catch (Exception ex) {
			logger.LogError($"Exception during module dump: {name}", ex);
			return new DumpResult {
				ModuleName = name,
				FilePath = filePath,
				Success = false,
				Error = ex.Message
			};
		}
	}

	private static async Task ExportResultsToJsonAsync(IEnumerable<DumpResult> results, string outputPath) {
		var options = new JsonSerializerOptions {
			WriteIndented = true,
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};

		await File.WriteAllTextAsync(outputPath, JsonSerializer.Serialize(results, options));
	}
}
