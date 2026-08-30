namespace ExtremeDumper.Forms
{
    partial class ModulesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lvwModules = new System.Windows.Forms.ListView();
            this.chModuleName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chDomainName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chCLRVersion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chModuleHandle = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chModuleSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chModulePath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mnuModulesContext = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDumpModule = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefreshModuleList = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewFunctions = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuViewJitMethods = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuOnlyDotNetModule = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuGotoLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuEnableAntiAntiDump = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarmupBeforeDump = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarmupDelay0 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarmupDelay250 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarmupDelay500 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarmupDelay1000 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarmupDelay2000 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCancelHitTrigger = new System.Windows.Forms.ToolStripMenuItem();
            this.sfdlgDumped = new System.Windows.Forms.SaveFileDialog();
            this.mnuModulesContext.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvwModules
            // 
            this.lvwModules.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvwModules.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chModuleName,
            this.chDomainName,
            this.chCLRVersion,
            this.chModuleHandle,
            this.chModuleSize,
            this.chModulePath});
            this.lvwModules.ContextMenuStrip = this.mnuModulesContext;
            this.lvwModules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwModules.FullRowSelect = true;
            this.lvwModules.HideSelection = false;
            this.lvwModules.Location = new System.Drawing.Point(0, 0);
            this.lvwModules.Name = "lvwModules";
            this.lvwModules.Size = new System.Drawing.Size(933, 637);
            this.lvwModules.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvwModules.TabIndex = 0;
            this.lvwModules.UseCompatibleStateImageBehavior = false;
            this.lvwModules.View = System.Windows.Forms.View.Details;
            this.lvwModules.Resize += new System.EventHandler(this.lvwModules_Resize);
            // 
            // chModuleName
            // 
            this.chModuleName.Text = "Name";
            // 
            // chDomainName
            // 
            this.chDomainName.Text = "Domain Name";
            // 
            // chCLRVersion
            // 
            this.chCLRVersion.Text = "CLR Version";
            // 
            // chModuleHandle
            // 
            this.chModuleHandle.Text = "Address";
            // 
            // chModuleSize
            // 
            this.chModuleSize.Text = "Size";
            // 
            // chModulePath
            // 
            this.chModulePath.Text = "Path";
            // 
            // mnuModulesContext
            // 
            this.mnuModulesContext.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDumpModule,
            this.mnuRefreshModuleList,
            this.mnuViewFunctions,
            this.mnuViewJitMethods,
            this.toolStripSeparator1,
            this.mnuOnlyDotNetModule,
            this.toolStripSeparator2,
            this.mnuGotoLocation,
            this.toolStripSeparator3,
            this.mnuEnableAntiAntiDump,
            this.mnuWarmupBeforeDump,
            this.mnuCancelHitTrigger});
            this.mnuModulesContext.Name = "mnuModulesContext";
            this.mnuModulesContext.Size = new System.Drawing.Size(214, 176);
            // 
            // mnuDumpModule
            // 
            this.mnuDumpModule.Name = "mnuDumpModule";
            this.mnuDumpModule.Size = new System.Drawing.Size(213, 22);
            this.mnuDumpModule.Text = "Dump Selected Module";
            this.mnuDumpModule.Click += new System.EventHandler(this.mnuDumpModule_Click);
            // 
            // mnuRefreshModuleList
            // 
            this.mnuRefreshModuleList.Name = "mnuRefreshModuleList";
            this.mnuRefreshModuleList.Size = new System.Drawing.Size(213, 22);
            this.mnuRefreshModuleList.Text = "Refresh";
            this.mnuRefreshModuleList.Click += new System.EventHandler(this.mnuRefreshModuleList_Click);
            // 
            // mnuViewFunctions
            //
            this.mnuViewFunctions.Name = "mnuViewFunctions";
            this.mnuViewFunctions.Size = new System.Drawing.Size(213, 22);
            this.mnuViewFunctions.Text = "View Export Functions";
            this.mnuViewFunctions.Click += new System.EventHandler(this.mnuViewFunctions_Click);
            //
            // mnuViewJitMethods
            //
            this.mnuViewJitMethods.Name = "mnuViewJitMethods";
            this.mnuViewJitMethods.Size = new System.Drawing.Size(213, 22);
            this.mnuViewJitMethods.Text = "View JIT Methods";
            this.mnuViewJitMethods.Click += new System.EventHandler(this.mnuViewJitMethods_Click);
            //
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(210, 6);
            // 
            // mnuOnlyDotNetModule
            // 
            this.mnuOnlyDotNetModule.CheckOnClick = true;
            this.mnuOnlyDotNetModule.Name = "mnuOnlyDotNetModule";
            this.mnuOnlyDotNetModule.Size = new System.Drawing.Size(213, 22);
            this.mnuOnlyDotNetModule.Text = "Only .NET Modules";
            this.mnuOnlyDotNetModule.Click += new System.EventHandler(this.mnuOnlyDotNetModule_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(210, 6);
            // 
            // mnuGotoLocation
            // 
            this.mnuGotoLocation.Name = "mnuGotoLocation";
            this.mnuGotoLocation.Size = new System.Drawing.Size(213, 22);
            this.mnuGotoLocation.Text = "Goto Location";
            this.mnuGotoLocation.Click += new System.EventHandler(this.mnuGotoLocation_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(210, 6);
            // 
            // mnuEnableAntiAntiDump
            // 
            this.mnuEnableAntiAntiDump.Name = "mnuEnableAntiAntiDump";
            this.mnuEnableAntiAntiDump.Size = new System.Drawing.Size(213, 22);
            this.mnuEnableAntiAntiDump.Text = "Enable AntiAntiDump";
            this.mnuEnableAntiAntiDump.Click += new System.EventHandler(this.mnuEnableAntiAntiDump_Click);
            //
            // mnuWarmupBeforeDump
            //
            this.mnuWarmupBeforeDump.CheckOnClick = true;
            this.mnuWarmupBeforeDump.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuWarmupDelay0,
            this.mnuWarmupDelay250,
            this.mnuWarmupDelay500,
            this.mnuWarmupDelay1000,
            this.mnuWarmupDelay2000});
            this.mnuWarmupBeforeDump.Name = "mnuWarmupBeforeDump";
            this.mnuWarmupBeforeDump.Size = new System.Drawing.Size(213, 22);
            this.mnuWarmupBeforeDump.Text = "Warmup Before Dump";
            //
            // mnuWarmupDelay0
            //
            this.mnuWarmupDelay0.Name = "mnuWarmupDelay0";
            this.mnuWarmupDelay0.Size = new System.Drawing.Size(180, 22);
            this.mnuWarmupDelay0.Text = "0 ms";
            this.mnuWarmupDelay0.Click += new System.EventHandler(this.mnuWarmupDelay_Click);
            //
            // mnuWarmupDelay250
            //
            this.mnuWarmupDelay250.Name = "mnuWarmupDelay250";
            this.mnuWarmupDelay250.Size = new System.Drawing.Size(180, 22);
            this.mnuWarmupDelay250.Text = "250 ms";
            this.mnuWarmupDelay250.Click += new System.EventHandler(this.mnuWarmupDelay_Click);
            //
            // mnuWarmupDelay500
            //
            this.mnuWarmupDelay500.Checked = true;
            this.mnuWarmupDelay500.Name = "mnuWarmupDelay500";
            this.mnuWarmupDelay500.Size = new System.Drawing.Size(180, 22);
            this.mnuWarmupDelay500.Text = "500 ms";
            this.mnuWarmupDelay500.Click += new System.EventHandler(this.mnuWarmupDelay_Click);
            //
            // mnuWarmupDelay1000
            //
            this.mnuWarmupDelay1000.Name = "mnuWarmupDelay1000";
            this.mnuWarmupDelay1000.Size = new System.Drawing.Size(180, 22);
            this.mnuWarmupDelay1000.Text = "1000 ms";
            this.mnuWarmupDelay1000.Click += new System.EventHandler(this.mnuWarmupDelay_Click);
            //
            // mnuWarmupDelay2000
            //
            this.mnuWarmupDelay2000.Name = "mnuWarmupDelay2000";
            this.mnuWarmupDelay2000.Size = new System.Drawing.Size(180, 22);
            this.mnuWarmupDelay2000.Text = "2000 ms";
            this.mnuWarmupDelay2000.Click += new System.EventHandler(this.mnuWarmupDelay_Click);
            //
            // mnuCancelHitTrigger
            //
            this.mnuCancelHitTrigger.Enabled = false;
            this.mnuCancelHitTrigger.Name = "mnuCancelHitTrigger";
            this.mnuCancelHitTrigger.Size = new System.Drawing.Size(213, 22);
            this.mnuCancelHitTrigger.Text = "Cancel Hit Wait";
            this.mnuCancelHitTrigger.Click += new System.EventHandler(this.mnuCancelHitTrigger_Click);
            //
            // ModulesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 637);
            this.Controls.Add(this.lvwModules);
            this.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.Icon = global::ExtremeDumper.Forms.Resources.Icon;
            this.Name = "ModulesForm";
            this.mnuModulesContext.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lvwModules;
        private System.Windows.Forms.ColumnHeader chModuleName;
        private System.Windows.Forms.ColumnHeader chDomainName;
        private System.Windows.Forms.ColumnHeader chCLRVersion;
        private System.Windows.Forms.ColumnHeader chModuleHandle;
        private System.Windows.Forms.ColumnHeader chModuleSize;
        private System.Windows.Forms.ColumnHeader chModulePath;
        private System.Windows.Forms.SaveFileDialog sfdlgDumped;
        private System.Windows.Forms.ContextMenuStrip mnuModulesContext;
        private System.Windows.Forms.ToolStripMenuItem mnuDumpModule;
        private System.Windows.Forms.ToolStripMenuItem mnuRefreshModuleList;
        private System.Windows.Forms.ToolStripMenuItem mnuViewFunctions;
        private System.Windows.Forms.ToolStripMenuItem mnuViewJitMethods;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuOnlyDotNetModule;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mnuGotoLocation;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuEnableAntiAntiDump;
        private System.Windows.Forms.ToolStripMenuItem mnuWarmupBeforeDump;
        private System.Windows.Forms.ToolStripMenuItem mnuWarmupDelay0;
        private System.Windows.Forms.ToolStripMenuItem mnuWarmupDelay250;
        private System.Windows.Forms.ToolStripMenuItem mnuWarmupDelay500;
        private System.Windows.Forms.ToolStripMenuItem mnuWarmupDelay1000;
        private System.Windows.Forms.ToolStripMenuItem mnuWarmupDelay2000;
        private System.Windows.Forms.ToolStripMenuItem mnuCancelHitTrigger;
    }
}
