using System;
using System.Threading.Tasks;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Implementation of dumper factory using dependency injection
/// </summary>
public sealed class DumperFactory : IDumperFactory {
	private readonly IDumperLogger logger;

	public DumperFactory(IDumperLogger logger) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public IDumper Create(uint processId, DumperType type = DumperType.Normal) {
		if (processId == 0) {
			throw new ArgumentException("Process ID cannot be zero", nameof(processId));
		}

		try {
			switch (type) {
				case DumperType.AntiAntiDump:
					logger.LogInformation("Creating AntiAntiDump dumper for process {ProcessId}", processId);
					return new AntiAntiDumper(processId, logger);

				case DumperType.MemoryScan:
					logger.LogInformation("Creating MemoryScan dumper for process {ProcessId}", processId);
					return new MemoryScanDumper(processId, logger);

				case DumperType.Normal:
				default:
					logger.LogInformation("Creating Normal dumper for process {ProcessId}", processId);
					return new NormalDumper(processId, logger);
			}
		}
		catch (Exception ex) {
			logger.LogError($"Failed to create dumper for process {processId}", ex);
			throw;
		}
	}

	public async ValueTask<IDumper> CreateAsync(uint processId, DumperType type = DumperType.Normal) {
		return await Task.Run(() => Create(processId, type));
	}
}
