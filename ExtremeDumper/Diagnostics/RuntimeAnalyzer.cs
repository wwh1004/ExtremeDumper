using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Diagnostics.Runtime;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// Implementation of runtime analyzer
/// </summary>
public sealed class RuntimeAnalyzer : IRuntimeAnalyzer {
	private readonly IDumperLogger logger;

	public RuntimeAnalyzer(IDumperLogger logger) {
		this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task<List<RuntimeInfo>> AnalyzeProcessAsync(uint processId) {
		var results = new List<RuntimeInfo>();

		await Task.Run(() => {
			try {
				using var dataTarget = DataTarget.AttachToProcess((int)processId, 1000, AttachFlag.Passive);

				foreach (var clrVersion in dataTarget.ClrVersions) {
					try {
						var runtime = clrVersion.CreateRuntime();
						var info = ExtractRuntimeInfo(runtime);
						results.Add(info);

						logger.LogInformation("Found .NET runtime: {Version} ({Flavor})", info.Version, info.Flavor);
					}
					catch (Exception ex) {
						logger.LogWarning("Failed to analyze runtime version");
					}
				}
			}
			catch (Exception ex) {
				logger.LogError($"Failed to analyze process {processId}", ex);
			}
		});

		return results;
	}

	public async Task<bool> HasManagedCodeAsync(uint processId) {
		return await Task.Run(() => {
			try {
				using var dataTarget = DataTarget.AttachToProcess((int)processId, 1000, AttachFlag.Passive);
				return dataTarget.ClrVersions.Any();
			}
			catch {
				return false;
			}
		});
	}

	public async Task<string?> GetPrimaryRuntimeVersionAsync(uint processId) {
		return await Task.Run(() => {
			try {
				using var dataTarget = DataTarget.AttachToProcess((int)processId, 1000, AttachFlag.Passive);
				return dataTarget.ClrVersions.FirstOrDefault()?.Version.ToString();
			}
			catch {
				return null;
			}
		});
	}

	public async Task<IEnumerable<AssemblyInfo>> EnumerateManagedModulesAsync(uint processId) {
		return await Task.Run(() => EnumerateManagedModules(processId));
	}

	public async Task<string> ExportToJsonAsync(List<RuntimeInfo> runtimeInfos) {
		return await Task.Run(() => {
			var options = new System.Text.Json.JsonSerializerOptions {
				WriteIndented = true,
				PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
			};

			return System.Text.Json.JsonSerializer.Serialize(runtimeInfos, options);
		});
	}

	private static RuntimeInfo ExtractRuntimeInfo(ClrRuntime runtime) {
		var appDomains = new List<AppDomainInfo>();
		var assemblies = new List<AssemblyInfo>();

		foreach (var domain in runtime.AppDomains) {
			var domainInfo = new AppDomainInfo(
				domain.Name ?? "Unknown",
				domain.Address,
				domain.Modules?.Count ?? 0,
				domain.IsSystemDomain
			);
			appDomains.Add(domainInfo);

			if (domain.Modules != null) {
				foreach (var module in domain.Modules) {
					if (module.ImageBase == 0) continue;

					var assemblyInfo = new AssemblyInfo(
						GetAssemblyName(module),
						GetAssemblyLocation(module),
						module.ImageBase,
						module.Size,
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
			(long)runtime.ClrInfo.ModuleInfo.IndexSize,
			runtime.ClrInfo.Flavor == ClrFlavor.Desktop,
			runtime.ClrInfo.Flavor == ClrFlavor.Core,
			false,
			appDomains,
			assemblies,
			DateTime.UtcNow
		);
	}

	private static IEnumerable<AssemblyInfo> EnumerateManagedModules(uint processId) {
		try {
			using var dataTarget = DataTarget.AttachToProcess((int)processId, 1000, AttachFlag.Passive);

			foreach (var clrVersion in dataTarget.ClrVersions) {
				try {
					var runtime = clrVersion.CreateRuntime();

					foreach (var domain in runtime.AppDomains) {
						if (domain.Modules == null) continue;

						foreach (var module in domain.Modules) {
							if (module.ImageBase == 0) continue;

							yield return new AssemblyInfo(
								GetAssemblyName(module),
								GetAssemblyLocation(module),
								module.ImageBase,
								module.Size,
								module.IsDynamic,
								string.IsNullOrEmpty(module.Name),
								DetectObfuscation(module)
							);
						}
					}
				}
				catch {
					continue;
				}
			}
		}
		catch {
			yield break;
		}
	}

	private static string GetAssemblyName(ClrModule module) {
		if (string.IsNullOrEmpty(module.Name)) {
			return "Unknown";
		}

		if (module.Name.Contains(",")) {
			return module.Name.Split(',')[0].Trim();
		}

		return System.IO.Path.GetFileNameWithoutExtension(module.Name);
	}

	private static string? GetAssemblyLocation(ClrModule module) {
		if (string.IsNullOrEmpty(module.Name)) {
			return null;
		}

		if (module.Name.Contains(",")) {
			return null;
		}

		return module.Name;
	}

	private static string? DetectObfuscation(ClrModule module) {
		if (string.IsNullOrEmpty(module.Name)) {
			return "Possibly obfuscated (no file path)";
		}

		return null;
	}
}
