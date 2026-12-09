namespace DVLD.Test
{
    partial class frmScheduleTest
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
            ctrlScheduleTest1 = new DVLD.Test.controlles.ctrlSecheduleTest();
            button1 = new Button();
            SuspendLayout();
            // 
            // ctrlScheduleTest1
            // 
            ctrlScheduleTest1.Location = new Point(101, 32);
            ctrlScheduleTest1.Name = "ctrlScheduleTest1";
            ctrlScheduleTest1.Size = new Size(738, 574);
            ctrlScheduleTest1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(221, 650);
            button1.Name = "button1";
            button1.Size = new Size(354, 30);
            button1.TabIndex = 1;
            button1.Text = "Close";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmScheduleTest
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 733);
            Controls.Add(button1);
            Controls.Add(ctrlScheduleTest1);
            Name = "frmScheduleTest";
            Text = "frmScheduleTest";
            Load += frmScheduleTest_Load;
            ResumeLayout(false);
        }

        #endregion

        private controlles.ctrlSecheduleTest ctrlScheduleTest1;
        private Button button1;
    }
}