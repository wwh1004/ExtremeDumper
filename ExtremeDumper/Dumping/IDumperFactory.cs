using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using dnlib.PE;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Modern async factory for creating dumper instances
/// </summary>
public interface IDumperFactory {
	/// <summary>
	/// Create a dumper for the specified process
	/// </summary>
	IDumper Create(uint processId, DumperType type = DumperType.Normal);

	/// <summary>
	/// Create a dumper asynchronously
	/// </summary>
	ValueTask<IDumper> CreateAsync(uint processId, DumperType type = DumperType.Normal);
}

/// <summary>
/// Types of dumper implementations
/// </summary>
public enum DumperType {
	Normal = 0,
	AntiAntiDump = 1,
	MemoryScan = 2
}
