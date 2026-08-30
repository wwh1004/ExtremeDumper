using System;
using System.Windows.Forms;
using ExtremeDumper.Diagnostics;

namespace ExtremeDumper.Forms;

partial class JitMethodsForm : Form {
	readonly uint processId;
	readonly nuint moduleImageBase;

	public JitMethodsForm(uint processId, nuint moduleImageBase) {
		InitializeComponent();
		Utils.ScaleByDpi(this);
		this.processId = processId;
		this.moduleImageBase = moduleImageBase;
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
	}

	protected override void Dispose(bool disposing) {
		if (disposing) {
			components?.Dispose();
		}
		base.Dispose(disposing);
	}
}
