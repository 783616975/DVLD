namespace DVLD.Test
{
    partial class frmTakeTest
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
            ctrlSecheduledTest1 = new DVLD.Test.controlles.ctrlSecheduledTest();
            rbPass = new RadioButton();
            rbFail = new RadioButton();
            label1 = new Label();
            txtNotes = new TextBox();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            lblUserMessage = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // ctrlSecheduledTest1
            // 
            ctrlSecheduledTest1.Location = new Point(61, 12);
            ctrlSecheduledTest1.Name = "ctrlSecheduledTest1";
            ctrlSecheduledTest1.Size = new Size(621, 404);
            ctrlSecheduledTest1.TabIndex = 0;
            ctrlSecheduledTest1.Load += ctrlSecheduledTest1_Load;
            // 
            // rbPass
            // 
            rbPass.AutoSize = true;
            rbPass.Location = new Point(243, 32);
            rbPass.Name = "rbPass";
            rbPass.Size = new Size(61, 25);
            rbPass.TabIndex = 1;
            rbPass.TabStop = true;
            rbPass.Text = "Pass";
            rbPass.UseVisualStyleBackColor = true;
            // 
            // rbFail
            // 
            rbFail.AutoSize = true;
            rbFail.Location = new Point(359, 34);
            rbFail.Name = "rbFail";
            rbFail.Size = new Size(54, 25);
            rbFail.TabIndex = 2;
            rbFail.TabStop = true;
            rbFail.Text = "Fail";
            rbFail.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(135, 121);
            label1.Name = "label1";
            label1.Size = new Size(58, 21);
            label1.TabIndex = 3;
            label1.Text = "Notes :";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(199, 94);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(365, 65);
            txtNotes.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Test_321;
            pictureBox1.Location = new Point(35, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(101, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblUserMessage);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(rbFail);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(rbPass);
            panel1.Controls.Add(txtNotes);
            panel1.Location = new Point(61, 422);
            panel1.Name = "panel1";
            panel1.Size = new Size(621, 191);
            panel1.TabIndex = 6;
            // 
            // lblUserMessage
            // 
            lblUserMessage.AutoSize = true;
            lblUserMessage.ForeColor = Color.Crimson;
            lblUserMessage.Location = new Point(304, 177);
            lblUserMessage.Name = "lblUserMessage";
            lblUserMessage.Size = new Size(0, 21);
            lblUserMessage.TabIndex = 8;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Notes_32;
            pictureBox2.Location = new Point(35, 94);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(101, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 34);
            label2.Name = "label2";
            label2.Size = new Size(65, 21);
            label2.TabIndex = 6;
            label2.Text = "Resulte ";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(590, 634);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 30);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(319, 634);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(165, 30);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmTakeTest
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 676);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(panel1);
            Controls.Add(ctrlSecheduledTest1);
            Name = "frmTakeTest";
            Text = "frmTakeTest";
            Load += frmTakeTest_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private controlles.ctrlSecheduledTest ctrlSecheduledTest1;
        private RadioButton rbPass;
        private RadioButton rbFail;
        private Label label1;
        private TextBox txtNotes;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label2;
        private PictureBox pictureBox2;
        private Label lblUserMessage;
        private Button btnSave;
        private Button btnClose;
    }
}