namespace DVLD.User.controlles
{
    partial class UserControl1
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
            linkLabel1 = new LinkLabel();
            label1 = new Label();
            panel2 = new Panel();
            lblIsActive = new Label();
            lblUserName = new Label();
            lbUserID = new Label();
            label12 = new Label();
            label13 = new Label();
            lblUserID = new Label();
            ctrlPersonCard1 = new DVLD.People.Controlles.ctrlPersonCard();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(linkLabel1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.Black;
            panel1.Location = new Point(0, 0);
            panel1.MaximumSize = new Size(0, 50);
            panel1.Name = "panel1";
            panel1.Size = new Size(733, 50);
            panel1.TabIndex = 0;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.WhiteSmoke;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(541, 10);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(158, 25);
            linkLabel1.TabIndex = 1;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Edit Inforamation";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 10);
            label1.Name = "label1";
            label1.Size = new Size(164, 25);
            label1.TabIndex = 0;
            label1.Text = "User Inforamation";
            // 
            // panel2
            // 
            panel2.Controls.Add(lblIsActive);
            panel2.Controls.Add(lblUserName);
            panel2.Controls.Add(lbUserID);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(lblUserID);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 524);
            panel2.MaximumSize = new Size(0, 200);
            panel2.Name = "panel2";
            panel2.Size = new Size(733, 96);
            panel2.TabIndex = 1;
            // 
            // lblIsActive
            // 
            lblIsActive.AutoSize = true;
            lblIsActive.Location = new Point(525, 60);
            lblIsActive.Name = "lblIsActive";
            lblIsActive.Size = new Size(183, 25);
            lblIsActive.TabIndex = 22;
            lblIsActive.Text = "???????????????????";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(241, 60);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(183, 25);
            lblUserName.TabIndex = 21;
            lblUserName.Text = "???????????????????";
            // 
            // lbUserID
            // 
            lbUserID.AutoSize = true;
            lbUserID.Location = new Point(10, 60);
            lbUserID.Name = "lbUserID";
            lbUserID.Size = new Size(183, 25);
            lbUserID.TabIndex = 20;
            lbUserID.Text = "???????????????????";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(286, 22);
            label12.Name = "label12";
            label12.Size = new Size(114, 25);
            label12.TabIndex = 17;
            label12.Text = "User Name :";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(556, 22);
            label13.Name = "label13";
            label13.Size = new Size(114, 25);
            label13.TabIndex = 18;
            label13.Text = "User Status :";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Location = new Point(10, 13);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(132, 25);
            lblUserID.TabIndex = 19;
            lblUserID.Text = "User Namber :";
            // 
            // ctrlPersonCard1
            // 
            ctrlPersonCard1.BackColor = SystemColors.ButtonShadow;
            ctrlPersonCard1.ForeColor = Color.Black;
            ctrlPersonCard1.Location = new Point(10, 56);
            ctrlPersonCard1.MaximumSize = new Size(800, 500);
            ctrlPersonCard1.MinimumSize = new Size(350, 400);
            ctrlPersonCard1.Name = "ctrlPersonCard1";
            ctrlPersonCard1.Padding = new Padding(12);
            ctrlPersonCard1.Size = new Size(720, 462);
            ctrlPersonCard1.TabIndex = 2;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(ctrlPersonCard1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            Margin = new Padding(4);
            MaximumSize = new Size(733, 620);
            MinimumSize = new Size(733, 476);
            Name = "UserControl1";
            Size = new Size(733, 620);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private LinkLabel linkLabel1;
        private Label label1;
        private Panel panel2;
        private Label label12;
        private Label label13;
        private Label lblUserID;
        private Label lblIsActive;
        private Label lblUserName;
        private Label lbUserID;
        private People.Controlles.ctrlPersonCard ctrlPersonCard1;
    }
}
