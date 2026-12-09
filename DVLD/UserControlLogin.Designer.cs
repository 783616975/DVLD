namespace DVLD
{
    partial class UserControlLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlLogin));
            panel1 = new Panel();
            radioButton1 = new RadioButton();
            label2 = new Label();
            button1 = new Button();
            txtb_pass = new TextBox();
            txtb_name = new TextBox();
            lab_USer_pasw = new Label();
            lAb = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txtb_pass);
            panel1.Controls.Add(txtb_name);
            panel1.Controls.Add(lab_USer_pasw);
            panel1.Controls.Add(lAb);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Cursor = Cursors.AppStarting;
            panel1.Dock = DockStyle.Fill;
            panel1.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            panel1.ForeColor = Color.Firebrick;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(456, 394);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(191, 285);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(163, 29);
            radioButton1.TabIndex = 8;
            radioButton1.TabStop = true;
            radioButton1.Text = "remember You";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 287);
            label2.Name = "label2";
            label2.Size = new Size(77, 25);
            label2.TabIndex = 7;
            label2.Text = "Keep IT";
            // 
            // button1
            // 
            button1.Location = new Point(176, 340);
            button1.Name = "button1";
            button1.Size = new Size(98, 39);
            button1.TabIndex = 6;
            button1.Text = "login";
            button1.UseVisualStyleBackColor = true;
            // 
            // txtb_pass
            // 
            txtb_pass.Location = new Point(200, 241);
            txtb_pass.Name = "txtb_pass";
            txtb_pass.Size = new Size(165, 33);
            txtb_pass.TabIndex = 5;
            // 
            // txtb_name
            // 
            txtb_name.Location = new Point(200, 194);
            txtb_name.Name = "txtb_name";
            txtb_name.Size = new Size(165, 33);
            txtb_name.TabIndex = 4;
            // 
            // lab_USer_pasw
            // 
            lab_USer_pasw.AutoSize = true;
            lab_USer_pasw.Location = new Point(43, 249);
            lab_USer_pasw.Name = "lab_USer_pasw";
            lab_USer_pasw.Size = new Size(151, 25);
            lab_USer_pasw.TabIndex = 3;
            lab_USer_pasw.Text = "User Password :";
            // 
            // lAb
            // 
            lAb.AutoSize = true;
            lAb.Location = new Point(52, 197);
            lAb.Name = "lAb";
            lAb.Size = new Size(116, 25);
            lAb.TabIndex = 2;
            lAb.Text = "User name :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 138);
            label1.Name = "label1";
            label1.Size = new Size(192, 25);
            label1.TabIndex = 1;
            label1.Text = "LOGIN INTO SYStem";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(118, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(188, 104);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // UserControlLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.None;
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlDark;
            Name = "UserControlLogin";
            Size = new Size(456, 394);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lab_USer_pasw;
        private Label lAb;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox txtb_pass;
        private TextBox txtb_name;
        private RadioButton radioButton1;
        private Label label2;
        private Button button1;
    }
}
