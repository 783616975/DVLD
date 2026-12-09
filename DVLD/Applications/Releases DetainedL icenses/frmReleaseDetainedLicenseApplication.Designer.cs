namespace DVLD.Applications.Releases_DetainedL_icenses
{
    partial class frmReleaseDetainedLicenseApplication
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
            ctrlDriverLicenseInfoWithFilter1 = new DVLD.linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter();
            groupBox1 = new GroupBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            llShowLicenseInfo = new LinkLabel();
            llShowLicenseHistory = new LinkLabel();
            pictureBox1 = new PictureBox();
            lblTitle = new Label();
            gpDetain = new GroupBox();
            pictureBox11 = new PictureBox();
            label8 = new Label();
            lblApplicationFees = new Label();
            lblTotalFees = new Label();
            pictureBox6 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            label9 = new Label();
            pictureBox7 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            label13 = new Label();
            lblFineFees = new Label();
            lblDetainID = new Label();
            lblApplicationID = new Label();
            lblLicenseID = new Label();
            label7 = new Label();
            lblDetainDate = new Label();
            label5 = new Label();
            lblCreatedByUser = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnRelease = new Button();
            btnCLose = new Button();
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gpDetain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(27, 97);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(901, 553);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(llShowLicenseInfo);
            groupBox1.Controls.Add(llShowLicenseHistory);
            groupBox1.Location = new Point(668, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(260, 130);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.LicenseView_400;
            pictureBox3.Location = new Point(6, 82);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(73, 48);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.PersonLicenseHistory_5121;
            pictureBox2.Location = new Point(6, 28);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(73, 48);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Location = new Point(99, 82);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(135, 21);
            llShowLicenseInfo.TabIndex = 1;
            llShowLicenseInfo.TabStop = true;
            llShowLicenseInfo.Text = "Show License Info";
            llShowLicenseInfo.LinkClicked += llShowLicenseInfo_LinkClicked;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Location = new Point(85, 39);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(158, 21);
            llShowLicenseHistory.TabIndex = 0;
            llShowLicenseHistory.TabStop = true;
            llShowLicenseHistory.Text = "Show License History";
            llShowLicenseHistory.LinkClicked += llShowLicenseHistory_LinkClicked;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Release_Detained_License_512;
            pictureBox1.Location = new Point(54, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(192, 90);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(272, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(65, 25);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "label1";
            // 
            // gpDetain
            // 
            gpDetain.Controls.Add(pictureBox11);
            gpDetain.Controls.Add(label8);
            gpDetain.Controls.Add(lblApplicationFees);
            gpDetain.Controls.Add(lblTotalFees);
            gpDetain.Controls.Add(pictureBox6);
            gpDetain.Controls.Add(pictureBox8);
            gpDetain.Controls.Add(pictureBox10);
            gpDetain.Controls.Add(pictureBox9);
            gpDetain.Controls.Add(label9);
            gpDetain.Controls.Add(pictureBox7);
            gpDetain.Controls.Add(pictureBox5);
            gpDetain.Controls.Add(pictureBox4);
            gpDetain.Controls.Add(label13);
            gpDetain.Controls.Add(lblFineFees);
            gpDetain.Controls.Add(lblDetainID);
            gpDetain.Controls.Add(lblApplicationID);
            gpDetain.Controls.Add(lblLicenseID);
            gpDetain.Controls.Add(label7);
            gpDetain.Controls.Add(lblDetainDate);
            gpDetain.Controls.Add(label5);
            gpDetain.Controls.Add(lblCreatedByUser);
            gpDetain.Controls.Add(label3);
            gpDetain.Controls.Add(label2);
            gpDetain.Controls.Add(label1);
            gpDetain.Location = new Point(89, 656);
            gpDetain.Name = "gpDetain";
            gpDetain.Size = new Size(822, 174);
            gpDetain.TabIndex = 4;
            gpDetain.TabStop = false;
            gpDetain.Text = "Detain";
            // 
            // pictureBox11
            // 
            pictureBox11.Image = Properties.Resources.money_323;
            pictureBox11.Location = new Point(423, 134);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(55, 34);
            pictureBox11.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox11.TabIndex = 21;
            pictureBox11.TabStop = false;
            pictureBox11.Click += pictureBox11_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(484, 136);
            label8.Name = "label8";
            label8.Size = new Size(126, 21);
            label8.TabIndex = 20;
            label8.Text = "ApplicationFees :";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.ForeColor = Color.Crimson;
            lblApplicationFees.Location = new Point(613, 136);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(45, 21);
            lblApplicationFees.TabIndex = 19;
            lblApplicationFees.Text = "?????";
            // 
            // lblTotalFees
            // 
            lblTotalFees.AutoSize = true;
            lblTotalFees.ForeColor = Color.Crimson;
            lblTotalFees.Location = new Point(208, 136);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(45, 21);
            lblTotalFees.TabIndex = 18;
            lblTotalFees.Text = "?????";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.money_322;
            pictureBox6.Location = new Point(21, 136);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(55, 34);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 14;
            pictureBox6.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.Detain_321;
            pictureBox8.Location = new Point(423, 12);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(55, 34);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 15;
            pictureBox8.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = Properties.Resources.Number_3210;
            pictureBox10.Location = new Point(21, 25);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(55, 34);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 17;
            pictureBox10.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.Number_3210;
            pictureBox9.Location = new Point(21, 63);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(55, 34);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 16;
            pictureBox9.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(85, 136);
            label9.Name = "label9";
            label9.Size = new Size(80, 21);
            label9.TabIndex = 8;
            label9.Text = "TotalFees :";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.User_32__23;
            pictureBox7.Location = new Point(21, 96);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(55, 34);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 15;
            pictureBox7.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.Number_3210;
            pictureBox5.Location = new Point(423, 96);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(55, 34);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 14;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_321;
            pictureBox4.Location = new Point(423, 56);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(55, 34);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 13;
            pictureBox4.TabStop = false;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(484, 102);
            label13.Name = "label13";
            label13.Size = new Size(110, 21);
            label13.TabIndex = 12;
            label13.Text = "ApplicationID :";
            // 
            // lblFineFees
            // 
            lblFineFees.AutoSize = true;
            lblFineFees.Location = new Point(579, 63);
            lblFineFees.Name = "lblFineFees";
            lblFineFees.Size = new Size(31, 21);
            lblFineFees.TabIndex = 11;
            lblFineFees.Text = "???";
            // 
            // lblDetainID
            // 
            lblDetainID.AutoSize = true;
            lblDetainID.Location = new Point(579, 25);
            lblDetainID.Name = "lblDetainID";
            lblDetainID.Size = new Size(38, 21);
            lblDetainID.TabIndex = 10;
            lblDetainID.Text = "????";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(597, 102);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(38, 21);
            lblApplicationID.TabIndex = 9;
            lblApplicationID.Text = "????";
            // 
            // lblLicenseID
            // 
            lblLicenseID.AutoSize = true;
            lblLicenseID.Location = new Point(171, 25);
            lblLicenseID.Name = "lblLicenseID";
            lblLicenseID.Size = new Size(38, 21);
            lblLicenseID.TabIndex = 7;
            lblLicenseID.Text = "????";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(82, 63);
            label7.Name = "label7";
            label7.Size = new Size(94, 21);
            label7.TabIndex = 6;
            label7.Text = "DetainDate :";
            // 
            // lblDetainDate
            // 
            lblDetainDate.AutoSize = true;
            lblDetainDate.Location = new Point(182, 63);
            lblDetainDate.Name = "lblDetainDate";
            lblDetainDate.Size = new Size(66, 21);
            lblDetainDate.TabIndex = 5;
            lblDetainDate.Text = "????????";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(82, 102);
            label5.Name = "label5";
            label5.Size = new Size(120, 21);
            label5.TabIndex = 4;
            label5.Text = "CreatedByUser :";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(208, 102);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(38, 21);
            lblCreatedByUser.TabIndex = 3;
            lblCreatedByUser.Text = "????";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(484, 25);
            label3.Name = "label3";
            label3.Size = new Size(77, 21);
            label3.TabIndex = 2;
            label3.Text = "DetainID :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(484, 63);
            label2.Name = "label2";
            label2.Size = new Size(77, 21);
            label2.TabIndex = 1;
            label2.Text = "FineFees :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(82, 25);
            label1.Name = "label1";
            label1.Size = new Size(83, 21);
            label1.TabIndex = 0;
            label1.Text = "LicenseID :";
            // 
            // btnRelease
            // 
            btnRelease.Location = new Point(512, 836);
            btnRelease.Name = "btnRelease";
            btnRelease.Size = new Size(288, 30);
            btnRelease.TabIndex = 5;
            btnRelease.Text = "Release";
            btnRelease.UseVisualStyleBackColor = true;
            btnRelease.Click += btnRelease_Click;
            // 
            // btnCLose
            // 
            btnCLose.Location = new Point(89, 836);
            btnCLose.Name = "btnCLose";
            btnCLose.Size = new Size(288, 30);
            btnCLose.TabIndex = 22;
            btnCLose.Text = "Close ";
            btnCLose.UseVisualStyleBackColor = true;
            btnCLose.Click += btnCLose_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmReleaseDetainedLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 868);
            Controls.Add(btnCLose);
            Controls.Add(btnRelease);
            Controls.Add(gpDetain);
            Controls.Add(lblTitle);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox1);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Name = "frmReleaseDetainedLicenseApplication";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ReleaseDetainedLicenseApplication";
            Activated += frmReleaseDetainedLicenseApplication_Activated;
            Load += frmReleaseDetainedLicenseApplication_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gpDetain.ResumeLayout(false);
            gpDetain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private GroupBox groupBox1;
        private PictureBox pictureBox2;
        private LinkLabel llShowLicenseInfo;
        private LinkLabel llShowLicenseHistory;
        private PictureBox pictureBox1;
        private Label lblTitle;
        private PictureBox pictureBox3;
        private GroupBox gpDetain;
        private Label lblLicenseID;
        private Label label7;
        private Label lblDetainDate;
        private Label label5;
        private Label lblCreatedByUser;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox6;
        private PictureBox pictureBox8;
        private PictureBox pictureBox10;
        private PictureBox pictureBox9;
        private PictureBox pictureBox7;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Label label13;
        private Label lblFineFees;
        private Label lblDetainID;
        private Label lblApplicationID;
        private Label label9;
        private PictureBox pictureBox11;
        private Label label8;
        private Label lblApplicationFees;
        private Label lblTotalFees;
        private Button btnRelease;
        private Button btnCLose;
        private ErrorProvider errorProvider1;
    }
}