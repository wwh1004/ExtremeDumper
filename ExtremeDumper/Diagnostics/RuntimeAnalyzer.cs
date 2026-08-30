using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using dnlib.DotNet;
using Microsoft.Diagnostics.Runtime;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Extended diagnostics for .NET runtime analysis using modern libraries
/// </summary>
public static class RuntimeAnalyzer {
    /// <summary>
    /// Information about a .NET runtime in a process
    /// </summary>
    public record RuntimeInfo(
        string Version,
        string Flavor,
        long ModuleAddress,
        bool IsDesktop,
        bool IsCore,
        bool IsNativeAOT,
        List<AppDomainInfo> AppDomains,
        List<AssemblyInfo> Assemblies,
        DateTime AnalysisTime
    );

    /// <summary>
    /// Information about an AppDomain
    /// </summary>
    public record AppDomainInfo(
        string Name,
        ulong Address,
        int AssemblyCount,
        bool IsDefault
    );

    /// <summary>
    /// Information about a loaded assembly
    /// </summary>
    public record AssemblyInfo(
        string Name,
        string? Location,
        ulong LoadAddress,
        long Size,
        bool IsDynamic,
        bool IsInMemory,
        string? ObfuscationStatus
    );

    /// <summary>
    /// Analyze all .NET runtimes in a process
    /// </summary>
    public static async Task<List<RuntimeInfo>> AnalyzeProcessAsync(uint processId) {
        var results = new List<RuntimeInfo>();
        
        await Task.Run(() => {
            using var dataTarget = DataTarget.AttachToProcess((int)processId, false);

            foreach (var clrVersion in dataTarget.ClrVersions) {
                try {
                    var runtime = clrVersion.CreateRuntime();
                    var info = ExtractRuntimeInfo(runtime);
                    results.Add(info);
                }
                catch (Exception) {
                    // Skip failed runtime analysis
                }
            }
        });
        
        return results;
    }

    private static RuntimeInfo ExtractRuntimeInfo(ClrRuntime runtime) {
        var appDomains = new List<AppDomainInfo>();
        var assemblies = new List<AssemblyInfo>();
        
        foreach (var domain in runtime.AppDomains) {
            var domainInfo = new AppDomainInfo(
                domain.Name ?? "Unknown",
                domain.Address,
                domain.Modules.Length,
                false // .NET Core/ClrMD 3.1 has no system-domain concept; only .NET Framework did
            );
            appDomains.Add(domainInfo);
            
            if (domain.Modules != null) {
                foreach (var module in domain.Modules) {
                    if (module.ImageBase == 0) continue;
                    
                    var assemblyInfo = new AssemblyInfo(
                        GetAssemblyName(module),
                        GetAssemblyLocation(module),
                        module.ImageBase,
                        (long)module.Size,
                        module.IsDynamic,
                        string.IsNullOrEmpty(module.Name),
                        DetectObfuscation(module)
                    );
                    assemblies.Add(assemblyInfo);
                }
            }
        }
        
        return new RuntimeInfo(
            runtime.ClrInfo.Version.ToString(),
            runtime.ClrInfo.Flavor.ToString(),
            (long)runtime.ClrInfo.ModuleInfo.ImageBase,
            runtime.ClrInfo.Flavor == ClrFlavor.Desktop,
            runtime.ClrInfo.Flavor == ClrFlavor.Core,
            false, // NativeAOT detection would require additional checks
            appDomains,
            assemblies,
            DateTime.UtcNow
        );
    }

    private static string GetAssemblyName(ClrModule module) {
        if (string.IsNullOrEmpty(module.Name)) {
            return "Unknown";
        }
        
        if (module.Name.Contains(",")) {
            return module.Name.Split(',')[0].Trim();
        }
        
        return Path.GetFileNameWithoutExtension(module.Name);
    }

    private static string? GetAssemblyLocation(ClrModule module) {
        if (string.IsNullOrEmpty(module.Name)) {
            return null;
        }
        
        if (module.Name.Contains(",")) {
            return null; // In-memory assembly
        }
        
        return module.Name;
    }

    private static string? DetectObfuscation(ClrModule module) {
        // Basic obfuscation detection based on module characteristics
        if (string.IsNullOrEmpty(module.Name)) {
            return "Possibly obfuscated (no file path)";
        }
        
        // Could be enhanced with more sophisticated detection
        return null;
    }

    /// <summary>
    /// Export runtime information to JSON
    /// </summary>
    public static async Task<string> ExportToJsonAsync(List<RuntimeInfo> runtimeInfos) {
        var options = new System.Text.Json.JsonSerializerOptions {
            WriteIndented = true,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        };
        
        return await Task.Run(() => 
            System.Text.Json.JsonSerializer.Serialize(runtimeInfos, options)
        );
    }

    /// <summary>
    /// Find all managed modules across all runtimes
    /// </summary>
    public static IEnumerable<(ulong Address, long Size, string Name, string RuntimeVersion)> EnumerateManagedModules(uint processId) {
        using var dataTarget = DataTarget.AttachToProcess((int)processId, false);

        foreach (var clrVersion in dataTarget.ClrVersions) {
            ClrRuntime? runtime;
            try {
                runtime = clrVersion.CreateRuntime();
            }
            catch {
                // Skip failed runtime creation
                continue;
            }

            string version = runtime.ClrInfo.Version.ToString();

            foreach (var domain in runtime.AppDomains) {
                if (domain.Modules == null) continue;

                foreach (var module in domain.Modules) {
                    if (module.ImageBase == 0) continue;

                    yield return (
                        module.ImageBase,
                        (long)module.Size,
                        GetAssemblyName(module),
                        version
                    );
                }
            }
        }
    }

    /// <summary>
    /// Check if a process has any .NET runtime loaded
    /// </summary>
    public static bool HasManagedCode(uint processId) {
        try {
            using var dataTarget = DataTarget.AttachToProcess((int)processId, false);
            return dataTarget.ClrVersions.Any();
        }
        catch {
            return false;
        }
    }

    /// <summary>
    /// Get the primary .NET runtime version in a process
    /// </summary>
    public static string? GetPrimaryRuntimeVersion(uint processId) {
        try {
            using var dataTarget = DataTarget.AttachToProcess((int)processId, false);
            return dataTarget.ClrVersions.FirstOrDefault()?.Version.ToString();
        }
        catch {
            return null;
        }
    }
}
