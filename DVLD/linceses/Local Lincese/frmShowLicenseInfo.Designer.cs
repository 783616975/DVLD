namespace DVLD.linceses.Local_Lincese
{
    partial class frmShowLicenseInfo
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
            pbTestTypeImage = new PictureBox();
            lblTitle = new Label();
            ctrlDriverLicenseInfo1 = new DVLD.linceses.Local_Lincese.Controlles.ctrlDriverLicenseInfo();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).BeginInit();
            SuspendLayout();
            // 
            // pbTestTypeImage
            // 
            pbTestTypeImage.Image = Properties.Resources.LicenseView_4001;
            pbTestTypeImage.Location = new Point(289, 3);
            pbTestTypeImage.Name = "pbTestTypeImage";
            pbTestTypeImage.Size = new Size(163, 89);
            pbTestTypeImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbTestTypeImage.TabIndex = 0;
            pbTestTypeImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(482, 43);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(382, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "LOCAL DRIVER LINNCESE INFORAMATION";
            // 
            // ctrlDriverLicenseInfo1
            // 
            ctrlDriverLicenseInfo1.Location = new Point(12, 107);
            ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            ctrlDriverLicenseInfo1.Size = new Size(878, 460);
            ctrlDriverLicenseInfo1.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.MenuHighlight;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Location = new Point(473, 581);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(317, 39);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close ";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // frmShowLicenseInfo
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(953, 632);
            Controls.Add(btnClose);
            Controls.Add(ctrlDriverLicenseInfo1);
            Controls.Add(lblTitle);
            Controls.Add(pbTestTypeImage);
            Name = "frmShowLicenseInfo";
            Text = "Show License Info";
            Load += frmShowLicenseInfo_Load;
            ((System.ComponentModel.ISupportInitialize)pbTestTypeImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbTestTypeImage;
        private Label lblTitle;
        private Controlles.ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private Button btnClose;
    }
}