namespace DVLD.User
{
    partial class FrmConfirmPassword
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
            userControl11 = new DVLD.User.controlles.UserControl1();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtConfirmPassword = new TextBox();
            txtNewPassword = new TextBox();
            txtCurrentPassword = new TextBox();
            btnClose = new Button();
            btnSave = new Button();
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // userControl11
            // 
            userControl11.AutoValidate = AutoValidate.EnableAllowFocusChange;
            userControl11.BackColor = SystemColors.ButtonHighlight;
            userControl11.Dock = DockStyle.Top;
            userControl11.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userControl11.ForeColor = SystemColors.WindowText;
            userControl11.Location = new Point(0, 0);
            userControl11.Margin = new Padding(4);
            userControl11.MaximumSize = new Size(733, 620);
            userControl11.MinimumSize = new Size(733, 476);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(733, 620);
            userControl11.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtConfirmPassword);
            groupBox1.Controls.Add(txtNewPassword);
            groupBox1.Controls.Add(txtCurrentPassword);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(83, 623);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(470, 177);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Confirm Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.WindowText;
            label3.Location = new Point(0, 125);
            label3.Name = "label3";
            label3.Padding = new Padding(3);
            label3.Size = new Size(143, 27);
            label3.TabIndex = 5;
            label3.Text = "Confirm Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.WindowText;
            label2.Location = new Point(12, 75);
            label2.Name = "label2";
            label2.Padding = new Padding(3);
            label2.Size = new Size(115, 27);
            label2.TabIndex = 4;
            label2.Text = "new Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.WindowText;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(139, 27);
            label1.TabIndex = 3;
            label1.Text = "Current Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(165, 125);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(181, 29);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.Validating += txtConfirmPassword_Validating;
            txtConfirmPassword.Validated += txtConfirmPassword_Validated;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(165, 75);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(181, 29);
            txtNewPassword.TabIndex = 1;
            txtNewPassword.Validating += txtNewPassword_Validating;
            txtNewPassword.Validated += txtNewPassword_Validated;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.Location = new Point(175, 25);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(181, 29);
            txtCurrentPassword.TabIndex = 0;
            txtCurrentPassword.Validating += txtCurrentPasswprd_Validating;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.MenuHighlight;
            btnClose.Location = new Point(417, 805);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(98, 47);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.Location = new Point(112, 805);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(98, 46);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmConfirmPassword
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(737, 849);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(groupBox1);
            Controls.Add(userControl11);
            ForeColor = Color.Crimson;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FrmConfirmPassword";
            Text = "FrmConfirmPassword";
            Load += FrmConfirmPassword_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private controlles.UserControl1 userControl11;
        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtConfirmPassword;
        private TextBox txtNewPassword;
        private TextBox txtCurrentPassword;
        private ErrorProvider errorProvider1;
        private Button btnClose;
        private Button btnSave;
    }
}