namespace DVLD.People
{
    partial class FrmFindPersone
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
            panel2 = new Panel();
            tcUserInfo = new TabControl();
            tpPersonalInfo = new TabPage();
            btnPersonInfoNext = new Button();
            ctrlPersonCardWithFilter1 = new DVLD.People.Controlles.PepoleWithFillter();
            tpLoginInfo = new TabPage();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblUserID = new Label();
            btClose = new Button();
            btnSave = new Button();
            chkIsActive = new RadioButton();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtUserName = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            button1 = new Button();
            pictureBox1 = new PictureBox();
            panel2.SuspendLayout();
            tcUserInfo.SuspendLayout();
            tpPersonalInfo.SuspendLayout();
            tpLoginInfo.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(tcUserInfo);
            panel2.Controls.Add(panel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1178, 838);
            panel2.TabIndex = 1;
            // 
            // tcUserInfo
            // 
            tcUserInfo.Controls.Add(tpPersonalInfo);
            tcUserInfo.Controls.Add(tpLoginInfo);
            tcUserInfo.Dock = DockStyle.Fill;
            tcUserInfo.Location = new Point(0, 159);
            tcUserInfo.Name = "tcUserInfo";
            tcUserInfo.SelectedIndex = 0;
            tcUserInfo.Size = new Size(1178, 679);
            tcUserInfo.TabIndex = 2;
            // 
            // tpPersonalInfo
            // 
            tpPersonalInfo.Controls.Add(btnPersonInfoNext);
            tpPersonalInfo.Controls.Add(ctrlPersonCardWithFilter1);
            tpPersonalInfo.Location = new Point(4, 30);
            tpPersonalInfo.Name = "tpPersonalInfo";
            tpPersonalInfo.Padding = new Padding(3);
            tpPersonalInfo.Size = new Size(1170, 645);
            tpPersonalInfo.TabIndex = 0;
            tpPersonalInfo.Text = "PersonalInfo";
            tpPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // btnPersonInfoNext
            // 
            btnPersonInfoNext.BackColor = Color.Blue;
            btnPersonInfoNext.Location = new Point(803, 550);
            btnPersonInfoNext.Name = "btnPersonInfoNext";
            btnPersonInfoNext.Size = new Size(98, 47);
            btnPersonInfoNext.TabIndex = 1;
            btnPersonInfoNext.Text = "Next";
            btnPersonInfoNext.UseVisualStyleBackColor = false;
            btnPersonInfoNext.Click += btnPersonInfoNext_Click;
            // 
            // ctrlPersonCardWithFilter1
            // 
            ctrlPersonCardWithFilter1.BackColor = SystemColors.Desktop;
            ctrlPersonCardWithFilter1.ForeColor = Color.White;
            ctrlPersonCardWithFilter1.Location = new Point(-4, 0);
            ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            ctrlPersonCardWithFilter1.Size = new Size(1328, 749);
            ctrlPersonCardWithFilter1.TabIndex = 0;
            ctrlPersonCardWithFilter1.Load += ctrlPersonCardWithFilter1_Load;
            // 
            // tpLoginInfo
            // 
            tpLoginInfo.Controls.Add(label6);
            tpLoginInfo.Controls.Add(label5);
            tpLoginInfo.Controls.Add(label4);
            tpLoginInfo.Controls.Add(label3);
            tpLoginInfo.Controls.Add(label2);
            tpLoginInfo.Controls.Add(lblUserID);
            tpLoginInfo.Controls.Add(btClose);
            tpLoginInfo.Controls.Add(btnSave);
            tpLoginInfo.Controls.Add(chkIsActive);
            tpLoginInfo.Controls.Add(txtPassword);
            tpLoginInfo.Controls.Add(txtConfirmPassword);
            tpLoginInfo.Controls.Add(txtUserName);
            tpLoginInfo.Controls.Add(label1);
            tpLoginInfo.Location = new Point(4, 30);
            tpLoginInfo.Name = "tpLoginInfo";
            tpLoginInfo.Padding = new Padding(3);
            tpLoginInfo.Size = new Size(1170, 645);
            tpLoginInfo.TabIndex = 1;
            tpLoginInfo.Text = "LoginInfo";
            tpLoginInfo.UseVisualStyleBackColor = true;
            tpLoginInfo.Click += tpLoginInfo_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(188, 292);
            label6.Name = "label6";
            label6.Size = new Size(52, 21);
            label6.TabIndex = 12;
            label6.Text = "label2";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(217, 93);
            label5.Name = "label5";
            label5.Size = new Size(52, 21);
            label5.TabIndex = 11;
            label5.Text = "label2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(188, 221);
            label4.Name = "label4";
            label4.Size = new Size(52, 21);
            label4.TabIndex = 10;
            label4.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(205, 155);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 9;
            label3.Text = "label2";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 179);
            label2.Name = "label2";
            label2.Size = new Size(52, 21);
            label2.TabIndex = 8;
            label2.Text = "label2";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Location = new Point(327, 33);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(52, 21);
            lblUserID.TabIndex = 7;
            lblUserID.Text = "label2";
            // 
            // btClose
            // 
            btClose.Location = new Point(142, 400);
            btClose.Name = "btClose";
            btClose.Size = new Size(98, 46);
            btClose.TabIndex = 6;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            btClose.Click += btClose_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(518, 400);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(109, 46);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(295, 301);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.RightToLeft = RightToLeft.No;
            chkIsActive.Size = new Size(84, 25);
            chkIsActive.TabIndex = 4;
            chkIsActive.TabStop = true;
            chkIsActive.Text = "IsActive";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(320, 155);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(130, 29);
            txtPassword.TabIndex = 3;
            txtPassword.Validating += txtPassword_Validating;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(320, 213);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(130, 29);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.Validating += txtConfirmPassword_Validating;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(320, 85);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(130, 29);
            txtUserName.TabIndex = 1;
            txtUserName.Validating += txtUserName_Validating;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(232, 33);
            label1.Name = "label1";
            label1.Size = new Size(65, 21);
            label1.TabIndex = 0;
            label1.Text = "User ID ";
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1178, 159);
            panel1.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(420, 114);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(137, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New User";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // button1
            // 
            button1.Location = new Point(445, 841);
            button1.Name = "button1";
            button1.Size = new Size(8, 32);
            button1.TabIndex = 2;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Add_New_User_32;
            pictureBox1.Location = new Point(390, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(241, 83);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // FrmFindPersone
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 838);
            Controls.Add(button1);
            Controls.Add(panel2);
            Name = "FrmFindPersone";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmFindPersone";
            Activated += FrmFindPersone_Activated;
            Load += FrmFindPersone_Load;
            panel2.ResumeLayout(false);
            tcUserInfo.ResumeLayout(false);
            tpPersonalInfo.ResumeLayout(false);
            tpLoginInfo.ResumeLayout(false);
            tpLoginInfo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel panel1;
        private Label lblTitle;
        private TabControl tcUserInfo;
        private TabPage tpPersonalInfo;
        private TabPage tpLoginInfo;
        private Controlles.PepoleWithFillter ctrlPersonCardWithFilter1;
        private ErrorProvider errorProvider1;
        private Label label1;
        private Button btnPersonInfoNext;
        private Button button1;
        private TextBox txtUserName;
        private RadioButton chkIsActive;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnSave;
        private Button btClose;
        private Label lblUserID;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private PictureBox pictureBox1;
    }
}


