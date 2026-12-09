namespace DVLD.Applications.Local_Driver_Licenses
{
    partial class frmListLocalDrivingLicesnseApplications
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
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            btnAddNewApplication = new Button();
            txtFilterValue = new TextBox();
            cbFilterBy = new ComboBox();
            lblTitle = new Label();
            label1 = new Label();
            lblRecordsCount = new Label();
            panel2 = new Panel();
            btnClose = new Button();
            dgvLocalDrivingLicenseApplications = new DataGridView();
            cmsApplications = new ContextMenuStrip(components);
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            ScheduleTestsMenue = new ToolStripMenuItem();
            scheduleVisionTestToolStripMenuItem = new ToolStripMenuItem();
            scheduleWrittenTestToolStripMenuItem = new ToolStripMenuItem();
            scheduleStreetTestToolStripMenuItem = new ToolStripMenuItem();
            issueDrivingLicenseFirstTimeToolStripMenuIte = new ToolStripMenuItem();
            DeleteApplicationToolStripMenuIte = new ToolStripMenuItem();
            CancelApplicaitonToolStripMenuItem = new ToolStripMenuItem();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            showLicenseToolStripMenuItem = new ToolStripMenuItem();
            errorProvider1 = new ErrorProvider(components);
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalDrivingLicenseApplications).BeginInit();
            cmsApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnAddNewApplication);
            panel1.Controls.Add(txtFilterValue);
            panel1.Controls.Add(cbFilterBy);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1098, 203);
            panel1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.List_32;
            pictureBox2.Location = new Point(391, 30);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(142, 93);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Local_323;
            pictureBox1.Location = new Point(528, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(67, 52);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 152);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 4;
            label2.Text = "Filter BY :";
            // 
            // btnAddNewApplication
            // 
            btnAddNewApplication.BackColor = SystemColors.Highlight;
            btnAddNewApplication.FlatStyle = FlatStyle.Popup;
            btnAddNewApplication.Location = new Point(873, 134);
            btnAddNewApplication.Name = "btnAddNewApplication";
            btnAddNewApplication.Size = new Size(222, 39);
            btnAddNewApplication.TabIndex = 3;
            btnAddNewApplication.Text = "Add new ";
            btnAddNewApplication.UseVisualStyleBackColor = false;
            btnAddNewApplication.Click += btnAddNewApplication_Click;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Enabled = false;
            txtFilterValue.Location = new Point(391, 149);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(231, 29);
            txtFilterValue.TabIndex = 2;
            txtFilterValue.TabStop = false;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "None", "L.D.L.AppID", " National No.", "Full Name", "Status" });
            cbFilterBy.Location = new Point(132, 149);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(253, 29);
            cbFilterBy.TabIndex = 1;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9.216F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(630, 61);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(177, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "List Local Application ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(73, 16);
            label1.Name = "label1";
            label1.Size = new Size(68, 25);
            label1.TabIndex = 1;
            label1.Text = "Count ";
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Location = new Point(188, 20);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(19, 21);
            lblRecordsCount.TabIndex = 2;
            lblRecordsCount.Text = "0";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnClose);
            panel2.Controls.Add(lblRecordsCount);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 523);
            panel2.Name = "panel2";
            panel2.Size = new Size(1098, 60);
            panel2.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.MenuHighlight;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Location = new Point(873, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(222, 35);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // dgvLocalDrivingLicenseApplications
            // 
            dgvLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLocalDrivingLicenseApplications.ContextMenuStrip = cmsApplications;
            dgvLocalDrivingLicenseApplications.Dock = DockStyle.Fill;
            dgvLocalDrivingLicenseApplications.Location = new Point(0, 0);
            dgvLocalDrivingLicenseApplications.Name = "dgvLocalDrivingLicenseApplications";
            dgvLocalDrivingLicenseApplications.RowHeadersWidth = 53;
            dgvLocalDrivingLicenseApplications.Size = new Size(1098, 320);
            dgvLocalDrivingLicenseApplications.TabIndex = 2;
            dgvLocalDrivingLicenseApplications.CellContentClick += dgvLocalDrivingLicenseApplications_CellContentClick;
            // 
            // cmsApplications
            // 
            cmsApplications.ImageScalingSize = new Size(21, 21);
            cmsApplications.Items.AddRange(new ToolStripItem[] { showDetailsToolStripMenuItem, toolStripSeparator1, editToolStripMenuItem, toolStripSeparator2, ScheduleTestsMenue, issueDrivingLicenseFirstTimeToolStripMenuIte, DeleteApplicationToolStripMenuIte, CancelApplicaitonToolStripMenuItem, showPersonLicenseHistoryToolStripMenuItem, showLicenseToolStripMenuItem });
            cmsApplications.Name = "cmsApplications";
            cmsApplications.Size = new Size(294, 320);
            cmsApplications.Opening += cmsApplications_Opening;
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Image = Properties.Resources.PersonDetails_321;
            showDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(293, 38);
            showDetailsToolStripMenuItem.Text = "Show Detailes ";
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(290, 6);
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Image = Properties.Resources.edit_323;
            editToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(293, 38);
            editToolStripMenuItem.Text = "Edite";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(290, 6);
            // 
            // ScheduleTestsMenue
            // 
            ScheduleTestsMenue.DropDownItems.AddRange(new ToolStripItem[] { scheduleVisionTestToolStripMenuItem, scheduleWrittenTestToolStripMenuItem, scheduleStreetTestToolStripMenuItem });
            ScheduleTestsMenue.Image = Properties.Resources.Schedule_Test_321;
            ScheduleTestsMenue.ImageScaling = ToolStripItemImageScaling.None;
            ScheduleTestsMenue.Name = "ScheduleTestsMenue";
            ScheduleTestsMenue.Size = new Size(293, 38);
            ScheduleTestsMenue.Text = "Schedule Tests Menue";
            // 
            // scheduleVisionTestToolStripMenuItem
            // 
            scheduleVisionTestToolStripMenuItem.Image = Properties.Resources.Vision_Test_Schdule;
            scheduleVisionTestToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            scheduleVisionTestToolStripMenuItem.Name = "scheduleVisionTestToolStripMenuItem";
            scheduleVisionTestToolStripMenuItem.Size = new Size(255, 40);
            scheduleVisionTestToolStripMenuItem.Text = "schedule Vision Test";
            scheduleVisionTestToolStripMenuItem.Click += scheduleVisionTestToolStripMenuItem_Click;
            // 
            // scheduleWrittenTestToolStripMenuItem
            // 
            scheduleWrittenTestToolStripMenuItem.Image = Properties.Resources.Written_Test_32_Sechdule1;
            scheduleWrittenTestToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            scheduleWrittenTestToolStripMenuItem.Name = "scheduleWrittenTestToolStripMenuItem";
            scheduleWrittenTestToolStripMenuItem.Size = new Size(255, 40);
            scheduleWrittenTestToolStripMenuItem.Text = "schedule Written Test";
            scheduleWrittenTestToolStripMenuItem.Click += scheduleWrittenTestToolStripMenuItem_Click;
            // 
            // scheduleStreetTestToolStripMenuItem
            // 
            scheduleStreetTestToolStripMenuItem.Image = Properties.Resources.Street_Test_32;
            scheduleStreetTestToolStripMenuItem.Name = "scheduleStreetTestToolStripMenuItem";
            scheduleStreetTestToolStripMenuItem.Size = new Size(255, 40);
            scheduleStreetTestToolStripMenuItem.Text = "schedule Street Test";
            scheduleStreetTestToolStripMenuItem.Click += scheduleStreetTestToolStripMenuItem_Click;
            // 
            // issueDrivingLicenseFirstTimeToolStripMenuIte
            // 
            issueDrivingLicenseFirstTimeToolStripMenuIte.Image = Properties.Resources.IssueDrivingLicense_324;
            issueDrivingLicenseFirstTimeToolStripMenuIte.ImageScaling = ToolStripItemImageScaling.None;
            issueDrivingLicenseFirstTimeToolStripMenuIte.Name = "issueDrivingLicenseFirstTimeToolStripMenuIte";
            issueDrivingLicenseFirstTimeToolStripMenuIte.Size = new Size(293, 38);
            issueDrivingLicenseFirstTimeToolStripMenuIte.Text = "issue Driving License";
            issueDrivingLicenseFirstTimeToolStripMenuIte.Click += issueDrivingLicenseFirstTimeToolStripMenuIte_Click;
            // 
            // DeleteApplicationToolStripMenuIte
            // 
            DeleteApplicationToolStripMenuIte.Image = Properties.Resources.Delete_32;
            DeleteApplicationToolStripMenuIte.ImageScaling = ToolStripItemImageScaling.None;
            DeleteApplicationToolStripMenuIte.Name = "DeleteApplicationToolStripMenuIte";
            DeleteApplicationToolStripMenuIte.Size = new Size(293, 38);
            DeleteApplicationToolStripMenuIte.Text = "Delete Application";
            DeleteApplicationToolStripMenuIte.Click += DeleteApplicationToolStripMenuIte_Click;
            // 
            // CancelApplicaitonToolStripMenuItem
            // 
            CancelApplicaitonToolStripMenuItem.Image = Properties.Resources.cross_32;
            CancelApplicaitonToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            CancelApplicaitonToolStripMenuItem.Name = "CancelApplicaitonToolStripMenuItem";
            CancelApplicaitonToolStripMenuItem.Size = new Size(293, 38);
            CancelApplicaitonToolStripMenuItem.Text = "Cancel Applicaiton";
            CancelApplicaitonToolStripMenuItem.Click += CancelApplicaitonToolStripMenuItem_Click;
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Image = Properties.Resources.PersonLicenseHistory_325;
            showPersonLicenseHistoryToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(293, 38);
            showPersonLicenseHistoryToolStripMenuItem.Text = "show Person License History";
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
            // 
            // showLicenseToolStripMenuItem
            // 
            showLicenseToolStripMenuItem.Image = Properties.Resources.License_View_32;
            showLicenseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
            showLicenseToolStripMenuItem.Size = new Size(293, 38);
            showLicenseToolStripMenuItem.Text = "show License";
            showLicenseToolStripMenuItem.Click += showLicenseToolStripMenuItem_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvLocalDrivingLicenseApplications);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 203);
            panel3.Name = "panel3";
            panel3.Size = new Size(1098, 320);
            panel3.TabIndex = 3;
            // 
            // frmListLocalDrivingLicesnseApplications
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 583);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmListLocalDrivingLicesnseApplications";
            Text = "frmListLocalDrivingLicesnseApplications";
            Load += frmListLocalDrivingLicesnseApplications_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalDrivingLicenseApplications).EndInit();
            cmsApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private Label label1;
        private Label lblRecordsCount;
        private Panel panel2;
        private DataGridView dgvLocalDrivingLicenseApplications;
        private ContextMenuStrip cmsApplications;
        private Button btnAddNewApplication;
        private TextBox txtFilterValue;
        private ComboBox cbFilterBy;
        private Button btnClose;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem ScheduleTestsMenue;
        private ToolStripMenuItem scheduleVisionTestToolStripMenuItem;
        private ToolStripMenuItem scheduleWrittenTestToolStripMenuItem;
        private ToolStripMenuItem scheduleStreetTestToolStripMenuItem;
        private PictureBox pictureBox1;
        private Label label2;
        private ErrorProvider errorProvider1;
        private ToolStripMenuItem issueDrivingLicenseFirstTimeToolStripMenuIte;
        private ToolStripMenuItem DeleteApplicationToolStripMenuIte;
        private ToolStripMenuItem CancelApplicaitonToolStripMenuItem;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private ToolStripMenuItem showLicenseToolStripMenuItem;
        private PictureBox pictureBox2;
        private Panel panel3;
    }
}