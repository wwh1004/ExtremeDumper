using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using dnlib.DotNet;
using dnlib.PE;
using ExtremeDumper.Logging;
using NativeSharp;

namespace ExtremeDumper.Dumping;

/// <summary>
/// Base class for dumper implementations with common functionality
/// </summary>
public abstract class DumperBase : IDumper {
	protected readonly NativeProcess process;
	protected readonly IDumperLogger logger;
	private bool disposed;

	public DumperBase(uint processId, IDumperLogger logger) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));

		try {
			process = new NativeProcess(processId);
		}
		catch (Exception ex) {
			logger.LogError($"Failed to open process {processId}", ex);
			throw;
		}
	}

	public abstract Task<bool> DumpModuleAsync(
		nuint moduleHandle,
		ImageLayout imageLayout,
		string filePath,
		CancellationToken cancellationToken = default);

	public abstract Task<int> DumpProcessAsync(
		string directoryPath,
		CancellationToken cancellationToken = default);

	[Obsolete("Use DumpModuleAsync instead")]
	public virtual bool DumpModule(nuint moduleHandle, ImageLayout imageLayout, string filePath) {
		return DumpModuleAsync(moduleHandle, imageLayout, filePath).GetAwaiter().GetResult();
	}

	[Obsolete("Use DumpProcessAsync instead")]
	public virtual int DumpProcess(string directoryPath) {
		return DumpProcessAsync(directoryPath).GetAwaiter().GetResult();
	}

	protected static string EnsureValidFileName(string fileName) {
		if (string.IsNullOrEmpty(fileName)) {
			return string.Empty;
		}

		var invalidChars = Path.GetInvalidFileNameChars();
		var result = new System.Text.StringBuilder();

		foreach (var chr in fileName) {
			if (!((IList<char>)invalidChars).Contains(chr)) {
				result.Append(chr);
			}
		}

		return result.ToString();
	}

	protected static string EnsureNoRepeatFileName(string directoryPath, string fileName) {
		var filePath = Path.Combine(directoryPath, fileName);

		if (!File.Exists(filePath)) {
			return filePath;
		}

		var name = Path.GetFileNameWithoutExtension(fileName);
		var extension = Path.GetExtension(fileName);
		int counter = 1;

		while (File.Exists(Path.Combine(directoryPath, $"{name}_{counter}{extension}"))) {
			counter++;
		}

		return Path.Combine(directoryPath, $"{name}_{counter}{extension}");
	}

	public async ValueTask DisposeAsync() {
		if (disposed) {
			return;
		}

		disposed = true;
		process?.Dispose();
		await Task.CompletedTask;
	}
}
