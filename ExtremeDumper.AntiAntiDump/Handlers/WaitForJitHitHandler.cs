using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Threading;

namespace ExtremeDumper.AntiAntiDump.Handlers;

/// <summary>
/// Not transmitted over the wire — <see cref="WaitForJitHitResult.Outcome"/> carries this as a <see cref="byte"/>
/// </summary>
public enum JitHitOutcome : byte {
	Hit = 0,
	TimedOut = 1,
	Cancelled = 2,
	MethodNotFound = 3,
}

public sealed class WaitForJitHitParameters : ISerializable {
	public ModuleInfo Module = new();
	public uint MethodToken;
	public int PollIntervalMs = 5;
	public int TimeoutMs = 30000;
	/// <summary>
	/// Name of a host-created <see cref="EventWaitHandle"/> the wait can poll to cancel early; empty means no cancel is possible
	/// </summary>
	public string CancelEventName = string.Empty;

	bool ISerializable.Serialize(Stream destination) => SimpleSerializer.Write(destination, this);

	bool ISerializable.Deserialize(Stream source) => SimpleSerializer.Read(source, this);
}

public sealed class WaitForJitHitResult : ISerializable {
	public byte Outcome;
	public long ElapsedMilliseconds;

	bool ISerializable.Serialize(Stream destination) => SimpleSerializer.Write(destination, this);

	bool ISerializable.Deserialize(Stream source) => SimpleSerializer.Read(source, this);
}

sealed class WaitForJitHitHandler : ICommandHandler {
	public AADCommand Command => AADCommand.WaitForJitHit;

	public Type ParametersType => typeof(WaitForJitHitParameters);

	public Type ResultType => typeof(WaitForJitHitResult);

	public bool Execute(ISerializable parameters_, [NotNullWhen(true)] out ISerializable? result_) {
		result_ = null;
		if (parameters_ is not WaitForJitHitParameters parameters)
			return false;

		var method = FindMethod(parameters.Module, parameters.MethodToken);
		if (method is null) {
			result_ = new WaitForJitHitResult { Outcome = (byte)JitHitOutcome.MethodNotFound, ElapsedMilliseconds = 0 };
			return true;
		}

		EventWaitHandle? cancelEvent = null;
		if (!string.IsNullOrEmpty(parameters.CancelEventName)) {
			try {
				cancelEvent = EventWaitHandle.OpenExisting(parameters.CancelEventName);
			}
			catch {
				cancelEvent = null;
			}
		}

		try {
			IntPtr initialPtr = method.MethodHandle.GetFunctionPointer();
			int pollIntervalMs = Math.Max(1, parameters.PollIntervalMs);
			var stopwatch = Stopwatch.StartNew();

			while (true) {
				if (cancelEvent is not null && cancelEvent.WaitOne(0)) {
					result_ = new WaitForJitHitResult { Outcome = (byte)JitHitOutcome.Cancelled, ElapsedMilliseconds = stopwatch.ElapsedMilliseconds };
					return true;
				}

				if (method.MethodHandle.GetFunctionPointer() != initialPtr) {
					result_ = new WaitForJitHitResult { Outcome = (byte)JitHitOutcome.Hit, ElapsedMilliseconds = stopwatch.ElapsedMilliseconds };
					return true;
				}

				if (stopwatch.ElapsedMilliseconds >= parameters.TimeoutMs) {
					result_ = new WaitForJitHitResult { Outcome = (byte)JitHitOutcome.TimedOut, ElapsedMilliseconds = stopwatch.ElapsedMilliseconds };
					return true;
				}

				Thread.Sleep(pollIntervalMs);
			}
		}
		finally {
			cancelEvent?.Dispose();
		}
	}

	static MethodBase? FindMethod(ModuleInfo moduleInfo, uint methodToken) {
		var domain = AppDomain.CurrentDomain;
		if (domain.Id != moduleInfo.DomainId)
			return null;

		foreach (var assembly in domain.GetAssemblies()) {
			if (assembly.GetName().Name != moduleInfo.AssemblyName)
				continue;

			foreach (var module in assembly.GetLoadedModules()) {
				if (module.ScopeName != moduleInfo.Name)
					continue;

				try {
					return module.ResolveMethod(unchecked((int)methodToken));
				}
				catch {
					return null;
				}
			}
		}
		return null;
	}
}
