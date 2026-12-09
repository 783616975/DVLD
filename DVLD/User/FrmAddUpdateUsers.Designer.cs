namespace DVLD.User
{
    partial class FrmAddUpdateUsers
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
            ctrlPersonCardWithFilter1 = new DVLD.People.Controlles.PepoleWithFillter();
            tpLoginInfo = new TabControl();
            tpPersonalInfo = new TabPage();
            btnPersonInfoNext = new Button();
            tabPage2 = new TabPage();
            button2 = new Button();
            btnSave = new Button();
            chkIsActive = new RadioButton();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            lblUserID = new Label();
            label1 = new Label();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtUserName = new TextBox();
            lblTitle = new Label();
            pictureBox6 = new PictureBox();
            errorProvider1 = new ErrorProvider(components);
            tpLoginInfo.SuspendLayout();
            tpPersonalInfo.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // ctrlPersonCardWithFilter1
            // 
            ctrlPersonCardWithFilter1.BackColor = Color.Transparent;
            ctrlPersonCardWithFilter1.ForeColor = Color.White;
            ctrlPersonCardWithFilter1.Location = new Point(6, 16);
            ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            ctrlPersonCardWithFilter1.Size = new Size(778, 611);
            ctrlPersonCardWithFilter1.TabIndex = 0;
            // 
            // tpLoginInfo
            // 
            tpLoginInfo.Controls.Add(tpPersonalInfo);
            tpLoginInfo.Controls.Add(tabPage2);
            tpLoginInfo.Location = new Point(26, 83);
            tpLoginInfo.Name = "tpLoginInfo";
            tpLoginInfo.SelectedIndex = 0;
            tpLoginInfo.Size = new Size(837, 657);
            tpLoginInfo.TabIndex = 1;
            // 
            // tpPersonalInfo
            // 
            tpPersonalInfo.Controls.Add(btnPersonInfoNext);
            tpPersonalInfo.Controls.Add(ctrlPersonCardWithFilter1);
            tpPersonalInfo.Location = new Point(4, 30);
            tpPersonalInfo.Name = "tcUserInfo";
            tpPersonalInfo.Padding = new Padding(3);
            tpPersonalInfo.Size = new Size(829, 623);
            tpPersonalInfo.TabIndex = 0;
            tpPersonalInfo.Text = "tabPage1";
            tpPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // btnPersonInfoNext
            // 
            btnPersonInfoNext.BackColor = Color.Brown;
            btnPersonInfoNext.Location = new Point(485, 539);
            btnPersonInfoNext.Name = "btnPersonInfoNext";
            btnPersonInfoNext.Size = new Size(215, 55);
            btnPersonInfoNext.TabIndex = 2;
            btnPersonInfoNext.Text = "PersonInfo Next";
            btnPersonInfoNext.UseVisualStyleBackColor = false;
            btnPersonInfoNext.Click += btnPersonInfoNext_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(btnSave);
            tabPage2.Controls.Add(chkIsActive);
            tabPage2.Controls.Add(pictureBox5);
            tabPage2.Controls.Add(pictureBox4);
            tabPage2.Controls.Add(pictureBox3);
            tabPage2.Controls.Add(pictureBox2);
            tabPage2.Controls.Add(pictureBox1);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(lblUserID);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(txtPassword);
            tabPage2.Controls.Add(txtConfirmPassword);
            tabPage2.Controls.Add(txtUserName);
            tabPage2.Location = new Point(4, 30);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(829, 623);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(187, 425);
            button2.Name = "button2";
            button2.Size = new Size(199, 30);
            button2.TabIndex = 17;
            button2.Text = "Close ";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(428, 425);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(199, 30);
            btnSave.TabIndex = 16;
            btnSave.Text = "Save ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(277, 339);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(94, 25);
            chkIsActive.TabIndex = 15;
            chkIsActive.TabStop = true;
            chkIsActive.Text = "IS Active ";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.Question_32;
            pictureBox5.Location = new Point(172, 313);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(68, 51);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 14;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Number_3210;
            pictureBox4.Location = new Point(172, 243);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(68, 51);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 13;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Password_321;
            pictureBox3.Location = new Point(172, 181);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(68, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 12;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.User_32__25;
            pictureBox2.Location = new Point(172, 116);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(68, 51);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Number_3210;
            pictureBox1.Location = new Point(173, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(68, 51);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(246, 137);
            label6.Name = "label6";
            label6.Size = new Size(95, 21);
            label6.TabIndex = 9;
            label6.Text = "UserName  :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(246, 189);
            label5.Name = "label5";
            label5.Size = new Size(119, 21);
            label5.TabIndex = 8;
            label5.Text = "User Password :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(246, 251);
            label3.Name = "label3";
            label3.Size = new Size(140, 21);
            label3.TabIndex = 6;
            label3.Text = "ConfirmPassword :";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Location = new Point(408, 66);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(45, 21);
            lblUserID.TabIndex = 5;
            lblUserID.Text = "?????";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(259, 66);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 4;
            label1.Text = "User ID :";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(392, 186);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(185, 29);
            txtPassword.TabIndex = 3;
            txtPassword.Validating += txtPassword_Validating;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(392, 248);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(185, 29);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.Validating += txtConfirmPassword_Validating;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(392, 137);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(185, 29);
            txtUserName.TabIndex = 0;
            txtUserName.Validating += txtUserName_Validating;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(392, 32);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(161, 30);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Add New  User ";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Add_New_User_721;
            pictureBox6.Location = new Point(259, 12);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(98, 67);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 3;
            pictureBox6.TabStop = false;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmAddUpdateUsers
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(875, 766);
            Controls.Add(pictureBox6);
            Controls.Add(lblTitle);
            Controls.Add(tpLoginInfo);
            Name = "FrmAddUpdateUsers";
            Text = "FrmAddUpdateUsers";
            Activated += FrmAddUpdateUsers_Activated;
            Load += FrmAddUpdateUsers_Load;
            tpLoginInfo.ResumeLayout(false);
            tpPersonalInfo.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private People.Controlles.PepoleWithFillter ctrlPersonCardWithFilter1;
        private TabControl tpLoginInfo;
        private TabPage tpPersonalInfo;
        private TabPage tabPage2;
        private Button btnPersonInfoNext;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label lblUserID;
        private Label label1;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtUserName;
        private Label lblTitle;
        private RadioButton chkIsActive;
        private Button button2;
        private Button btnSave;
        private PictureBox pictureBox6;
        private ErrorProvider errorProvider1;
    }
}