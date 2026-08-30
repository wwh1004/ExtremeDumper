using System.Collections.Generic;
using System.Linq;
using Microsoft.Diagnostics.Runtime;

namespace ExtremeDumper.Diagnostics;

/// <summary>
/// One method in a module, whether or not it has been JIT-compiled yet
/// </summary>
public sealed record JitMethodInfo(uint MetadataToken, string Name, string TypeName, ulong NativeCode, MethodCompilationType CompilationType) {
	/// <summary>
	/// <see langword="false"/> means the method has not been called yet and has no native code
	/// </summary>
	public bool IsJitted => NativeCode != 0;
}

/// <summary>
/// Enumerates JIT-compiled and not-yet-JIT-compiled methods of a module, via ClrMD.
/// Modeled on the attach/enumerate/detach pattern in <see cref="ManagedModulesProvider"/>.
/// </summary>
public static class JitAnalyzer {
	public static IEnumerable<JitMethodInfo> EnumerateMethods(uint processId, nuint moduleImageBase) {
		using var dataTarget = DataTarget.AttachToProcess((int)processId, false);
		foreach (var runtime in dataTarget.ClrVersions.Select(t => t.CreateRuntime())) {
			ClrModule? module = null;
			foreach (var domain in runtime.AppDomains) {
				foreach (var candidate in domain.Modules) {
					if (candidate.ImageBase == (ulong)moduleImageBase) {
						module = candidate;
						break;
					}
				}
				if (module is not null)
					break;
			}
			if (module is null)
				continue;

			foreach (var (methodTable, _) in module.EnumerateTypeDefToMethodTableMap()) {
				var type = runtime.GetTypeByMethodTable(methodTable);
				if (type is null)
					continue;

				foreach (var method in type.Methods) {
					yield return new JitMethodInfo(unchecked((uint)method.MetadataToken), method.Name ?? string.Empty, type.Name ?? string.Empty, method.NativeCode, method.CompilationType);
				}
			}
		}
	}
}
