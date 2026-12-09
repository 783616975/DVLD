namespace DVLD.Applications.controlles
{
    partial class ctrlApplicationBasicInfo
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
            llViewPersonInfo = new LinkLabel();
            label10 = new Label();
            groupBox1 = new GroupBox();
            lblApplicant = new Label();
            lblCreatedByUser = new Label();
            lblStatusDate = new Label();
            lblDate = new Label();
            lblType = new Label();
            lblFees = new Label();
            lblStatus = new Label();
            lblApplicationID = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(llViewPersonInfo);
            panel1.Controls.Add(label10);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(682, 73);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // llViewPersonInfo
            // 
            llViewPersonInfo.AutoSize = true;
            llViewPersonInfo.Font = new Font("Segoe UI Semibold", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            llViewPersonInfo.Location = new Point(316, 32);
            llViewPersonInfo.Name = "llViewPersonInfo";
            llViewPersonInfo.Size = new Size(284, 23);
            llViewPersonInfo.TabIndex = 1;
            llViewPersonInfo.TabStop = true;
            llViewPersonInfo.Text = "Viwe All Inforamtion About Persone";
            llViewPersonInfo.LinkClicked += llViewPersonInfo_LinkClicked;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.Location = new Point(12, 26);
            label10.Name = "label10";
            label10.Size = new Size(195, 30);
            label10.TabIndex = 0;
            label10.Text = "Application Types ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblApplicant);
            groupBox1.Controls.Add(lblCreatedByUser);
            groupBox1.Controls.Add(lblStatusDate);
            groupBox1.Controls.Add(lblDate);
            groupBox1.Controls.Add(lblType);
            groupBox1.Controls.Add(lblFees);
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(lblApplicationID);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 73);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(682, 293);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Inforamtion About Applaciont ";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lblApplicant
            // 
            lblApplicant.AutoSize = true;
            lblApplicant.FlatStyle = FlatStyle.Flat;
            lblApplicant.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApplicant.Location = new Point(213, 237);
            lblApplicant.Name = "lblApplicant";
            lblApplicant.Size = new Size(156, 25);
            lblApplicant.TabIndex = 15;
            lblApplicant.Text = "????????????????";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.FlatStyle = FlatStyle.Flat;
            lblCreatedByUser.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreatedByUser.Location = new Point(176, 193);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(147, 25);
            lblCreatedByUser.TabIndex = 14;
            lblCreatedByUser.Text = "???????????????";
            // 
            // lblStatusDate
            // 
            lblStatusDate.AutoSize = true;
            lblStatusDate.FlatStyle = FlatStyle.Flat;
            lblStatusDate.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusDate.Location = new Point(467, 108);
            lblStatusDate.Name = "lblStatusDate";
            lblStatusDate.Size = new Size(120, 25);
            lblStatusDate.TabIndex = 13;
            lblStatusDate.Text = "????????????";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.FlatStyle = FlatStyle.Flat;
            lblDate.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(478, 69);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(84, 25);
            lblDate.TabIndex = 12;
            lblDate.Text = "????????";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.FlatStyle = FlatStyle.Flat;
            lblType.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(173, 146);
            lblType.Name = "lblType";
            lblType.Size = new Size(120, 25);
            lblType.TabIndex = 11;
            lblType.Text = "????????????";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.FlatStyle = FlatStyle.Flat;
            lblFees.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFees.Location = new Point(158, 98);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(66, 25);
            lblFees.TabIndex = 10;
            lblFees.Text = "??????";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.FlatStyle = FlatStyle.Flat;
            lblStatus.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(521, 34);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(66, 25);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "??????";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.FlatStyle = FlatStyle.Flat;
            lblApplicationID.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApplicationID.Location = new Point(149, 46);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(75, 25);
            lblApplicationID.TabIndex = 8;
            lblApplicationID.Text = "???????";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.FlatStyle = FlatStyle.Flat;
            label8.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(3, 146);
            label8.Name = "label8";
            label8.Size = new Size(161, 25);
            label8.TabIndex = 7;
            label8.Text = "Application Type :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.FlatStyle = FlatStyle.Flat;
            label7.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(338, 34);
            label7.Name = "label7";
            label7.Size = new Size(177, 25);
            label7.TabIndex = 6;
            label7.Text = "Application Status  :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.FlatStyle = FlatStyle.Flat;
            label6.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(0, 237);
            label6.Name = "label6";
            label6.Size = new Size(207, 25);
            label6.TabIndex = 5;
            label6.Text = "Application Full Name :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.FlatStyle = FlatStyle.Flat;
            label5.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(3, 193);
            label5.Name = "label5";
            label5.Size = new Size(167, 25);
            label5.TabIndex = 4;
            label5.Text = "Create By User ID :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(348, 69);
            label4.Name = "label4";
            label4.Size = new Size(100, 25);
            label4.TabIndex = 3;
            label4.Text = "Date         :";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(338, 108);
            label3.Name = "label3";
            label3.Size = new Size(115, 25);
            label3.TabIndex = 2;
            label3.Text = "Status Date :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 98);
            label2.Name = "label2";
            label2.Size = new Size(161, 25);
            label2.TabIndex = 1;
            label2.Text = "Application  fees :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 46);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 0;
            label1.Text = "Application ID :";
            // 
            // ctrlApplicationBasicInfo
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "ctrlApplicationBasicInfo";
            Size = new Size(682, 366);
            Load += ctrlApplicationBasicInfo_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label lblDate;
        private Label lblType;
        private Label lblFees;
        private Label lblStatus;
        private Label lblApplicationID;
        private Label label8;
        private Label label7;
        private Label lblApplicant;
        private Label lblCreatedByUser;
        private Label lblStatusDate;
        private LinkLabel llViewPersonInfo;
        private Label label10;
    }
}
