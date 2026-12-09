namespace DVLD.Applications.Renew
{
    partial class frmRenewLocalDrivingLicenseApplication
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
            ctrlDriverLicenseInfoWithFilter1 = new DVLD.linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter();
            gpApplicationInfo = new GroupBox();
            txtNotes = new TextBox();
            lblTotalFees = new Label();
            lblLicenseFees = new Label();
            lblCreatedByUser = new Label();
            lblExpirationDate = new Label();
            lblApplicationFees = new Label();
            lblApplicationDate = new Label();
            lblIssueDate = new Label();
            lblRenewedLicenseID = new Label();
            lblOldLicenseID = new Label();
            label12 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            lblApplicationID = new Label();
            btnRenewLicense = new Button();
            llShowLicenseHistory = new LinkLabel();
            llShowLicenseInfo = new LinkLabel();
            label20 = new Label();
            gpApplicationInfo.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(12, 54);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(893, 791);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
            // 
            // gpApplicationInfo
            // 
            gpApplicationInfo.Controls.Add(txtNotes);
            gpApplicationInfo.Controls.Add(lblTotalFees);
            gpApplicationInfo.Controls.Add(lblLicenseFees);
            gpApplicationInfo.Controls.Add(lblCreatedByUser);
            gpApplicationInfo.Controls.Add(lblExpirationDate);
            gpApplicationInfo.Controls.Add(lblApplicationFees);
            gpApplicationInfo.Controls.Add(lblApplicationDate);
            gpApplicationInfo.Controls.Add(lblIssueDate);
            gpApplicationInfo.Controls.Add(lblRenewedLicenseID);
            gpApplicationInfo.Controls.Add(lblOldLicenseID);
            gpApplicationInfo.Controls.Add(label12);
            gpApplicationInfo.Controls.Add(label9);
            gpApplicationInfo.Controls.Add(label8);
            gpApplicationInfo.Controls.Add(label7);
            gpApplicationInfo.Controls.Add(label6);
            gpApplicationInfo.Controls.Add(label5);
            gpApplicationInfo.Controls.Add(label4);
            gpApplicationInfo.Controls.Add(label3);
            gpApplicationInfo.Controls.Add(label2);
            gpApplicationInfo.Controls.Add(label1);
            gpApplicationInfo.Location = new Point(68, 615);
            gpApplicationInfo.Name = "gpApplicationInfo";
            gpApplicationInfo.Size = new Size(843, 227);
            gpApplicationInfo.TabIndex = 1;
            gpApplicationInfo.TabStop = false;
            gpApplicationInfo.Text = "ApplicationInfo";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(518, 147);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(319, 72);
            txtNotes.TabIndex = 19;
            // 
            // lblTotalFees
            // 
            lblTotalFees.AutoSize = true;
            lblTotalFees.Location = new Point(556, 85);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(59, 21);
            lblTotalFees.TabIndex = 18;
            lblTotalFees.Text = "???????";
            // 
            // lblLicenseFees
            // 
            lblLicenseFees.AutoSize = true;
            lblLicenseFees.Location = new Point(585, 123);
            lblLicenseFees.Name = "lblLicenseFees";
            lblLicenseFees.Size = new Size(87, 21);
            lblLicenseFees.TabIndex = 17;
            lblLicenseFees.Text = "???????????";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(153, 159);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(52, 21);
            lblCreatedByUser.TabIndex = 14;
            lblCreatedByUser.Text = "??????";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(153, 123);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(66, 21);
            lblExpirationDate.TabIndex = 15;
            lblExpirationDate.Text = "????????";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.Location = new Point(170, 195);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(52, 21);
            lblApplicationFees.TabIndex = 2;
            lblApplicationFees.Text = "??????";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(604, 25);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(73, 21);
            lblApplicationDate.TabIndex = 15;
            lblApplicationDate.Text = "?????????";
            lblApplicationDate.Click += label17_Click;
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Location = new Point(556, 52);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(73, 21);
            lblIssueDate.TabIndex = 14;
            lblIssueDate.Text = "?????????";
            lblIssueDate.Click += label16_Click;
            // 
            // lblRenewedLicenseID
            // 
            lblRenewedLicenseID.AutoSize = true;
            lblRenewedLicenseID.Location = new Point(174, 85);
            lblRenewedLicenseID.Name = "lblRenewedLicenseID";
            lblRenewedLicenseID.Size = new Size(45, 21);
            lblRenewedLicenseID.TabIndex = 13;
            lblRenewedLicenseID.Text = "?????";
            // 
            // lblOldLicenseID
            // 
            lblOldLicenseID.AutoSize = true;
            lblOldLicenseID.Location = new Point(128, 40);
            lblOldLicenseID.Name = "lblOldLicenseID";
            lblOldLicenseID.Size = new Size(80, 21);
            lblOldLicenseID.TabIndex = 12;
            lblOldLicenseID.Text = "??????????";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(454, 19);
            label12.Name = "label12";
            label12.Size = new Size(144, 21);
            label12.TabIndex = 10;
            label12.Text = "lblApplicationDate :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(21, 123);
            label9.Name = "label9";
            label9.Size = new Size(118, 21);
            label9.TabIndex = 8;
            label9.Text = "ExpirationDate :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(21, 85);
            label8.Name = "label8";
            label8.Size = new Size(147, 21);
            label8.TabIndex = 7;
            label8.Text = "RenewedLicenseID :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(21, 159);
            label7.Name = "label7";
            label7.Size = new Size(120, 21);
            label7.TabIndex = 6;
            label7.Text = "CreatedByUser :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 195);
            label6.Name = "label6";
            label6.Size = new Size(143, 21);
            label6.TabIndex = 5;
            label6.Text = "lblApplicationFees :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(454, 52);
            label5.Name = "label5";
            label5.Size = new Size(88, 21);
            label5.TabIndex = 4;
            label5.Text = "IssueDate  :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(453, 85);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 3;
            label4.Text = "TotalFees :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(453, 123);
            label3.Name = "label3";
            label3.Size = new Size(99, 21);
            label3.TabIndex = 2;
            label3.Text = "LicenseFees :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(454, 176);
            label2.Name = "label2";
            label2.Size = new Size(58, 21);
            label2.TabIndex = 1;
            label2.Text = "Notes :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 40);
            label1.Name = "label1";
            label1.Size = new Size(108, 21);
            label1.TabIndex = 0;
            label1.Text = "OldLicenseID :";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Crimson;
            lblTitle.Location = new Point(355, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(5);
            lblTitle.Size = new Size(157, 41);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "Renew Linceses ";
            lblTitle.UseCompatibleTextRendering = true;
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(235, 845);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(38, 21);
            lblApplicationID.TabIndex = 14;
            lblApplicationID.Text = "????";
            // 
            // btnRenewLicense
            // 
            btnRenewLicense.Location = new Point(527, 848);
            btnRenewLicense.Name = "btnRenewLicense";
            btnRenewLicense.Size = new Size(156, 30);
            btnRenewLicense.TabIndex = 15;
            btnRenewLicense.Text = "RenewLicense";
            btnRenewLicense.UseVisualStyleBackColor = true;
            btnRenewLicense.Click += btnRenewLicense_Click;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Location = new Point(734, 54);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(158, 21);
            llShowLicenseHistory.TabIndex = 16;
            llShowLicenseHistory.TabStop = true;
            llShowLicenseHistory.Text = "Show License History";
            llShowLicenseHistory.LinkClicked += llShowLicenseHistory_LinkClicked_1;
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Location = new Point(747, 100);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(135, 21);
            llShowLicenseInfo.TabIndex = 17;
            llShowLicenseInfo.TabStop = true;
            llShowLicenseInfo.Text = "Show License Info";
            llShowLicenseInfo.LinkClicked += llShowLicenseInfo_LinkClicked_1;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(89, 840);
            label20.Name = "label20";
            label20.Size = new Size(114, 21);
            label20.TabIndex = 16;
            label20.Text = "ApplicationID : ";
            // 
            // frmRenewLocalDrivingLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(929, 881);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(btnRenewLicense);
            Controls.Add(lblApplicationID);
            Controls.Add(gpApplicationInfo);
            Controls.Add(label20);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmRenewLocalDrivingLicenseApplication";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmRenewLocalDrivingLicenseApplication";
            Activated += frmRenewLocalDrivingLicenseApplication_Activated;
            Load += frmRenewLocalDrivingLicenseApplication_Load;
            gpApplicationInfo.ResumeLayout(false);
            gpApplicationInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private GroupBox gpApplicationInfo;
        private Label label12;
        private Label lblTitle;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblApplicationFees;
        private Label lblTotalFees;
        private Label lblLicenseFees;
        private Label lblCreatedByUser;
        private Label lblExpirationDate;
        private Label lblApplicationDate;
        private Label lblIssueDate;
        private Label lblRenewedLicenseID;
        private Label lblOldLicenseID;
        private Label lblApplicationID;
        private TextBox txtNotes;
        private Button btnRenewLicense;
        private LinkLabel llShowLicenseHistory;
        private LinkLabel llShowLicenseInfo;
        private Label label20;
    }
}