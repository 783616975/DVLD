namespace DVLD.linceses.controlles
{
    partial class ctrlDriverLicenses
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            tcDriverLicenses = new TabControl();
            tpLocalLicenses = new TabPage();
            dgvLocalLicensesHistory = new DataGridView();
            cmsLocalLicenseHistory = new ContextMenuStrip(components);
            showLicenseInfoToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            lblLocalLicensesRecords = new Label();
            tbInternationalLicenses = new TabPage();
            dgvInternationalLicensesHistory = new DataGridView();
            cmsInterenationalLicenseHistory = new ContextMenuStrip(components);
            InternationalLicenseHistorytoolStripMenuItem = new ToolStripMenuItem();
            label3 = new Label();
            lblInternationalLicensesRecords = new Label();
            groupBox1.SuspendLayout();
            tcDriverLicenses.SuspendLayout();
            tpLocalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalLicensesHistory).BeginInit();
            cmsLocalLicenseHistory.SuspendLayout();
            tbInternationalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicensesHistory).BeginInit();
            cmsInterenationalLicenseHistory.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tcDriverLicenses);
            groupBox1.Location = new Point(3, 19);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(952, 335);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Driver Lincese History ";
            // 
            // tcDriverLicenses
            // 
            tcDriverLicenses.Controls.Add(tpLocalLicenses);
            tcDriverLicenses.Controls.Add(tbInternationalLicenses);
            tcDriverLicenses.Location = new Point(6, 28);
            tcDriverLicenses.Name = "tcDriverLicenses";
            tcDriverLicenses.SelectedIndex = 0;
            tcDriverLicenses.Size = new Size(922, 378);
            tcDriverLicenses.TabIndex = 0;
            tcDriverLicenses.SelectedIndexChanged += tcDriverLicenses_SelectedIndexChanged;
            // 
            // tpLocalLicenses
            // 
            tpLocalLicenses.Controls.Add(dgvLocalLicensesHistory);
            tpLocalLicenses.Controls.Add(label1);
            tpLocalLicenses.Controls.Add(lblLocalLicensesRecords);
            tpLocalLicenses.Location = new Point(4, 30);
            tpLocalLicenses.Name = "tpLocalLicenses";
            tpLocalLicenses.Padding = new Padding(3);
            tpLocalLicenses.Size = new Size(914, 344);
            tpLocalLicenses.TabIndex = 0;
            tpLocalLicenses.Text = "Local Driver Linceses ";
            tpLocalLicenses.UseVisualStyleBackColor = true;
            tpLocalLicenses.Click += tabPage1_Click;
            // 
            // dgvLocalLicensesHistory
            // 
            dgvLocalLicensesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLocalLicensesHistory.ContextMenuStrip = cmsLocalLicenseHistory;
            dgvLocalLicensesHistory.Location = new Point(21, 81);
            dgvLocalLicensesHistory.Name = "dgvLocalLicensesHistory";
            dgvLocalLicensesHistory.RowHeadersWidth = 53;
            dgvLocalLicensesHistory.Size = new Size(867, 172);
            dgvLocalLicensesHistory.TabIndex = 2;
            // 
            // cmsLocalLicenseHistory
            // 
            cmsLocalLicenseHistory.ImageScalingSize = new Size(21, 21);
            cmsLocalLicenseHistory.Items.AddRange(new ToolStripItem[] { showLicenseInfoToolStripMenuItem });
            cmsLocalLicenseHistory.Name = "cmsLocalLicenseHistory";
            cmsLocalLicenseHistory.Size = new Size(220, 42);
            // 
            // showLicenseInfoToolStripMenuItem
            // 
            showLicenseInfoToolStripMenuItem.Image = Properties.Resources.PersonLicenseHistory_321;
            showLicenseInfoToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showLicenseInfoToolStripMenuItem.Name = "showLicenseInfoToolStripMenuItem";
            showLicenseInfoToolStripMenuItem.Size = new Size(219, 38);
            showLicenseInfoToolStripMenuItem.Text = "show LicenseI nfo";
            showLicenseInfoToolStripMenuItem.Click += showLicenseInfoToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 20);
            label1.Name = "label1";
            label1.Size = new Size(59, 21);
            label1.TabIndex = 1;
            label1.Text = "Count :";
            // 
            // lblLocalLicensesRecords
            // 
            lblLocalLicensesRecords.AutoSize = true;
            lblLocalLicensesRecords.Location = new Point(98, 20);
            lblLocalLicensesRecords.Name = "lblLocalLicensesRecords";
            lblLocalLicensesRecords.Size = new Size(19, 21);
            lblLocalLicensesRecords.TabIndex = 0;
            lblLocalLicensesRecords.Text = "0";
            // 
            // tbInternationalLicenses
            // 
            tbInternationalLicenses.Controls.Add(dgvInternationalLicensesHistory);
            tbInternationalLicenses.Controls.Add(label3);
            tbInternationalLicenses.Controls.Add(lblInternationalLicensesRecords);
            tbInternationalLicenses.Location = new Point(4, 30);
            tbInternationalLicenses.Name = "tbInternationalLicenses";
            tbInternationalLicenses.Padding = new Padding(3);
            tbInternationalLicenses.Size = new Size(914, 344);
            tbInternationalLicenses.TabIndex = 1;
            tbInternationalLicenses.Text = "International Licenses";
            tbInternationalLicenses.UseVisualStyleBackColor = true;
            // 
            // dgvInternationalLicensesHistory
            // 
            dgvInternationalLicensesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInternationalLicensesHistory.ContextMenuStrip = cmsInterenationalLicenseHistory;
            dgvInternationalLicensesHistory.Location = new Point(27, 94);
            dgvInternationalLicensesHistory.Name = "dgvInternationalLicensesHistory";
            dgvInternationalLicensesHistory.RowHeadersWidth = 53;
            dgvInternationalLicensesHistory.Size = new Size(852, 195);
            dgvInternationalLicensesHistory.TabIndex = 2;
            // 
            // cmsInterenationalLicenseHistory
            // 
            cmsInterenationalLicenseHistory.ImageScalingSize = new Size(21, 21);
            cmsInterenationalLicenseHistory.Items.AddRange(new ToolStripItem[] { InternationalLicenseHistorytoolStripMenuItem });
            cmsInterenationalLicenseHistory.Name = "cmsInterenationalLicenseHistory";
            cmsInterenationalLicenseHistory.Size = new Size(294, 42);
            // 
            // InternationalLicenseHistorytoolStripMenuItem
            // 
            InternationalLicenseHistorytoolStripMenuItem.Image = Properties.Resources.PersonLicenseHistory_322;
            InternationalLicenseHistorytoolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            InternationalLicenseHistorytoolStripMenuItem.Name = "InternationalLicenseHistorytoolStripMenuItem";
            InternationalLicenseHistorytoolStripMenuItem.Size = new Size(293, 38);
            InternationalLicenseHistorytoolStripMenuItem.Text = "International License History";
            InternationalLicenseHistorytoolStripMenuItem.Click += InternationalLicenseHistorytoolStripMenuItem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(97, 40);
            label3.Name = "label3";
            label3.Size = new Size(63, 21);
            label3.TabIndex = 1;
            label3.Text = "Count  :";
            // 
            // lblInternationalLicensesRecords
            // 
            lblInternationalLicensesRecords.AutoSize = true;
            lblInternationalLicensesRecords.Location = new Point(198, 40);
            lblInternationalLicensesRecords.Name = "lblInternationalLicensesRecords";
            lblInternationalLicensesRecords.Size = new Size(19, 21);
            lblInternationalLicensesRecords.TabIndex = 0;
            lblInternationalLicensesRecords.Text = "0";
            // 
            // ctrlDriverLicenses
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Name = "ctrlDriverLicenses";
            Size = new Size(934, 362);
            Load += ctrlDriverLicenses_Load;
            groupBox1.ResumeLayout(false);
            tcDriverLicenses.ResumeLayout(false);
            tpLocalLicenses.ResumeLayout(false);
            tpLocalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalLicensesHistory).EndInit();
            cmsLocalLicenseHistory.ResumeLayout(false);
            tbInternationalLicenses.ResumeLayout(false);
            tbInternationalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicensesHistory).EndInit();
            cmsInterenationalLicenseHistory.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TabControl tcDriverLicenses;
        private TabPage tpLocalLicenses;
        private TabPage tbInternationalLicenses;
        private Label lblLocalLicensesRecords;
        private DataGridView dgvLocalLicensesHistory;
        private Label label1;
        private DataGridView dgvInternationalLicensesHistory;
        private Label label3;
        private Label lblInternationalLicensesRecords;
        private ContextMenuStrip cmsLocalLicenseHistory;
        private ToolStripMenuItem showLicenseInfoToolStripMenuItem;
        private ContextMenuStrip cmsInterenationalLicenseHistory;
        private ToolStripMenuItem InternationalLicenseHistorytoolStripMenuItem;
    }
}
