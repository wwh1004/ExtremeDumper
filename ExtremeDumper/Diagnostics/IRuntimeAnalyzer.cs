using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Modern async interface for runtime analysis
/// </summary>
public interface IRuntimeAnalyzer {
	/// <summary>
	/// Analyze all .NET runtimes in a process asynchronously
	/// </summary>
	Task<List<RuntimeInfo>> AnalyzeProcessAsync(uint processId);

	/// <summary>
	/// Check if a process has managed code
	/// </summary>
	Task<bool> HasManagedCodeAsync(uint processId);

	/// <summary>
	/// Get primary runtime version
	/// </summary>
	Task<string?> GetPrimaryRuntimeVersionAsync(uint processId);

	/// <summary>
	/// Enumerate managed modules in a process
	/// </summary>
	Task<IEnumerable<AssemblyInfo>> EnumerateManagedModulesAsync(uint processId);

	/// <summary>
	/// Export runtime information to JSON
	/// </summary>
	Task<string> ExportToJsonAsync(List<RuntimeInfo> runtimeInfos);
}

/// <summary>
/// Information about a .NET runtime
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
