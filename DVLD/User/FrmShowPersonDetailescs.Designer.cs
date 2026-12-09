namespace DVLD.User
{
    partial class FrmShowPersonDetailescs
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
            userControl11 = new DVLD.User.controlles.UserControl1();
            userControl12 = new DVLD.User.controlles.UserControl1();
            SuspendLayout();
            // 
            // userControl11
            // 
            userControl11.BackColor = SystemColors.ActiveCaptionText;
            userControl11.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userControl11.ForeColor = Color.White;
            userControl11.Location = new Point(0, 0);
            userControl11.Margin = new Padding(4);
            userControl11.MaximumSize = new Size(733, 620);
            userControl11.MinimumSize = new Size(733, 476);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(733, 476);
            userControl11.TabIndex = 0;
            // 
            // userControl12
            // 
            userControl12.BackColor = SystemColors.AppWorkspace;
            userControl12.BorderStyle = BorderStyle.Fixed3D;
            userControl12.Dock = DockStyle.Fill;
            userControl12.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userControl12.ForeColor = Color.White;
            userControl12.Location = new Point(0, 0);
            userControl12.Margin = new Padding(4);
            userControl12.MaximumSize = new Size(733, 620);
            userControl12.MinimumSize = new Size(733, 476);
            userControl12.Name = "userControl12";
            userControl12.Size = new Size(733, 617);
            userControl12.TabIndex = 1;
            userControl12.Load += userControl12_Load;
            // 
            // FrmShowPersonDetailescs
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(728, 617);
            Controls.Add(userControl12);
            Controls.Add(userControl11);
            Name = "FrmShowPersonDetailescs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmShowPersonDetailescs";
            Load += FrmShowPersonDetailescs_Load;
            ResumeLayout(false);
        }

        #endregion

        private controlles.UserControl1 userControl11;
        private controlles.UserControl1 userControl12;
    }
}