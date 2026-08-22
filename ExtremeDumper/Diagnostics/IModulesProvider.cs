using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Modern async interface for module enumeration
/// </summary>
public interface IModulesProvider {
	/// <summary>
	/// Enumerate modules for a process asynchronously
	/// </summary>
	Task<IEnumerable<ModuleInfo>> EnumerateModulesAsync(uint processId);

	/// <summary>
	/// Get module information by name
	/// </summary>
	Task<ModuleInfo?> GetModuleByNameAsync(uint processId, string moduleName);
}

/// <summary>
/// Information about a module
/// </summary>
public record ModuleInfo {
	public string Name { get; init; } = string.Empty;
	public string FilePath { get; init; } = string.Empty;
	public nuint ImageBase { get; init; }
	public int ImageSize { get; init; }
	public bool IsManaged { get; init; }
}
