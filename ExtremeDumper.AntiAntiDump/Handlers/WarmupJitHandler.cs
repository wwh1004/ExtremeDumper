using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace ExtremeDumper.AntiAntiDump.Handlers;

public sealed class WarmupJitParameters : ISerializable {
	/// <summary>
	/// Module <see cref="Module.ScopeName"/> to restrict warmup to; empty means all loaded modules
	/// </summary>
	public string ModuleNameFilter = string.Empty;

	bool ISerializable.Serialize(Stream destination) => SimpleSerializer.Write(destination, this);

	bool ISerializable.Deserialize(Stream source) => SimpleSerializer.Read(source, this);
}

public sealed class WarmupJitResult : ISerializable {
	public int Attempted;
	public int Succeeded;
	public int Failed;

	bool ISerializable.Serialize(Stream destination) => SimpleSerializer.Write(destination, this);

	bool ISerializable.Deserialize(Stream source) => SimpleSerializer.Read(source, this);
}

sealed class WarmupJitHandler : ICommandHandler {
	public AADCommand Command => AADCommand.WarmupJit;

	public Type ParametersType => typeof(WarmupJitParameters);

	public Type ResultType => typeof(WarmupJitResult);

	public bool Execute(ISerializable parameters_, [NotNullWhen(true)] out ISerializable? result_) {
		result_ = null;
		if (parameters_ is not WarmupJitParameters parameters)
			return false;

		int attempted = 0;
		int succeeded = 0;
		int failed = 0;

		foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
			foreach (var module in assembly.GetLoadedModules()) {
				if (!string.IsNullOrEmpty(parameters.ModuleNameFilter) && module.ScopeName != parameters.ModuleNameFilter)
					continue;

				Type[] types;
				try {
					types = module.GetTypes();
				}
				catch (ReflectionTypeLoadException ex) {
					types = ex.Types.Where(t => t is not null).ToArray()!;
				}
				catch {
					continue;
				}

				foreach (var type in types) {
					if (type.ContainsGenericParameters)
						continue;

					MethodBase[] methods;
					try {
						methods = type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
							.Cast<MethodBase>()
							.Concat(type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
							.ToArray();
					}
					catch {
						continue;
					}

					foreach (var method in methods) {
						if (method.IsAbstract || method.ContainsGenericParameters)
							continue;

						attempted++;
						try {
							RuntimeHelpers.PrepareMethod(method.MethodHandle);
							succeeded++;
						}
						catch {
							failed++;
						}
					}
				}
			}
		}

		result_ = new WarmupJitResult { Attempted = attempted, Succeeded = succeeded, Failed = failed };
		return true;
	}
}
