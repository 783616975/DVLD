namespace DVLD.People
{
    partial class ShowInfoPerson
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
            ctrlPersonCard1 = new DVLD.People.Controlles.ctrlPersonCard();
            button1 = new Button();
            SuspendLayout();
            // 
            // ctrlPersonCard1
            // 
            ctrlPersonCard1.BackColor = Color.Navy;
            ctrlPersonCard1.Location = new Point(-7, 1);
            ctrlPersonCard1.MaximumSize = new Size(800, 500);
            ctrlPersonCard1.MinimumSize = new Size(350, 400);
            ctrlPersonCard1.Name = "ctrlPersonCard1";
            ctrlPersonCard1.Padding = new Padding(12);
            ctrlPersonCard1.Size = new Size(800, 500);
            ctrlPersonCard1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(641, 452);
            button1.Name = "button1";
            button1.Size = new Size(98, 30);
            button1.TabIndex = 1;
            button1.Text = "close";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ShowInfoPerson
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(749, 505);
            Controls.Add(button1);
            Controls.Add(ctrlPersonCard1);
            Name = "ShowInfoPerson";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShowInfoPerson";
            Load += ShowInfoPerson_Load;
            ResumeLayout(false);
        }

        #endregion

        private Controlles.ctrlPersonCard ctrlPersonCard1;
        private Button button1;
    }
}