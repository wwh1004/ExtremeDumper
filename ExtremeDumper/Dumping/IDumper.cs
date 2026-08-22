using System;
using System.Threading;
using System.Threading.Tasks;
using dnlib.PE;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Enhanced dumper interface with async support and cancellation
/// </summary>
public interface IDumper : IAsyncDisposable {
	/// <summary>
	/// Dump a specified module to file asynchronously
	/// </summary>
	Task<bool> DumpModuleAsync(
		nuint moduleHandle,
		ImageLayout imageLayout,
		string filePath,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Dump all .NET modules in a process asynchronously
	/// </summary>
	Task<int> DumpProcessAsync(
		string directoryPath,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Legacy synchronous dump for backward compatibility
	/// </summary>
	[Obsolete("Use DumpModuleAsync instead")]
	bool DumpModule(nuint moduleHandle, ImageLayout imageLayout, string filePath);

	/// <summary>
	/// Legacy synchronous dump process for backward compatibility
	/// </summary>
	[Obsolete("Use DumpProcessAsync instead")]
	int DumpProcess(string directoryPath);
}
