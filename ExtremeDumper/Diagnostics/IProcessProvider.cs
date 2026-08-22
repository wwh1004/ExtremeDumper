using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Modern async interface for process enumeration
/// </summary>
public interface IProcessProvider {
	/// <summary>
	/// Enumerate all processes asynchronously
	/// </summary>
	Task<IEnumerable<ProcessInfo>> EnumerateProcessesAsync();

	/// <summary>
	/// Get process information by ID
	/// </summary>
	Task<ProcessInfo?> GetProcessByIdAsync(uint processId);

	/// <summary>
	/// Get processes with managed code
	/// </summary>
	Task<IEnumerable<ProcessInfo>> EnumerateManagedProcessesAsync();
}

/// <summary>
/// Information about a process
/// </summary>
public record ProcessInfo {
	public uint Id { get; init; }
	public string Name { get; init; } = string.Empty;
	public string FilePath { get; init; } = string.Empty;
	public bool HasManagedCode { get; init; }
	public string? ManagedRuntime { get; init; }
}
