namespace DVLD.linceses.Local_Lincese
{
    partial class frmShowPersonLicenseHistory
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
            ctrlPersonCardWithFilter1 = new DVLD.People.Controlles.PepoleWithFillter();
            pbPersonImage = new PictureBox();
            lblTitle = new Label();
            button1 = new Button();
            ctrlDriverLicenses1 = new DVLD.linceses.controlles.ctrlDriverLicenses();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            SuspendLayout();
            // 
            // ctrlPersonCardWithFilter1
            // 
            ctrlPersonCardWithFilter1.BackColor = Color.Navy;
            ctrlPersonCardWithFilter1.ForeColor = Color.White;
            ctrlPersonCardWithFilter1.Location = new Point(315, 12);
            ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            ctrlPersonCardWithFilter1.Size = new Size(794, 556);
            ctrlPersonCardWithFilter1.TabIndex = 0;
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = Properties.Resources.PersonLicenseHistory_5122;
            pbPersonImage.Location = new Point(51, 135);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(192, 354);
            pbPersonImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPersonImage.TabIndex = 1;
            pbPersonImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(23, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(177, 30);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "History Linceses ";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.MenuHighlight;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(823, 908);
            button1.Name = "button1";
            button1.Size = new Size(286, 37);
            button1.TabIndex = 3;
            button1.Text = "Close ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // ctrlDriverLicenses1
            // 
            ctrlDriverLicenses1.Location = new Point(12, 544);
            ctrlDriverLicenses1.Name = "ctrlDriverLicenses1";
            ctrlDriverLicenses1.Size = new Size(974, 359);
            ctrlDriverLicenses1.TabIndex = 4;
            ctrlDriverLicenses1.Load += ctrlDriverLicenses1_Load;
            // 
            // frmShowPersonLicenseHistory
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(1121, 957);
            Controls.Add(ctrlDriverLicenses1);
            Controls.Add(button1);
            Controls.Add(lblTitle);
            Controls.Add(pbPersonImage);
            Controls.Add(ctrlPersonCardWithFilter1);
            Name = "frmShowPersonLicenseHistory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Show Person License History";
            Load += frmShowPersonLicenseHistory_Load;
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private People.Controlles.PepoleWithFillter ctrlPersonCardWithFilter1;
        private PictureBox pbPersonImage;
        private Label lblTitle;
        private Button button1;
        private controlles.ctrlDriverLicenses ctrlDriverLicenses1;
    }
}