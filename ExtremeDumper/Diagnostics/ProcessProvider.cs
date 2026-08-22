using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Implementation of process provider
/// </summary>
public sealed class ProcessProvider : IProcessProvider {
	private readonly IDumperLogger logger;
	private readonly IRuntimeAnalyzer runtimeAnalyzer;

	public ProcessProvider(IDumperLogger logger, IRuntimeAnalyzer runtimeAnalyzer) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
		this.runtimeAnalyzer = runtimeAnalyzer ?? throw new ArgumentNullException(nameof(runtimeAnalyzer));
	}

	public async Task<IEnumerable<ProcessInfo>> EnumerateProcessesAsync() {
		return await Task.Run(() => {
			var processes = new List<ProcessInfo>();

			try {
				foreach (var process in Process.GetProcesses()) {
					try {
						var processInfo = new ProcessInfo {
							Id = (uint)process.Id,
							Name = process.ProcessName,
							FilePath = process.MainModule?.FileName ?? string.Empty,
							HasManagedCode = false,
							ManagedRuntime = null
						};

						processes.Add(processInfo);
					}
					catch {
						continue;
					}
				}
			}
			catch (Exception ex) {
				logger.LogError("Failed to enumerate processes", ex);
			}

			return processes;
		});
	}

	public async Task<ProcessInfo?> GetProcessByIdAsync(uint processId) {
		return await Task.Run(() => {
			try {
				var process = Process.GetProcessById((int)processId);
				return new ProcessInfo {
					Id = (uint)process.Id,
					Name = process.ProcessName,
					FilePath = process.MainModule?.FileName ?? string.Empty,
					HasManagedCode = false,
					ManagedRuntime = null
				};
			}
			catch (Exception ex) {
				logger.LogError($"Failed to get process {processId}", ex);
				return null;
			}
		});
	}

	public async Task<IEnumerable<ProcessInfo>> EnumerateManagedProcessesAsync() {
		var allProcesses = await EnumerateProcessesAsync();
		var managedProcesses = new List<ProcessInfo>();

		foreach (var processInfo in allProcesses) {
			try {
				var hasManaged = await runtimeAnalyzer.HasManagedCodeAsync(processInfo.Id);
				if (hasManaged) {
					var version = await runtimeAnalyzer.GetPrimaryRuntimeVersionAsync(processInfo.Id);
					var updatedProcess = processInfo with {
						HasManagedCode = true,
						ManagedRuntime = version
					};
					managedProcesses.Add(updatedProcess);
				}
			}
			catch (Exception ex) {
				logger.LogDebug($"Could not analyze process {processInfo.Id}");
			}
		}

		return managedProcesses;
	}
}
