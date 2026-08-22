using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Implementation of modules provider
/// </summary>
public sealed class ModulesProvider : IModulesProvider {
	private readonly IDumperLogger logger;

	public ModulesProvider(IDumperLogger logger) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task<IEnumerable<ModuleInfo>> EnumerateModulesAsync(uint processId) {
		return await Task.Run(() => EnumerateModules(processId));
	}

	public async Task<ModuleInfo?> GetModuleByNameAsync(uint processId, string moduleName) {
		if (string.IsNullOrWhiteSpace(moduleName)) {
			return null;
		}

		var modules = await EnumerateModulesAsync(processId);
		return modules.FirstOrDefault(m => 
			m.Name.Equals(moduleName, StringComparison.OrdinalIgnoreCase));
	}

	private IEnumerable<ModuleInfo> EnumerateModules(uint processId) {
		try {
			var runtimeAnalyzer = new RuntimeAnalyzer(logger);
			var managedModules = runtimeAnalyzer.EnumerateManagedModulesAsync(processId).Result;

			foreach (var module in managedModules) {
				yield return new ModuleInfo {
					Name = module.Name,
					FilePath = module.Location ?? "InMemory",
					ImageBase = module.LoadAddress,
					ImageSize = (int)module.Size,
					IsManaged = true
				};
			}
		}
		catch (Exception ex) {
			logger.LogError($"Failed to enumerate modules for process {processId}", ex);
		}
	}
}
