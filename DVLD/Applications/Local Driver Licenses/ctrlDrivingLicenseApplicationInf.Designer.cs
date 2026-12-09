namespace DVLD.Applications.Local_Driver_Licenses
{
    partial class ctrlDrivingLicenseApplicationInf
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
            panel1 = new Panel();
            label1 = new Label();
            llShowLicenceInfo = new LinkLabel();
            ctrlApplicationBasicInfo1 = new DVLD.Applications.controlles.ctrlApplicationBasicInfo();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label5 = new Label();
            lblPassedTests = new Label();
            lblAppliedFor = new Label();
            label2 = new Label();
            lblLocalDrivingLicenseApplicationID = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1066, 57);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlLightLight;
            label1.Font = new Font("Segoe UI Symbol", 10.9439993F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(312, 18);
            label1.Name = "label1";
            label1.Padding = new Padding(2);
            label1.Size = new Size(349, 29);
            label1.TabIndex = 0;
            label1.Text = "Driving LicenseApplication Inforamtion ";
            // 
            // llShowLicenceInfo
            // 
            llShowLicenceInfo.AutoSize = true;
            llShowLicenceInfo.Font = new Font("Segoe UI Historic", 9.216F, FontStyle.Bold, GraphicsUnit.Point, 0);
            llShowLicenceInfo.Location = new Point(732, 94);
            llShowLicenceInfo.Name = "llShowLicenceInfo";
            llShowLicenceInfo.Size = new Size(214, 21);
            llShowLicenceInfo.TabIndex = 6;
            llShowLicenceInfo.TabStop = true;
            llShowLicenceInfo.Text = "Show Licence Inforamtion";
            llShowLicenceInfo.LinkClicked += llShowLicenceInf_LinkClicked;
            // 
            // ctrlApplicationBasicInfo1
            // 
            ctrlApplicationBasicInfo1.BackColor = Color.Transparent;
            ctrlApplicationBasicInfo1.Location = new Point(12, 61);
            ctrlApplicationBasicInfo1.Name = "ctrlApplicationBasicInfo1";
            ctrlApplicationBasicInfo1.Size = new Size(662, 367);
            ctrlApplicationBasicInfo1.TabIndex = 2;
            ctrlApplicationBasicInfo1.Load += ctrlApplicationBasicInfo1_Load;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(lblPassedTests);
            groupBox1.Controls.Add(lblAppliedFor);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lblLocalDrivingLicenseApplicationID);
            groupBox1.Location = new Point(680, 130);
            groupBox1.MaximumSize = new Size(400, 400);
            groupBox1.MinimumSize = new Size(300, 300);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 300);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Driving Lincenses Inforamtion";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 151);
            label3.Name = "label3";
            label3.Size = new Size(105, 21);
            label3.TabIndex = 5;
            label3.Text = "PassedTests   :";
            label3.Click += label3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 100);
            label5.Name = "label5";
            label5.Size = new Size(169, 21);
            label5.TabIndex = 4;
            label5.Text = "AppliedFor                    :";
            // 
            // lblPassedTests
            // 
            lblPassedTests.AutoSize = true;
            lblPassedTests.ForeColor = Color.Red;
            lblPassedTests.Location = new Point(203, 160);
            lblPassedTests.Name = "lblPassedTests";
            lblPassedTests.Size = new Size(80, 21);
            lblPassedTests.TabIndex = 3;
            lblPassedTests.Text = "??????????";
            // 
            // lblAppliedFor
            // 
            lblAppliedFor.AutoSize = true;
            lblAppliedFor.Location = new Point(196, 100);
            lblAppliedFor.Name = "lblAppliedFor";
            lblAppliedFor.Size = new Size(87, 21);
            lblAppliedFor.TabIndex = 2;
            lblAppliedFor.Text = "???????????";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 47);
            label2.Name = "label2";
            label2.Size = new Size(260, 21);
            label2.TabIndex = 1;
            label2.Text = "Local Driving License ApplicationID :";
            // 
            // lblLocalDrivingLicenseApplicationID
            // 
            lblLocalDrivingLicenseApplicationID.AutoSize = true;
            lblLocalDrivingLicenseApplicationID.Location = new Point(291, 47);
            lblLocalDrivingLicenseApplicationID.Name = "lblLocalDrivingLicenseApplicationID";
            lblLocalDrivingLicenseApplicationID.Size = new Size(52, 21);
            lblLocalDrivingLicenseApplicationID.TabIndex = 0;
            lblLocalDrivingLicenseApplicationID.Text = "??????";
            // 
            // ctrlDrivingLicenseApplicationInf
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(llShowLicenceInfo);
            Controls.Add(groupBox1);
            Controls.Add(ctrlApplicationBasicInfo1);
            Controls.Add(panel1);
            Name = "ctrlDrivingLicenseApplicationInf";
            Size = new Size(1066, 625);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private controlles.ctrlApplicationBasicInfo ctrlApplicationBasicInfo1;
        private GroupBox groupBox1;
        private Label label5;
        private Label lblPassedTests;
        private Label lblAppliedFor;
        private Label label2;
        private Label lblLocalDrivingLicenseApplicationID;
        private Label label3;
        private LinkLabel llShowLicenceInfo;
    }
}
