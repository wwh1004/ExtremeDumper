namespace ExtremeDumper.Forms
{
    partial class JitMethodsForm
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lvwJitMethods = new System.Windows.Forms.ListView();
            this.chMethodName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chTypeName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chMethodToken = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chNativeAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chCompilationType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chJitted = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mnuJitMethodsContext = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuRefreshJitMethodList = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuArmHitTrigger = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuJitMethodsContext.SuspendLayout();
            this.SuspendLayout();
            //
            // lvwJitMethods
            //
            this.lvwJitMethods.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvwJitMethods.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chMethodName,
            this.chTypeName,
            this.chMethodToken,
            this.chNativeAddress,
            this.chCompilationType,
            this.chJitted});
            this.lvwJitMethods.ContextMenuStrip = this.mnuJitMethodsContext;
            this.lvwJitMethods.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvwJitMethods.FullRowSelect = true;
            this.lvwJitMethods.HideSelection = false;
            this.lvwJitMethods.Location = new System.Drawing.Point(0, 0);
            this.lvwJitMethods.Name = "lvwJitMethods";
            this.lvwJitMethods.Size = new System.Drawing.Size(933, 637);
            this.lvwJitMethods.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvwJitMethods.TabIndex = 0;
            this.lvwJitMethods.UseCompatibleStateImageBehavior = false;
            this.lvwJitMethods.View = System.Windows.Forms.View.Details;
            this.lvwJitMethods.Resize += new System.EventHandler(this.lvwJitMethods_Resize);
            //
            // chMethodName
            //
            this.chMethodName.Text = "Name";
            //
            // chTypeName
            //
            this.chTypeName.Text = "Type";
            //
            // chMethodToken
            //
            this.chMethodToken.Text = "Token";
            //
            // chNativeAddress
            //
            this.chNativeAddress.Text = "Native Address";
            //
            // chCompilationType
            //
            this.chCompilationType.Text = "Compilation Type";
            //
            // chJitted
            //
            this.chJitted.Text = "Jitted";
            //
            // mnuJitMethodsContext
            //
            this.mnuJitMethodsContext.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRefreshJitMethodList,
            this.mnuArmHitTrigger});
            this.mnuJitMethodsContext.Name = "mnuJitMethodsContext";
            this.mnuJitMethodsContext.Size = new System.Drawing.Size(121, 32);
            //
            // mnuRefreshJitMethodList
            //
            this.mnuRefreshJitMethodList.Name = "mnuRefreshJitMethodList";
            this.mnuRefreshJitMethodList.Size = new System.Drawing.Size(120, 22);
            this.mnuRefreshJitMethodList.Text = "Refresh";
            this.mnuRefreshJitMethodList.Click += new System.EventHandler(this.mnuRefreshJitMethodList_Click);
            //
            // mnuArmHitTrigger
            //
            this.mnuArmHitTrigger.Name = "mnuArmHitTrigger";
            this.mnuArmHitTrigger.Size = new System.Drawing.Size(120, 22);
            this.mnuArmHitTrigger.Text = "Dump When JIT-Compiled";
            this.mnuArmHitTrigger.Click += new System.EventHandler(this.mnuArmHitTrigger_Click);
            //
            // JitMethodsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 637);
            this.Controls.Add(this.lvwJitMethods);
            this.Font = new System.Drawing.Font("Microsoft YaHei", 9F);
            this.Icon = global::ExtremeDumper.Forms.Resources.Icon;
            this.Name = "JitMethodsForm";
            this.mnuJitMethodsContext.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lvwJitMethods;
        private System.Windows.Forms.ColumnHeader chMethodName;
        private System.Windows.Forms.ColumnHeader chTypeName;
        private System.Windows.Forms.ColumnHeader chMethodToken;
        private System.Windows.Forms.ColumnHeader chNativeAddress;
        private System.Windows.Forms.ColumnHeader chCompilationType;
        private System.Windows.Forms.ColumnHeader chJitted;
        private System.Windows.Forms.ContextMenuStrip mnuJitMethodsContext;
        private System.Windows.Forms.ToolStripMenuItem mnuRefreshJitMethodList;
        private System.Windows.Forms.ToolStripMenuItem mnuArmHitTrigger;
    }
}
