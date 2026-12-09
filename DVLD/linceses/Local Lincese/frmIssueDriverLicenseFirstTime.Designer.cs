namespace DVLD.linceses.Local_Lincese
{
    partial class frmIssueDriverLicenseFirstTime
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
            ctrlDrivingLicenseApplicationInfo1 = new DVLD.Applications.Local_Driver_Licenses.ctrlDrivingLicenseApplicationInf();
            pictureBox1 = new PictureBox();
            btnIssueLicense = new Button();
            txtNotes = new TextBox();
            btnClose = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInfo1
            // 
            ctrlDrivingLicenseApplicationInfo1.Location = new Point(53, 126);
            ctrlDrivingLicenseApplicationInfo1.Name = "ctrlDrivingLicenseApplicationInfo1";
            ctrlDrivingLicenseApplicationInfo1.Size = new Size(1039, 525);
            ctrlDrivingLicenseApplicationInfo1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.IssueDrivingLicense_322;
            pictureBox1.Location = new Point(174, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(264, 94);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnIssueLicense
            // 
            btnIssueLicense.Location = new Point(735, 794);
            btnIssueLicense.Name = "btnIssueLicense";
            btnIssueLicense.Size = new Size(303, 30);
            btnIssueLicense.TabIndex = 3;
            btnIssueLicense.Text = "Issue License";
            btnIssueLicense.UseVisualStyleBackColor = true;
            btnIssueLicense.Click += btnIssueLicense_Click;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(298, 695);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(695, 93);
            txtNotes.TabIndex = 4;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(259, 794);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(303, 30);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close ";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(174, 725);
            label2.Name = "label2";
            label2.Size = new Size(66, 21);
            label2.TabIndex = 6;
            label2.Text = "Notes   :";
            label2.Click += label2_Click;
            // 
            // frmIssueDriverLicenseFirstTime
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1198, 853);
            Controls.Add(label2);
            Controls.Add(btnClose);
            Controls.Add(txtNotes);
            Controls.Add(btnIssueLicense);
            Controls.Add(pictureBox1);
            Controls.Add(ctrlDrivingLicenseApplicationInfo1);
            Name = "frmIssueDriverLicenseFirstTime";
            Text = "frmIssueDriverLicenseFirstTime";
            Load += frmIssueDriverLicenseFirstTime_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Applications.Local_Driver_Licenses.ctrlDrivingLicenseApplicationInf ctrlDrivingLicenseApplicationInfo1;
        private PictureBox pictureBox1;
        private Button btnIssueLicense;
        private TextBox txtNotes;
        private Button btnClose;
        private Label label2;
    }
}