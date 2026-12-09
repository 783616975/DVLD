namespace DVLD.Applications.International_Licesnse_Applications
{
    partial class frmNewInternationalLicenseApplication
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            pbPersonImage = new PictureBox();
            lblTitle = new Label();
            panel2 = new Panel();
            btnClose = new Button();
            lblInternationalLicensesRecords = new Label();
            label2 = new Label();
            btnNewApplication = new Button();
            txtFilterValue = new TextBox();
            cmsApplications = new ContextMenuStrip(components);
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            PesonDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            cbFilterBy = new ComboBox();
            dgvInternationalLicenses = new DataGridView();
            label1 = new Label();
            cbIsReleased = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            panel2.SuspendLayout();
            cmsApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicenses).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pbPersonImage);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(177, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(775, 162);
            panel1.TabIndex = 0;
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = Properties.Resources.International_321;
            pbPersonImage.Location = new Point(344, 35);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(219, 65);
            pbPersonImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPersonImage.TabIndex = 1;
            pbPersonImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Popup;
            lblTitle.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(301, 119);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(358, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "International Linceses Application ";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnClose);
            panel2.Controls.Add(lblInternationalLicensesRecords);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 619);
            panel2.Name = "panel2";
            panel2.Size = new Size(1086, 66);
            panel2.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(918, 15);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(98, 30);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblInternationalLicensesRecords
            // 
            lblInternationalLicensesRecords.AutoSize = true;
            lblInternationalLicensesRecords.Font = new Font("Segoe UI Semibold", 12.096F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInternationalLicensesRecords.ForeColor = Color.Red;
            lblInternationalLicensesRecords.Location = new Point(217, 19);
            lblInternationalLicensesRecords.Name = "lblInternationalLicensesRecords";
            lblInternationalLicensesRecords.Size = new Size(25, 30);
            lblInternationalLicensesRecords.TabIndex = 7;
            lblInternationalLicensesRecords.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(133, 24);
            label2.Name = "label2";
            label2.Size = new Size(63, 21);
            label2.TabIndex = 6;
            label2.Text = "Count  :";
            // 
            // btnNewApplication
            // 
            btnNewApplication.BackColor = SystemColors.MenuHighlight;
            btnNewApplication.FlatStyle = FlatStyle.Flat;
            btnNewApplication.Location = new Point(935, 223);
            btnNewApplication.Name = "btnNewApplication";
            btnNewApplication.Size = new Size(129, 41);
            btnNewApplication.TabIndex = 3;
            btnNewApplication.Text = "Add New ";
            btnNewApplication.UseVisualStyleBackColor = false;
            btnNewApplication.Click += btnNewApplication_Click;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Enabled = false;
            txtFilterValue.Location = new Point(391, 223);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(198, 29);
            txtFilterValue.TabIndex = 4;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // cmsApplications
            // 
            cmsApplications.ImageScalingSize = new Size(21, 21);
            cmsApplications.Items.AddRange(new ToolStripItem[] { showPersonLicenseHistoryToolStripMenuItem, toolStripSeparator1, PesonDetailsToolStripMenuItem, toolStripSeparator2, showDetailsToolStripMenuItem });
            cmsApplications.Name = "cmsApplications";
            cmsApplications.Size = new Size(294, 130);
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Image = Properties.Resources.PersonLicenseHistory_32;
            showPersonLicenseHistoryToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(293, 38);
            showPersonLicenseHistoryToolStripMenuItem.Text = "show Person License History";
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(290, 6);
            // 
            // PesonDetailsToolStripMenuItem
            // 
            PesonDetailsToolStripMenuItem.Image = Properties.Resources.PersonDetails_322;
            PesonDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            PesonDetailsToolStripMenuItem.Name = "PesonDetailsToolStripMenuItem";
            PesonDetailsToolStripMenuItem.Size = new Size(293, 38);
            PesonDetailsToolStripMenuItem.Text = "Peson Detailes ";
            PesonDetailsToolStripMenuItem.Click += PesonDetailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(290, 6);
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Image = Properties.Resources.Add_Person_721;
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(293, 38);
            showDetailsToolStripMenuItem.Text = "show Details";
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "None", "International License ID", "Application ID", "Driver ID", "Local License ID", " Is Active", "", "                    " });
            cbFilterBy.Location = new Point(217, 223);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(158, 29);
            cbFilterBy.TabIndex = 3;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // dgvInternationalLicenses
            // 
            dgvInternationalLicenses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInternationalLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInternationalLicenses.BackgroundColor = SystemColors.ButtonHighlight;
            dgvInternationalLicenses.BorderStyle = BorderStyle.Fixed3D;
            dgvInternationalLicenses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInternationalLicenses.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 0, 192);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.216F);
            dataGridViewCellStyle1.ForeColor = SystemColors.InactiveBorder;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInternationalLicenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInternationalLicenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInternationalLicenses.ContextMenuStrip = cmsApplications;
            dgvInternationalLicenses.Location = new Point(133, 285);
            dgvInternationalLicenses.Name = "dgvInternationalLicenses";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Blue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.216F);
            dataGridViewCellStyle2.ForeColor = SystemColors.InactiveBorder;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInternationalLicenses.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInternationalLicenses.RowHeadersWidth = 53;
            dgvInternationalLicenses.Size = new Size(914, 147);
            dgvInternationalLicenses.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(138, 223);
            label1.Name = "label1";
            label1.Size = new Size(73, 21);
            label1.TabIndex = 5;
            label1.Text = "Filter By :";
            // 
            // cbIsReleased
            // 
            cbIsReleased.Enabled = false;
            cbIsReleased.FormattingEnabled = true;
            cbIsReleased.Items.AddRange(new object[] { "AlI", "yes", "No" });
            cbIsReleased.Location = new Point(217, 188);
            cbIsReleased.Name = "cbIsReleased";
            cbIsReleased.Size = new Size(158, 29);
            cbIsReleased.TabIndex = 6;
            cbIsReleased.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // frmNewInternationalLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 685);
            Controls.Add(cbIsReleased);
            Controls.Add(label1);
            Controls.Add(btnNewApplication);
            Controls.Add(txtFilterValue);
            Controls.Add(dgvInternationalLicenses);
            Controls.Add(cbFilterBy);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmNewInternationalLicenseApplication";
            Text = "frmNewInternationalLicenseApplication";
            Load += frmNewInternationalLicenseApplication_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            cmsApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pbPersonImage;
        private Label lblTitle;
        private Panel panel2;
        private Button btnNewApplication;
        private TextBox txtFilterValue;
        private ContextMenuStrip cmsApplications;
        private ComboBox cbFilterBy;
        private DataGridView dgvInternationalLicenses;
        private Button btnClose;
        private Label lblInternationalLicensesRecords;
        private Label label2;
        private Label label1;
        private ComboBox cbIsReleased;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem PesonDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
    }
}