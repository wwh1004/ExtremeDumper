using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using dnlib.DotNet;
using ImageLayout = dnlib.PE.ImageLayout;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Batch dumping operations for multiple modules
/// </summary>
public static class BatchDumper {
    /// <summary>
    /// Options for batch dumping
    /// </summary>
    public record BatchDumpOptions {
        public bool ValidateDump { get; init; } = true;
        public bool DetectObfuscation { get; init; } = true;
        public bool ExportToJson { get; init; } = false;
        public string? JsonOutputPath { get; init; } = null;
        public int MaxConcurrency { get; init; } = Environment.ProcessorCount;
        public bool AutoUnpack { get; init; } = true;
    }

    /// <summary>
    /// Result of a single dump operation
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
    /// Perform batch dumping on multiple modules
    /// </summary>
    public static async Task<DumpResult[]> DumpModulesAsync(
        IDumper dumper,
        IEnumerable<(nuint Handle, ImageLayout Layout, string Name)> modules,
        string outputDirectory,
        BatchDumpOptions? options = null) {
        
        options ??= new BatchDumpOptions();
        Directory.CreateDirectory(outputDirectory);

        var results = new List<DumpResult>();
        var semaphore = new SemaphoreSlim(options.MaxConcurrency);
        var tasks = new List<Task<DumpResult>>();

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

        return results.ToArray();
    }

    private static async Task<DumpResult> DumpSingleModuleAsync(
        IDumper dumper,
        nuint handle,
        ImageLayout layout,
        string name,
        string outputDir,
        BatchDumpOptions options) {
        
        var safeName = DumperBase.EnsureValidFileName(name);
        var filePath = Path.Combine(outputDir, safeName);
        
        // Check for duplicate names
        filePath = DumperBase.EnsureNoRepeatFileName(outputDir, safeName);

        try {
            bool success = dumper.DumpModule(handle, layout, filePath);
            
            if (!success) {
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

            // Validation
            if (options.ValidateDump) {
                var (isValid, message) = ValidateDumpFile(filePath);
                result = result with { IsValid = isValid, ValidationMessage = message };
            }

            // Obfuscation detection
            if (options.DetectObfuscation) {
                result = result with { ObfuscationInfo = await AnalyzeObfuscationAsync(filePath) };
            }

            return result;
        }
        catch (Exception ex) {
            return new DumpResult {
                ModuleName = name,
                FilePath = filePath,
                Success = false,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// Validate dumped file integrity
    /// </summary>
    public static (bool IsValid, string Message) ValidateDumpFile(string filePath) {
        try {
            if (!File.Exists(filePath)) {
                return (false, "File does not exist");
            }

            var fileBytes = File.ReadAllBytes(filePath);
            if (fileBytes.Length < 64) {
                return (false, "File too small to be valid PE");
            }

            // Check DOS header
            if (fileBytes[0] != 0x4D || fileBytes[1] != 0x5A) {
                return (false, "Invalid DOS header");
            }

            // Try to load as assembly if it's a .NET module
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

    /// <summary>
    /// Analyze assembly for obfuscation patterns
    /// </summary>
    public static async Task<ObfuscationInfo?> AnalyzeObfuscationAsync(string filePath) {
        try {
            using var module = ModuleDefMD.Load(filePath);
            var analyzer = new ObfuscationAnalyzer(module);
            return await Task.FromResult(analyzer.Analyze());
        }
        catch {
            return null;
        }
    }

    private static async Task ExportResultsToJsonAsync(IEnumerable<DumpResult> results, string outputPath) {
        var options = new JsonSerializerOptions {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        await File.WriteAllTextAsync(outputPath, JsonSerializer.Serialize(results, options));
    }
}
