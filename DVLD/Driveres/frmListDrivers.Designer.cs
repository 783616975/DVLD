namespace DVLD.Driveres
{
    partial class frmListDrivers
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
            panel1 = new Panel();
            dgvDrivers = new DataGridView();
            cmsDrivers = new ContextMenuStrip(components);
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            issueInternationalLicenseToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            button2 = new Button();
            button1 = new Button();
            label3 = new Label();
            lblRecordsCount = new Label();
            label1 = new Label();
            txtFilterValue = new TextBox();
            cbFilterBy = new ComboBox();
            pbDriverImage = new PictureBox();
            lblTitle = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).BeginInit();
            cmsDrivers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbDriverImage).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvDrivers);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(lblRecordsCount);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtFilterValue);
            panel1.Controls.Add(cbFilterBy);
            panel1.Controls.Add(pbDriverImage);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(22, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(993, 627);
            panel1.TabIndex = 0;
            // 
            // dgvDrivers
            // 
            dgvDrivers.BackgroundColor = SystemColors.ButtonFace;
            dgvDrivers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDrivers.ContextMenuStrip = cmsDrivers;
            dgvDrivers.Location = new Point(28, 294);
            dgvDrivers.Name = "dgvDrivers";
            dgvDrivers.RowHeadersWidth = 53;
            dgvDrivers.Size = new Size(952, 272);
            dgvDrivers.TabIndex = 9;
            // 
            // cmsDrivers
            // 
            cmsDrivers.ImageScalingSize = new Size(21, 21);
            cmsDrivers.Items.AddRange(new ToolStripItem[] { showDetailsToolStripMenuItem, toolStripSeparator1, issueInternationalLicenseToolStripMenuItem, toolStripSeparator2, showPersonLicenseHistoryToolStripMenuItem, toolStripSeparator3 });
            cmsDrivers.Name = "cmsDrivers";
            cmsDrivers.Size = new Size(294, 136);
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Image = Properties.Resources.PersonDetails_323;
            showDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(293, 38);
            showDetailsToolStripMenuItem.Text = "show Details";
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(290, 6);
            // 
            // issueInternationalLicenseToolStripMenuItem
            // 
            issueInternationalLicenseToolStripMenuItem.Image = Properties.Resources.IssueDrivingLicense_323;
            issueInternationalLicenseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            issueInternationalLicenseToolStripMenuItem.Name = "issueInternationalLicenseToolStripMenuItem";
            issueInternationalLicenseToolStripMenuItem.Size = new Size(293, 38);
            issueInternationalLicenseToolStripMenuItem.Text = "issue International License";
            issueInternationalLicenseToolStripMenuItem.Click += issueInternationalLicenseToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.BackColor = SystemColors.ActiveCaptionText;
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(290, 6);
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Image = Properties.Resources.PersonLicenseHistory_323;
            showPersonLicenseHistoryToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(293, 38);
            showPersonLicenseHistoryToolStripMenuItem.Text = "show Person License History";
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(290, 6);
            // 
            // button2
            // 
            button2.Location = new Point(734, 585);
            button2.Name = "button2";
            button2.Size = new Size(163, 28);
            button2.TabIndex = 8;
            button2.Text = "Close ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(817, 240);
            button1.Name = "button1";
            button1.Size = new Size(163, 28);
            button1.TabIndex = 7;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(82, 592);
            label3.Name = "label3";
            label3.Size = new Size(63, 21);
            label3.TabIndex = 6;
            label3.Text = "Count  :";
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Location = new Point(151, 592);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(19, 21);
            lblRecordsCount.TabIndex = 5;
            lblRecordsCount.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(117, 247);
            label1.Name = "label1";
            label1.Size = new Size(73, 21);
            label1.TabIndex = 4;
            label1.Text = "Filter By :";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Enabled = false;
            txtFilterValue.Location = new Point(499, 240);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(251, 29);
            txtFilterValue.TabIndex = 3;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // cbFilterBy
            // 
            cbFilterBy.BackColor = SystemColors.Info;
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "None", "Driver ID", "Person ID", "National No.", "Full Name" });
            cbFilterBy.Location = new Point(223, 240);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(235, 29);
            cbFilterBy.TabIndex = 2;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // pbDriverImage
            // 
            pbDriverImage.Image = Properties.Resources.Drivers_642;
            pbDriverImage.Location = new Point(341, 11);
            pbDriverImage.Name = "pbDriverImage";
            pbDriverImage.Size = new Size(314, 128);
            pbDriverImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbDriverImage.TabIndex = 1;
            pbDriverImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(445, 142);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(4);
            lblTitle.Size = new Size(128, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Driveres List ";
            // 
            // frmListDrivers
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1048, 681);
            Controls.Add(panel1);
            Name = "frmListDrivers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmListDrivers";
            Load += frmListDrivers_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).EndInit();
            cmsDrivers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbDriverImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pbDriverImage;
        private Label lblTitle;
        private DataGridView dgvDrivers;
        private Button button2;
        private Button button1;
        private Label label3;
        private Label lblRecordsCount;
        private Label label1;
        private TextBox txtFilterValue;
        private ComboBox cbFilterBy;
        private ContextMenuStrip cmsDrivers;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem issueInternationalLicenseToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
    }
}