namespace DVLD.linceses.International_Licenses
{
    partial class frmShowInternationalLicenseInfo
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
            pbTestTypeImage = new PictureBox();
            lblTitle = new Label();
            button1 = new Button();
            ctrlDriverInternationalLicenseInfo1 = new DVLD.linceses.International_Licenses.Controlle.ctrlDriverInternationalLicenseInfo();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pbTestTypeImage);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(47, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(887, 144);
            panel1.TabIndex = 0;
            // 
            // pbTestTypeImage
            // 
            pbTestTypeImage.Image = Properties.Resources.International_325;
            pbTestTypeImage.Location = new Point(363, 19);
            pbTestTypeImage.Name = "pbTestTypeImage";
            pbTestTypeImage.Size = new Size(162, 65);
            pbTestTypeImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbTestTypeImage.TabIndex = 2;
            pbTestTypeImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(330, 101);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(274, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Show Internalional Lincenses ";
            // 
            // button1
            // 
            button1.Image = Properties.Resources.Close_64;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(419, 743);
            button1.Name = "button1";
            button1.Size = new Size(169, 68);
            button1.TabIndex = 3;
            button1.Text = "Close ";
            button1.TextImageRelation = TextImageRelation.TextBeforeImage;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ctrlDriverInternationalLicenseInfo1
            // 
            ctrlDriverInternationalLicenseInfo1.BackColor = SystemColors.Info;
            ctrlDriverInternationalLicenseInfo1.Font = new Font("Segoe UI Historic", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDriverInternationalLicenseInfo1.Location = new Point(47, 152);
            ctrlDriverInternationalLicenseInfo1.Name = "ctrlDriverInternationalLicenseInfo1";
            ctrlDriverInternationalLicenseInfo1.Size = new Size(887, 566);
            ctrlDriverInternationalLicenseInfo1.TabIndex = 2;
            // 
            // frmShowInternationalLicenseInfo
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(948, 823);
            Controls.Add(button1);
            Controls.Add(ctrlDriverInternationalLicenseInfo1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmShowInternationalLicenseInfo";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmShowInternationalLicenseInfo";
            Load += frmShowInternationalLicenseInfo_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pbTestTypeImage;
        private Label lblTitle;
        private Button button1;
        private Controlle.ctrlDriverInternationalLicenseInfo ctrlDriverInternationalLicenseInfo1;
    }
}