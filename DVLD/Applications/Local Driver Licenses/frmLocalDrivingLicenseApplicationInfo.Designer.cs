namespace DVLD.Applications.Local_Driver_Licenses
{
    partial class frmLocalDrivingLicenseApplicationInfo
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
            ctrlDrivingLicenseApplicationInf1 = new ctrlDrivingLicenseApplicationInf();
            button2 = new Button();
            SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInf1
            // 
            ctrlDrivingLicenseApplicationInf1.Dock = DockStyle.Fill;
            ctrlDrivingLicenseApplicationInf1.Location = new Point(0, 0);
            ctrlDrivingLicenseApplicationInf1.Name = "ctrlDrivingLicenseApplicationInf1";
            ctrlDrivingLicenseApplicationInf1.Size = new Size(1184, 529);
            ctrlDrivingLicenseApplicationInf1.TabIndex = 0;
            ctrlDrivingLicenseApplicationInf1.Load += ctrlDrivingLicenseApplicationInf1_Load;
            // 
            // button2
            // 
            button2.Location = new Point(482, 472);
            button2.Name = "button2";
            button2.Size = new Size(381, 45);
            button2.TabIndex = 2;
            button2.Text = "close";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // frmLocalDrivingLicenseApplicationInfo
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 529);
            Controls.Add(button2);
            Controls.Add(ctrlDrivingLicenseApplicationInf1);
            Name = "frmLocalDrivingLicenseApplicationInfo";
            Text = "frmLocalDrivingLicenseApplicationInfo";
            ResumeLayout(false);
        }

        #endregion

        private ctrlDrivingLicenseApplicationInf ctrlDrivingLicenseApplicationInf1;
        private Button button2;
    }
}