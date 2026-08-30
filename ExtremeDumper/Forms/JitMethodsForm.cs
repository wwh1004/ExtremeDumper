using System;
using System.Threading;
using System.Windows.Forms;
using ExtremeDumper.AntiAntiDump;
using ExtremeDumper.Diagnostics;
using ExtremeDumper.Logging;

namespace ExtremeDumper.Forms;

partial class JitMethodsForm : Form {
	readonly uint processId;
	readonly nuint moduleImageBase;
	readonly bool antiAntiDumpEnabled;

	public event EventHandler<JitHitArmedEventArgs>? HitArmed;

	public JitMethodsForm(uint processId, nuint moduleImageBase, bool antiAntiDumpEnabled) {
		InitializeComponent();
		Utils.ScaleByDpi(this);
		this.processId = processId;
		this.moduleImageBase = moduleImageBase;
		this.antiAntiDumpEnabled = antiAntiDumpEnabled;
		Text = TitleComposer.Compose(true, "JIT Methods", Formatter.FormatHex(moduleImageBase), null);
		Utils.EnableDoubleBuffer(lvwJitMethods);
		lvwJitMethods.ListViewItemSorter = new ListViewItemSorter(lvwJitMethods, new[] { TypeCode.String, TypeCode.String, TypeCode.String, TypeCode.String, TypeCode.String, TypeCode.String }) { AllowHexLeading = true };
		RefreshMethodList();
	}

	#region Events
	void lvwJitMethods_Resize(object sender, EventArgs e) {
		lvwJitMethods.AutoResizeColumns(true);
	}

	void mnuRefreshJitMethodList_Click(object sender, EventArgs e) {
		RefreshMethodList();
	}

	async void mnuArmHitTrigger_Click(object sender, EventArgs e) {
		if (lvwJitMethods.SelectedItems.Count == 0)
			return;
		if (lvwJitMethods.SelectedItems[0].Tag is not JitMethodInfo method)
			return;
		if (method.IsJitted) {
			Logger.Error("Method is already JIT-compiled, nothing to wait for.");
			return;
		}

		ExtremeDumper.AntiAntiDump.ModuleInfo? moduleInfo = null;
		AADClient? client = null;

		await System.Threading.Tasks.Task.Run(() => {
			try {
				moduleInfo = ResolveAADModuleInfo();
				if (moduleInfo is null) {
					Logger.Error("Can't resolve module through AntiAntiDump. Enable AntiAntiDump first.");
					return;
				}

				client = AADExtensions.EnumerateAADClients(processId).FirstOrDefaultClientFor(moduleInfo);
				if (client is null) {
					Logger.Error("Can't find an AntiAntiDump client owning this module.");
					return;
				}
			}
			catch (Exception ex) {
				Logger.Error("Exception occurred while arming hit-trigger.");
				Logger.Exception(ex);
			}
		});

		if (moduleInfo is null || client is null) {
			return;
		}

		var cancelEvent = new EventWaitHandle(false, EventResetMode.ManualReset, $"ExtremeDumper_JitHit_{Guid.NewGuid():N}");
		var parameters = new Handlers.WaitForJitHitParameters {
			Module = moduleInfo,
			MethodToken = method.MetadataToken,
			CancelEventName = cancelEvent.Name ?? string.Empty
		};

		var waitTask = System.Threading.Tasks.Task.Run(() => client.WaitForJitHit(parameters, out var result) ? result : null);
		HitArmed?.Invoke(this, new JitHitArmedEventArgs(moduleImageBase, waitTask, cancelEvent));
	}
	#endregion

	void RefreshMethodList() {
		lvwJitMethods.Items.Clear();
		foreach (var method in JitAnalyzer.EnumerateMethods(processId, moduleImageBase)) {
			var listViewItem = new ListViewItem(method.Name);
			listViewItem.SubItems.Add(method.TypeName);
			listViewItem.SubItems.Add(Formatter.FormatHex(method.MetadataToken));
			listViewItem.SubItems.Add(method.IsJitted ? Formatter.FormatHex(method.NativeCode) : string.Empty);
			listViewItem.SubItems.Add(method.CompilationType.ToString());
			listViewItem.SubItems.Add(method.IsJitted ? "Yes" : "No");
			listViewItem.Tag = method;
			lvwJitMethods.Items.Add(listViewItem);
		}
		lvwJitMethods.AutoResizeColumns(false);
		mnuArmHitTrigger.Enabled = antiAntiDumpEnabled;
	}

	AntiAntiDump.ModuleInfo? ResolveAADModuleInfo() {
		foreach (var client in AADExtensions.EnumerateAADClients(processId)) {
			foreach (var module in client.EnumerateModules()) {
				var peInfo = client.GetPEInfo(module);
				if (peInfo.IsInvalid)
					continue;
				if ((nuint)peInfo.LoadedLayout.ImageBase == moduleImageBase)
					return module;
			}
		}
		return null;
	}

	protected override void Dispose(bool disposing) {
		if (disposing) {
			components?.Dispose();
		}
		base.Dispose(disposing);
	}
}

public sealed class JitHitArmedEventArgs : EventArgs {
	public nuint ModuleImageBase { get; }
	public System.Threading.Tasks.Task<AntiAntiDump.Handlers.WaitForJitHitResult?> WaitTask { get; }
	public EventWaitHandle CancelEvent { get; }

	public JitHitArmedEventArgs(nuint moduleImageBase, System.Threading.Tasks.Task<AntiAntiDump.Handlers.WaitForJitHitResult?> waitTask, EventWaitHandle cancelEvent) {
		ModuleImageBase = moduleImageBase;
		WaitTask = waitTask;
		CancelEvent = cancelEvent;
	}
}

static class AADClientEnumerableExtensions {
	public static AADClient? FirstOrDefaultClientFor(this System.Collections.Generic.IEnumerable<AADClient> clients, AntiAntiDump.ModuleInfo moduleInfo) {
		foreach (var client in clients) {
			foreach (var module in client.EnumerateModules()) {
				if (module.DomainId == moduleInfo.DomainId && module.AssemblyName == moduleInfo.AssemblyName && module.Name == moduleInfo.Name)
					return client;
			}
		}
		return null;
	}
}
