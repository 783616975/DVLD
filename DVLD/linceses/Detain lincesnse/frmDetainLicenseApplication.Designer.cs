namespace DVLD.linceses.Detain_lincesnse
{
    partial class frmDetainLicenseApplication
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
            lblTitle = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            label = new Label();
            lblDetainID = new Label();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            label10 = new Label();
            label9 = new Label();
            lblLicenseID = new Label();
            lblDetainDate = new Label();
            lblCreatedByUser = new Label();
            label4 = new Label();
            label1 = new Label();
            txtFineFees = new TextBox();
            btnDetain = new Button();
            btnClose = new Button();
            errorProvider1 = new ErrorProvider(components);
            llShowLicenseHistory = new LinkLabel();
            llShowLicenseInfo = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(227, 60);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(831, 552);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.SeaShell;
            lblTitle.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(381, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(5);
            lblTitle.Size = new Size(275, 35);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Detain Lincesnse Application ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Detain_5121;
            pictureBox1.Location = new Point(12, 221);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(209, 209);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label);
            groupBox1.Controls.Add(lblDetainID);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(lblLicenseID);
            groupBox1.Controls.Add(lblDetainDate);
            groupBox1.Controls.Add(lblCreatedByUser);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtFineFees);
            groupBox1.Location = new Point(216, 634);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(791, 118);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(272, 28);
            label.Name = "label";
            label.Size = new Size(81, 21);
            label.TabIndex = 13;
            label.Text = "Detain ID :";
            // 
            // lblDetainID
            // 
            lblDetainID.AutoSize = true;
            lblDetainID.Location = new Point(359, 33);
            lblDetainID.Name = "lblDetainID";
            lblDetainID.Size = new Size(38, 21);
            lblDetainID.TabIndex = 12;
            lblDetainID.Text = "????";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.Number_3210;
            pictureBox5.Location = new Point(454, 18);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(52, 40);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 6;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.User_32__26;
            pictureBox4.Location = new Point(24, 76);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(51, 29);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.money_324;
            pictureBox3.Location = new Point(454, 64);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(64, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Number_3210;
            pictureBox2.Location = new Point(24, 28);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(52, 30);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(524, 28);
            label10.Name = "label10";
            label10.Size = new Size(94, 21);
            label10.TabIndex = 5;
            label10.Text = "DetainDate :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(82, 79);
            label9.Name = "label9";
            label9.Size = new Size(120, 21);
            label9.TabIndex = 9;
            label9.Text = "CreatedByUser :";
            // 
            // lblLicenseID
            // 
            lblLicenseID.AutoSize = true;
            lblLicenseID.Location = new Point(215, 28);
            lblLicenseID.Name = "lblLicenseID";
            lblLicenseID.Size = new Size(38, 21);
            lblLicenseID.TabIndex = 8;
            lblLicenseID.Text = "????";
            // 
            // lblDetainDate
            // 
            lblDetainDate.AutoSize = true;
            lblDetainDate.Location = new Point(625, 25);
            lblDetainDate.Name = "lblDetainDate";
            lblDetainDate.Size = new Size(52, 21);
            lblDetainDate.TabIndex = 6;
            lblDetainDate.Text = "??????";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(215, 79);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(45, 21);
            lblCreatedByUser.TabIndex = 5;
            lblCreatedByUser.Text = "?????";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(524, 76);
            label4.Name = "label4";
            label4.Size = new Size(77, 21);
            label4.TabIndex = 4;
            label4.Text = "FineFees :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(82, 33);
            label1.Name = "label1";
            label1.Size = new Size(83, 21);
            label1.TabIndex = 1;
            label1.Text = "LicenseID :";
            // 
            // txtFineFees
            // 
            txtFineFees.Location = new Point(625, 76);
            txtFineFees.Name = "txtFineFees";
            txtFineFees.Size = new Size(160, 29);
            txtFineFees.TabIndex = 0;
            txtFineFees.Validating += txtFineFees_Validating;
            // 
            // btnDetain
            // 
            btnDetain.Location = new Point(802, 758);
            btnDetain.Name = "btnDetain";
            btnDetain.Size = new Size(171, 39);
            btnDetain.TabIndex = 0;
            btnDetain.Text = "Detain";
            btnDetain.UseVisualStyleBackColor = true;
            btnDetain.Click += btnDetain_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(585, 758);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(171, 39);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close ";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Location = new Point(240, 767);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(154, 21);
            llShowLicenseHistory.TabIndex = 5;
            llShowLicenseHistory.TabStop = true;
            llShowLicenseHistory.Text = "ShowLicenseHistory ";
            llShowLicenseHistory.LinkClicked += llShowLicenseHistory_LinkClicked;
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Location = new Point(414, 767);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(131, 21);
            llShowLicenseInfo.TabIndex = 6;
            llShowLicenseInfo.TabStop = true;
            llShowLicenseInfo.Text = "ShowLicenseInfo ";
            llShowLicenseInfo.LinkClicked += llShowLicenseInfo_LinkClicked;
            // 
            // frmDetainLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 804);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(btnClose);
            Controls.Add(btnDetain);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Controls.Add(lblTitle);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Name = "frmDetainLicenseApplication";
            Text = "frmDetainLicenseApplication";
            Activated += frmDetainLicenseApplication_Activated;
            Load += frmDetainLicenseApplication_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Local_Lincese.Controlles.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private Label lblTitle;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private Button btnDetain;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private Label label10;
        private Label label9;
        private Label lblLicenseID;
        private Label lblDetainDate;
        private Label lblCreatedByUser;
        private Label label4;
        private Label label1;
        private TextBox txtFineFees;
        private Button btnClose;
        private ErrorProvider errorProvider1;
        private LinkLabel llShowLicenseInfo;
        private LinkLabel llShowLicenseHistory;
        private Label label;
        private Label lblDetainID;
    }
}