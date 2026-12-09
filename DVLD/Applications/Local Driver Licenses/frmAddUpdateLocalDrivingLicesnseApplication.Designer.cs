namespace DVLD.Applications.Local_Driver_Licenses
{
    partial class frmAddUpdateLocalDrivingLicesnseApplication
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
            panel1 = new Panel();
            pictureBox6 = new PictureBox();
            lblTitle = new Label();
            tcApplicationInfo = new TabControl();
            tpPersonalInfo = new TabPage();
            btnApplicationInfoNext = new Button();
            ctrlPersonCardWithFilter1 = new DVLD.People.Controlles.PepoleWithFillter();
            tpApplicationInfo = new TabPage();
            groupBox1 = new GroupBox();
            panel2 = new Panel();
            btnClose = new Button();
            btnSave = new Button();
            lblLocalDrivingLicebseApplicationID = new Label();
            lblApplicationDate = new Label();
            lblFees = new Label();
            lblCreatedByUser = new Label();
            cbLicenseClass = new ComboBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            tcApplicationInfo.SuspendLayout();
            tpPersonalInfo.SuspendLayout();
            tpApplicationInfo.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(855, 129);
            panel1.TabIndex = 0;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Local_Driving_License_5121;
            pictureBox6.Location = new Point(288, 12);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(228, 80);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 1;
            pictureBox6.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(262, 95);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(3);
            lblTitle.Size = new Size(287, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Local Driving Lincese ";
            // 
            // tcApplicationInfo
            // 
            tcApplicationInfo.Controls.Add(tpPersonalInfo);
            tcApplicationInfo.Controls.Add(tpApplicationInfo);
            tcApplicationInfo.Dock = DockStyle.Fill;
            tcApplicationInfo.Location = new Point(0, 129);
            tcApplicationInfo.Name = "tcApplicationInfo";
            tcApplicationInfo.SelectedIndex = 0;
            tcApplicationInfo.Size = new Size(855, 646);
            tcApplicationInfo.TabIndex = 1;
            // 
            // tpPersonalInfo
            // 
            tpPersonalInfo.Controls.Add(btnApplicationInfoNext);
            tpPersonalInfo.Controls.Add(ctrlPersonCardWithFilter1);
            tpPersonalInfo.Location = new Point(4, 30);
            tpPersonalInfo.Name = "tpPersonalInfo";
            tpPersonalInfo.Padding = new Padding(3);
            tpPersonalInfo.Size = new Size(847, 612);
            tpPersonalInfo.TabIndex = 0;
            tpPersonalInfo.Text = "Persone Inforamition";
            tpPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // btnApplicationInfoNext
            // 
            btnApplicationInfoNext.BackColor = SystemColors.MenuHighlight;
            btnApplicationInfoNext.FlatStyle = FlatStyle.Popup;
            btnApplicationInfoNext.Location = new Point(419, 545);
            btnApplicationInfoNext.Name = "btnApplicationInfoNext";
            btnApplicationInfoNext.Size = new Size(237, 49);
            btnApplicationInfoNext.TabIndex = 1;
            btnApplicationInfoNext.Text = "Go to Next Step";
            btnApplicationInfoNext.UseVisualStyleBackColor = false;
            btnApplicationInfoNext.Click += btnApplicationInfoNext_Click;
            // 
            // ctrlPersonCardWithFilter1
            // 
            ctrlPersonCardWithFilter1.BackColor = Color.Olive;
            ctrlPersonCardWithFilter1.Dock = DockStyle.Fill;
            ctrlPersonCardWithFilter1.ForeColor = Color.White;
            ctrlPersonCardWithFilter1.Location = new Point(3, 3);
            ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            ctrlPersonCardWithFilter1.Size = new Size(841, 606);
            ctrlPersonCardWithFilter1.TabIndex = 0;
            ctrlPersonCardWithFilter1.OnPersonSelected += ctrlPersonCardWithFilter1_OnPersonSelected;
            ctrlPersonCardWithFilter1.Load += pepoleWithFillter1_Load;
            // 
            // tpApplicationInfo
            // 
            tpApplicationInfo.Controls.Add(groupBox1);
            tpApplicationInfo.Location = new Point(4, 30);
            tpApplicationInfo.Name = "tpApplicationInfo";
            tpApplicationInfo.Padding = new Padding(3);
            tpApplicationInfo.Size = new Size(847, 612);
            tpApplicationInfo.TabIndex = 1;
            tpApplicationInfo.Text = "ApplicationI nfo";
            tpApplicationInfo.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel2);
            groupBox1.Controls.Add(lblLocalDrivingLicebseApplicationID);
            groupBox1.Controls.Add(lblApplicationDate);
            groupBox1.Controls.Add(lblFees);
            groupBox1.Controls.Add(lblCreatedByUser);
            groupBox1.Controls.Add(cbLicenseClass);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(841, 606);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Add new local driving ";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnClose);
            panel2.Controls.Add(btnSave);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(3, 522);
            panel2.Name = "panel2";
            panel2.Size = new Size(835, 81);
            panel2.TabIndex = 16;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.HotTrack;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Location = new Point(27, 11);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(234, 50);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.Location = new Point(401, 11);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(232, 50);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // lblLocalDrivingLicebseApplicationID
            // 
            lblLocalDrivingLicebseApplicationID.AutoSize = true;
            lblLocalDrivingLicebseApplicationID.Location = new Point(391, 96);
            lblLocalDrivingLicebseApplicationID.Name = "lblLocalDrivingLicebseApplicationID";
            lblLocalDrivingLicebseApplicationID.Size = new Size(66, 21);
            lblLocalDrivingLicebseApplicationID.TabIndex = 15;
            lblLocalDrivingLicebseApplicationID.Text = "????????";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(391, 165);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(66, 21);
            lblApplicationDate.TabIndex = 14;
            lblApplicationDate.Text = "????????";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Location = new Point(404, 318);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(66, 21);
            lblFees.TabIndex = 13;
            lblFees.Text = "????????";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(415, 391);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(66, 21);
            lblCreatedByUser.TabIndex = 12;
            lblCreatedByUser.Text = "????????";
            lblCreatedByUser.Click += label7_Click;
            // 
            // cbLicenseClass
            // 
            cbLicenseClass.FormattingEnabled = true;
            cbLicenseClass.Location = new Point(391, 239);
            cbLicenseClass.Name = "cbLicenseClass";
            cbLicenseClass.Size = new Size(158, 29);
            cbLicenseClass.TabIndex = 11;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.User_32__2;
            pictureBox5.Location = new Point(30, 379);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(68, 51);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 9;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_32___2;
            pictureBox4.Location = new Point(30, 305);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(68, 51);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Local_Driving_License_512;
            pictureBox3.Location = new Point(30, 230);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(68, 51);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Number_322;
            pictureBox2.Location = new Point(30, 153);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(68, 51);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Number_322;
            pictureBox1.Location = new Point(30, 66);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(68, 51);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.FlatStyle = FlatStyle.Popup;
            label5.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(195, 390);
            label5.Name = "label5";
            label5.Padding = new Padding(3);
            label5.Size = new Size(127, 29);
            label5.TabIndex = 4;
            label5.Text = "Create By    :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.FlatStyle = FlatStyle.Popup;
            label4.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(125, 317);
            label4.Name = "label4";
            label4.Padding = new Padding(3);
            label4.Size = new Size(197, 29);
            label4.TabIndex = 3;
            label4.Text = "D_L_Application Fess:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.Popup;
            label3.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(108, 164);
            label3.Name = "label3";
            label3.Padding = new Padding(3);
            label3.Size = new Size(214, 29);
            label3.TabIndex = 2;
            label3.Text = "D_L_Application Date  :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(108, 239);
            label2.Name = "label2";
            label2.Padding = new Padding(3);
            label2.Size = new Size(217, 29);
            label2.TabIndex = 1;
            label2.Text = "D_L_Application  Class :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(135, 88);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(187, 29);
            label1.TabIndex = 0;
            label1.Text = "D_L_Application ID :";
            // 
            // frmAddUpdateLocalDrivingLicesnseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(855, 775);
            Controls.Add(tcApplicationInfo);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmAddUpdateLocalDrivingLicesnseApplication";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAddUpdateLocalDrivingLicesnseApplication";
            Activated += frmAddUpdateLocalDrivingLicesnseApplication_Activated;
            Load += frmAddUpdateLocalDrivingLicesnseApplication_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            tcApplicationInfo.ResumeLayout(false);
            tpPersonalInfo.ResumeLayout(false);
            tpApplicationInfo.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTitle;
        private TabControl tcApplicationInfo;
        private TabPage tpPersonalInfo;
        private TabPage tpApplicationInfo;
        private People.Controlles.PepoleWithFillter ctrlPersonCardWithFilter1;
        private Button btnApplicationInfoNext;
        private GroupBox groupBox1;
        private Label label5;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label4;
        private Label lblCreatedByUser;
        private ComboBox cbLicenseClass;
        private Label lblLocalDrivingLicebseApplicationID;
        private Label lblApplicationDate;
        private Label lblFees;
        private Panel panel2;
        private Button btnClose;
        private Button btnSave;
        private PictureBox pictureBox6;
    }
}