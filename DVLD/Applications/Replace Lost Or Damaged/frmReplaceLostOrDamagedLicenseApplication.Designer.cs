namespace DVLD.Applications.Replace_Lost_Or_Damaged
{
    partial class frmReplaceLostOrDamagedLicenseApplication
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
            btnIssueReplacement = new Button();
            ctrlDriverLicenseInfoWithFilter1 = new DVLD.linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter();
            gbReplacementFor = new GroupBox();
            rbDamagedLicense = new RadioButton();
            rbLostLicense = new RadioButton();
            pictureBox1 = new PictureBox();
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            lblRreplacedLicenseID = new Label();
            label14 = new Label();
            lblOldLicenseID = new Label();
            label11 = new Label();
            label9 = new Label();
            label8 = new Label();
            lblCreatedByUser = new Label();
            label6 = new Label();
            lblApplicationID = new Label();
            lblApplicationDate = new Label();
            lblApplicationFees = new Label();
            label2 = new Label();
            llShowLicenseHistory = new LinkLabel();
            llShowLicenseInfo = new LinkLabel();
            btnClose = new Button();
            gbReplacementFor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnIssueReplacement
            // 
            btnIssueReplacement.Location = new Point(864, 771);
            btnIssueReplacement.Name = "btnIssueReplacement";
            btnIssueReplacement.Size = new Size(201, 30);
            btnIssueReplacement.TabIndex = 2;
            btnIssueReplacement.Text = "IssueReplacement";
            btnIssueReplacement.UseVisualStyleBackColor = true;
            btnIssueReplacement.Click += btnIssueReplacement_Click;
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(165, 57);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(900, 572);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 3;
            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
            // 
            // gbReplacementFor
            // 
            gbReplacementFor.Controls.Add(rbDamagedLicense);
            gbReplacementFor.Controls.Add(rbLostLicense);
            gbReplacementFor.Location = new Point(830, 57);
            gbReplacementFor.Name = "gbReplacementFor";
            gbReplacementFor.Size = new Size(260, 113);
            gbReplacementFor.TabIndex = 4;
            gbReplacementFor.TabStop = false;
            gbReplacementFor.Text = "ReplacementFor";
            // 
            // rbDamagedLicense
            // 
            rbDamagedLicense.AutoSize = true;
            rbDamagedLicense.Location = new Point(64, 59);
            rbDamagedLicense.Name = "rbDamagedLicense";
            rbDamagedLicense.Size = new Size(153, 25);
            rbDamagedLicense.TabIndex = 1;
            rbDamagedLicense.TabStop = true;
            rbDamagedLicense.Text = "Damaged License";
            rbDamagedLicense.UseVisualStyleBackColor = true;
            rbDamagedLicense.CheckedChanged += rbDamagedLicense_CheckedChanged;
            // 
            // rbLostLicense
            // 
            rbLostLicense.AutoSize = true;
            rbLostLicense.Location = new Point(64, 28);
            rbLostLicense.Name = "rbLostLicense";
            rbLostLicense.Size = new Size(115, 25);
            rbLostLicense.TabIndex = 0;
            rbLostLicense.TabStop = true;
            rbLostLicense.Text = "Lost License";
            rbLostLicense.UseVisualStyleBackColor = true;
            rbLostLicense.CheckedChanged += rbLostLicense_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Damaged_Driving_License_32;
            pictureBox1.Location = new Point(3, 218);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(156, 205);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 9.792F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(437, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(208, 23);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Lost OR damaged Lincese";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox7);
            groupBox1.Controls.Add(pictureBox6);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(lblRreplacedLicenseID);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(lblOldLicenseID);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(lblCreatedByUser);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(lblApplicationID);
            groupBox1.Controls.Add(lblApplicationDate);
            groupBox1.Controls.Add(lblApplicationFees);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(221, 635);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(826, 130);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.Number_3210;
            pictureBox7.Location = new Point(366, 95);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(75, 32);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 19;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Release_Detained_License_32;
            pictureBox6.Location = new Point(366, 52);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(75, 32);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 18;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.User_32__22;
            pictureBox5.Location = new Point(366, 14);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(75, 32);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 17;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_32;
            pictureBox4.Location = new Point(6, 95);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(61, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 16;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Number_329;
            pictureBox3.Location = new Point(6, 65);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(61, 27);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 15;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Number_329;
            pictureBox2.Location = new Point(6, 21);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(61, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 14;
            pictureBox2.TabStop = false;
            // 
            // lblRreplacedLicenseID
            // 
            lblRreplacedLicenseID.AutoSize = true;
            lblRreplacedLicenseID.Location = new Point(620, 52);
            lblRreplacedLicenseID.Name = "lblRreplacedLicenseID";
            lblRreplacedLicenseID.Size = new Size(59, 21);
            lblRreplacedLicenseID.TabIndex = 13;
            lblRreplacedLicenseID.Text = "???????";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(447, 52);
            label14.Name = "label14";
            label14.Size = new Size(152, 21);
            label14.TabIndex = 12;
            label14.Text = "RreplacedLicenseID :";
            // 
            // lblOldLicenseID
            // 
            lblOldLicenseID.AutoSize = true;
            lblOldLicenseID.Location = new Point(609, 95);
            lblOldLicenseID.Name = "lblOldLicenseID";
            lblOldLicenseID.Size = new Size(38, 21);
            lblOldLicenseID.TabIndex = 11;
            lblOldLicenseID.Text = "????";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(464, 95);
            label11.Name = "label11";
            label11.Size = new Size(108, 21);
            label11.TabIndex = 9;
            label11.Text = "OldLicenseID :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(76, 25);
            label9.Name = "label9";
            label9.Size = new Size(110, 21);
            label9.TabIndex = 7;
            label9.Text = "ApplicationID :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(73, 103);
            label8.Name = "label8";
            label8.Size = new Size(126, 21);
            label8.TabIndex = 6;
            label8.Text = "ApplicationFees :";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(594, 17);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(38, 21);
            lblCreatedByUser.TabIndex = 5;
            lblCreatedByUser.Text = "????";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(447, 17);
            label6.Name = "label6";
            label6.Size = new Size(120, 21);
            label6.TabIndex = 4;
            label6.Text = "CreatedByUser :";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(192, 21);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(31, 21);
            lblApplicationID.TabIndex = 3;
            lblApplicationID.Text = "???";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(197, 71);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(38, 21);
            lblApplicationDate.TabIndex = 2;
            lblApplicationDate.Text = "????";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.Location = new Point(208, 103);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(31, 21);
            lblApplicationFees.TabIndex = 1;
            lblApplicationFees.Text = "???";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 71);
            label2.Name = "label2";
            label2.Size = new Size(127, 21);
            label2.TabIndex = 0;
            label2.Text = "ApplicationDate :";
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Location = new Point(333, 771);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(158, 21);
            llShowLicenseHistory.TabIndex = 0;
            llShowLicenseHistory.TabStop = true;
            llShowLicenseHistory.Text = "llShowLicenseHistory";
            llShowLicenseHistory.LinkClicked += llShowLicenseHistory_LinkClicked;
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Location = new Point(131, 776);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(127, 21);
            llShowLicenseInfo.TabIndex = 8;
            llShowLicenseInfo.TabStop = true;
            llShowLicenseInfo.Text = "ShowLicenseInfo";
            llShowLicenseInfo.LinkClicked += llShowLicenseInfo_LinkClicked;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(596, 771);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(235, 30);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close ";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmReplaceLostOrDamagedLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1102, 806);
            Controls.Add(btnClose);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Controls.Add(pictureBox1);
            Controls.Add(gbReplacementFor);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Controls.Add(btnIssueReplacement);
            Name = "frmReplaceLostOrDamagedLicenseApplication";
            Text = "frmReplaceLostOrDamagedLicenseApplication";
            Activated += frmReplaceLostOrDamagedLicenseApplication_Activated;
            Load += frmReplaceLostOrDamagedLicenseApplication_Load;
            gbReplacementFor.ResumeLayout(false);
            gbReplacementFor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnIssueReplacement;
        private linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private GroupBox gbReplacementFor;
        private RadioButton rbDamagedLicense;
        private RadioButton rbLostLicense;
        private PictureBox pictureBox1;
        private Label lblTitle;
        private GroupBox groupBox1;
        private LinkLabel llShowLicenseHistory;
        private LinkLabel llShowLicenseInfo;
        private Label label9;
        private Label label8;
        private Label lblCreatedByUser;
        private Label label6;
        private Label lblApplicationID;
        private Label lblApplicationDate;
        private Label lblApplicationFees;
        private Label label2;
        private Button btnClose;
        private Label lblRreplacedLicenseID;
        private Label label14;
        private Label lblOldLicenseID;
        private Label label11;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
    }
}