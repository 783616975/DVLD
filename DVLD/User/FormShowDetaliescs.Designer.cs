namespace DVLD.User
{
    partial class FormShowDetaliescs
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
            button1 = new Button();
            SuspendLayout();
            // 
            // userControl11
            // 
            userControl11.BackColor = SystemColors.AppWorkspace;
            userControl11.Dock = DockStyle.Fill;
            userControl11.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userControl11.ForeColor = Color.White;
            userControl11.Location = new Point(0, 0);
            userControl11.Margin = new Padding(4);
            userControl11.MaximumSize = new Size(733, 620);
            userControl11.MinimumSize = new Size(733, 476);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(733, 620);
            userControl11.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.Location = new Point(204, 627);
            button1.Name = "button1";
            button1.Size = new Size(246, 43);
            button1.TabIndex = 1;
            button1.Text = "Close";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FormShowDetaliescs
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(737, 670);
            Controls.Add(button1);
            Controls.Add(userControl11);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormShowDetaliescs";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormShowDetaliescs";
            Load += FormShowDetaliescs_Load;
            ResumeLayout(false);
        }

        #endregion

        private controlles.UserControl1 userControl11;
        private Button button1;
    }
}