namespace DVLD.Applications.Releases_DetainedL_icenses
{
    partial class frmListDetainedLicenses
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
            pbPersonImage = new PictureBox();
            label1 = new Label();
            lblTotalRecords = new Label();
            lblTitl = new Label();
            cbFilterBy = new ComboBox();
            label4 = new Label();
            btnDetainLicense = new Button();
            btnClose = new Button();
            txtFilterValue = new TextBox();
            dgvDetainedLicenses = new DataGridView();
            cmsApplications = new ContextMenuStrip(components);
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            PesonDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            releaseDetainedLicenseToolStripMenuItem = new ToolStripMenuItem();
            cbIsReleased = new ComboBox();
            btnReleaseDetainedLicense = new Button();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetainedLicenses).BeginInit();
            cmsApplications.SuspendLayout();
            SuspendLayout();
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = Properties.Resources.Detain_5122;
            pbPersonImage.Location = new Point(377, -3);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(186, 127);
            pbPersonImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPersonImage.TabIndex = 0;
            pbPersonImage.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 497);
            label1.Name = "label1";
            label1.Size = new Size(63, 21);
            label1.TabIndex = 1;
            label1.Text = "Count  :";
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Location = new Point(195, 497);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(19, 21);
            lblTotalRecords.TabIndex = 2;
            lblTotalRecords.Text = "0";
            // 
            // lblTitl
            // 
            lblTitl.AutoSize = true;
            lblTitl.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitl.ForeColor = Color.Red;
            lblTitl.Location = new Point(377, 99);
            lblTitl.Name = "lblTitl";
            lblTitl.Size = new Size(212, 25);
            lblTitl.TabIndex = 3;
            lblTitl.Text = "List Detained Linsense ";
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(181, 175);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(158, 29);
            cbFilterBy.TabIndex = 4;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(111, 178);
            label4.Name = "label4";
            label4.Size = new Size(69, 21);
            label4.TabIndex = 5;
            label4.Text = "FilterBy :";
            // 
            // btnDetainLicense
            // 
            btnDetainLicense.Location = new Point(686, 184);
            btnDetainLicense.Name = "btnDetainLicense";
            btnDetainLicense.Size = new Size(223, 42);
            btnDetainLicense.TabIndex = 6;
            btnDetainLicense.Text = "DetainLicense";
            btnDetainLicense.UseVisualStyleBackColor = true;
            btnDetainLicense.Click += btnDetainLicense_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(738, 486);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(159, 42);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close ";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Enabled = false;
            txtFilterValue.Location = new Point(345, 178);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(185, 29);
            txtFilterValue.TabIndex = 8;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // dgvDetainedLicenses
            // 
            dgvDetainedLicenses.BackgroundColor = SystemColors.ButtonFace;
            dgvDetainedLicenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetainedLicenses.ContextMenuStrip = cmsApplications;
            dgvDetainedLicenses.Location = new Point(83, 232);
            dgvDetainedLicenses.Name = "dgvDetainedLicenses";
            dgvDetainedLicenses.RowHeadersWidth = 53;
            dgvDetainedLicenses.Size = new Size(826, 248);
            dgvDetainedLicenses.TabIndex = 9;
            // 
            // cmsApplications
            // 
            cmsApplications.ImageScalingSize = new Size(21, 21);
            cmsApplications.Items.AddRange(new ToolStripItem[] { showPersonLicenseHistoryToolStripMenuItem, toolStripSeparator1, PesonDetailsToolStripMenuItem, toolStripSeparator2, showDetailsToolStripMenuItem, toolStripSeparator3, releaseDetainedLicenseToolStripMenuItem });
            cmsApplications.Name = "cmsApplications";
            cmsApplications.Size = new Size(334, 334);
            cmsApplications.Opening += cmsApplications_Opening_1;
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Image = Properties.Resources.PersonLicenseHistory_324;
            showPersonLicenseHistoryToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(333, 78);
            showPersonLicenseHistoryToolStripMenuItem.Text = "show Person License History";
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(330, 6);
            // 
            // PesonDetailsToolStripMenuItem
            // 
            PesonDetailsToolStripMenuItem.Image = Properties.Resources.Add_Person_722;
            PesonDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            PesonDetailsToolStripMenuItem.Name = "PesonDetailsToolStripMenuItem";
            PesonDetailsToolStripMenuItem.Size = new Size(333, 78);
            PesonDetailsToolStripMenuItem.Text = "Peson Details";
            PesonDetailsToolStripMenuItem.Click += PesonDetailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(330, 6);
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Image = Properties.Resources.PersonDetails_324;
            showDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(333, 78);
            showDetailsToolStripMenuItem.Text = "show Details";
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(330, 6);
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            releaseDetainedLicenseToolStripMenuItem.Image = Properties.Resources.Release_Detained_License_321;
            releaseDetainedLicenseToolStripMenuItem.ImageAlign = ContentAlignment.MiddleRight;
            releaseDetainedLicenseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            releaseDetainedLicenseToolStripMenuItem.Size = new Size(333, 78);
            releaseDetainedLicenseToolStripMenuItem.Text = "release Detaine";
            releaseDetainedLicenseToolStripMenuItem.Click += releaseDetainedLicenseToolStripMenuItem_Click;
            // 
            // cbIsReleased
            // 
            cbIsReleased.Enabled = false;
            cbIsReleased.FormattingEnabled = true;
            cbIsReleased.Location = new Point(181, 128);
            cbIsReleased.Name = "cbIsReleased";
            cbIsReleased.Size = new Size(158, 29);
            cbIsReleased.TabIndex = 10;
            cbIsReleased.SelectedIndexChanged += cbIsReleased_SelectedIndexChanged;
            // 
            // btnReleaseDetainedLicense
            // 
            btnReleaseDetainedLicense.Location = new Point(718, 126);
            btnReleaseDetainedLicense.Name = "btnReleaseDetainedLicense";
            btnReleaseDetainedLicense.Size = new Size(191, 30);
            btnReleaseDetainedLicense.TabIndex = 11;
            btnReleaseDetainedLicense.Text = "ReleaseDetainedLicense";
            btnReleaseDetainedLicense.UseVisualStyleBackColor = true;
            btnReleaseDetainedLicense.Click += btnReleaseDetainedLicense_Click;
            // 
            // frmListDetainedLicenses
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(985, 530);
            Controls.Add(btnReleaseDetainedLicense);
            Controls.Add(cbIsReleased);
            Controls.Add(dgvDetainedLicenses);
            Controls.Add(txtFilterValue);
            Controls.Add(btnClose);
            Controls.Add(btnDetainLicense);
            Controls.Add(label4);
            Controls.Add(cbFilterBy);
            Controls.Add(lblTitl);
            Controls.Add(lblTotalRecords);
            Controls.Add(label1);
            Controls.Add(pbPersonImage);
            Name = "frmListDetainedLicenses";
            Text = "frmListDetainedLicenses";
            Load += frmListDetainedLicenses_Load;
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetainedLicenses).EndInit();
            cmsApplications.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbPersonImage;
        private Label label1;
        private Label lblTotalRecords;
        private Label lblTitl;
        private ComboBox cbFilterBy;
        private Label label4;
        private Button btnDetainLicense;
        private Button btnClose;
        private TextBox txtFilterValue;
        private DataGridView dgvDetainedLicenses;
        private ComboBox cbIsReleased;
        private ContextMenuStrip cmsApplications;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem PesonDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
        private Button btnReleaseDetainedLicense;
    }
}