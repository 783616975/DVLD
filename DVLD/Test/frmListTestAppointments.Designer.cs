namespace DVLD.Test
{
    partial class frmListTestAppointments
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
            ctrlDrivingLicenseApplicationInfo1 = new DVLD.Applications.Local_Driver_Licenses.ctrlDrivingLicenseApplicationInf();
            panel1 = new Panel();
            pbTestTypeImage = new PictureBox();
            lblTitle = new Label();
            dgvLicenseTestAppointments = new DataGridView();
            cmsApplications = new ContextMenuStrip(components);
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            takeTestToolStripMenuItem = new ToolStripMenuItem();
            panel2 = new Panel();
            lblRecordsCount = new Label();
            label1 = new Label();
            btnClose = new Button();
            btnAddNewAppointment = new Button();
            Appointment = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLicenseTestAppointments).BeginInit();
            cmsApplications.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInfo1
            // 
            ctrlDrivingLicenseApplicationInfo1.BorderStyle = BorderStyle.Fixed3D;
            ctrlDrivingLicenseApplicationInfo1.Location = new Point(0, 106);
            ctrlDrivingLicenseApplicationInfo1.Name = "ctrlDrivingLicenseApplicationInfo1";
            ctrlDrivingLicenseApplicationInfo1.Size = new Size(1258, 433);
            ctrlDrivingLicenseApplicationInfo1.TabIndex = 0;
            ctrlDrivingLicenseApplicationInfo1.Load += ctrlDrivingLicenseApplicationInf1_Load;
            // 
            // panel1
            // 
            panel1.Controls.Add(pbTestTypeImage);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1044, 100);
            panel1.TabIndex = 1;
            // 
            // pbTestTypeImage
            // 
            pbTestTypeImage.Image = Properties.Resources.Vision_Test_321;
            pbTestTypeImage.Location = new Point(385, 20);
            pbTestTypeImage.Name = "pbTestTypeImage";
            pbTestTypeImage.Size = new Size(130, 77);
            pbTestTypeImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbTestTypeImage.TabIndex = 2;
            pbTestTypeImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(543, 44);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(52, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "label2";
            // 
            // dgvLicenseTestAppointments
            // 
            dgvLicenseTestAppointments.BackgroundColor = SystemColors.ControlLight;
            dgvLicenseTestAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLicenseTestAppointments.ContextMenuStrip = cmsApplications;
            dgvLicenseTestAppointments.Location = new Point(35, 581);
            dgvLicenseTestAppointments.Name = "dgvLicenseTestAppointments";
            dgvLicenseTestAppointments.RowHeadersWidth = 53;
            dgvLicenseTestAppointments.Size = new Size(870, 215);
            dgvLicenseTestAppointments.TabIndex = 2;
            dgvLicenseTestAppointments.CellContentClick += dgvLicenseTestAppointments_CellContentClick;
            // 
            // cmsApplications
            // 
            cmsApplications.ImageScalingSize = new Size(21, 21);
            cmsApplications.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, toolStripSeparator1, takeTestToolStripMenuItem });
            cmsApplications.Name = "cmsApplications";
            cmsApplications.Size = new Size(156, 86);
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.BackColor = SystemColors.ControlDarkDark;
            editToolStripMenuItem.Image = Properties.Resources.edit_322;
            editToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(155, 38);
            editToolStripMenuItem.Text = "Edit ";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(152, 6);
            // 
            // takeTestToolStripMenuItem
            // 
            takeTestToolStripMenuItem.Image = Properties.Resources.Test_32;
            takeTestToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            takeTestToolStripMenuItem.Size = new Size(155, 38);
            takeTestToolStripMenuItem.Text = "take Test";
            takeTestToolStripMenuItem.Click += takeTestToolStripMenuItem_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblRecordsCount);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnClose);
            panel2.Location = new Point(126, 802);
            panel2.Name = "panel2";
            panel2.Size = new Size(570, 57);
            panel2.TabIndex = 3;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Location = new Point(121, 19);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(19, 21);
            lblRecordsCount.TabIndex = 2;
            lblRecordsCount.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 16);
            label1.Name = "label1";
            label1.Size = new Size(59, 21);
            label1.TabIndex = 1;
            label1.Text = "Count :";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(365, 19);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(193, 30);
            btnClose.TabIndex = 0;
            btnClose.Text = "close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnAddNewAppointment
            // 
            btnAddNewAppointment.Location = new Point(472, 545);
            btnAddNewAppointment.Name = "btnAddNewAppointment";
            btnAddNewAppointment.Size = new Size(224, 30);
            btnAddNewAppointment.TabIndex = 4;
            btnAddNewAppointment.Text = "AddNewAppointment";
            btnAddNewAppointment.UseVisualStyleBackColor = true;
            btnAddNewAppointment.Click += btnAddNewAppointment_Click;
            // 
            // Appointment
            // 
            Appointment.AutoSize = true;
            Appointment.Location = new Point(89, 545);
            Appointment.Name = "Appointment";
            Appointment.Size = new Size(137, 21);
            Appointment.TabIndex = 5;
            Appointment.Text = "New Appointment";
            // 
            // frmListTestAppointments
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1044, 859);
            Controls.Add(Appointment);
            Controls.Add(btnAddNewAppointment);
            Controls.Add(panel2);
            Controls.Add(dgvLicenseTestAppointments);
            Controls.Add(panel1);
            Controls.Add(ctrlDrivingLicenseApplicationInfo1);
            Name = "frmListTestAppointments";
            Text = "frmListTestAppointments";
            Load += frmListTestAppointments_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLicenseTestAppointments).EndInit();
            cmsApplications.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Applications.Local_Driver_Licenses.ctrlDrivingLicenseApplicationInf ctrlDrivingLicenseApplicationInfo1;
        private Panel panel1;
        private DataGridView dgvLicenseTestAppointments;
        private Panel panel2;
        private Label lblTitle;
        private Label lblRecordsCount;
        private Label label1;
        private Button btnClose;
        private PictureBox pbTestTypeImage;
        private Button btnAddNewAppointment;
        private Label Appointment;
        private ContextMenuStrip cmsApplications;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem takeTestToolStripMenuItem;
    }
}