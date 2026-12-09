namespace DVLD.Application.Application_Type
{
    partial class frmEditApplicationType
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
            components = new System.ComponentModel.Container();
            txtTitle = new TextBox();
            txtFees = new TextBox();
            btnSave = new Button();
            lblApplicationTypeID = new Label();
            errorProvider1 = new ErrorProvider(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(290, 196);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(276, 29);
            txtTitle.TabIndex = 0;
            txtTitle.Validating += txtTitle_Validating;
            // 
            // txtFees
            // 
            txtFees.Location = new Point(290, 259);
            txtFees.Name = "txtFees";
            txtFees.Size = new Size(276, 29);
            txtFees.TabIndex = 1;
            txtFees.Validating += txtFees_Validating;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(538, 340);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(98, 30);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblApplicationTypeID
            // 
            lblApplicationTypeID.AutoSize = true;
            lblApplicationTypeID.Location = new Point(290, 116);
            lblApplicationTypeID.Name = "lblApplicationTypeID";
            lblApplicationTypeID.Size = new Size(45, 21);
            lblApplicationTypeID.TabIndex = 3;
            lblApplicationTypeID.Text = "?????";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(238, 38);
            label1.Name = "label1";
            label1.Padding = new Padding(5);
            label1.Size = new Size(284, 40);
            label1.TabIndex = 4;
            label1.Text = "Update Applications Types";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 116);
            label2.Name = "label2";
            label2.Padding = new Padding(3);
            label2.Size = new Size(156, 27);
            label2.TabIndex = 5;
            label2.Text = "Application Type ID :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 187);
            label3.Name = "label3";
            label3.Padding = new Padding(3);
            label3.Size = new Size(216, 27);
            label3.TabIndex = 6;
            label3.Text = "Application Type Title Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 261);
            label4.Name = "label4";
            label4.Padding = new Padding(3);
            label4.Size = new Size(175, 27);
            label4.TabIndex = 7;
            label4.Text = "Application Type  Fess :";
            // 
            // button1
            // 
            button1.Location = new Point(203, 340);
            button1.Name = "button1";
            button1.Size = new Size(98, 30);
            button1.TabIndex = 8;
            button1.Text = "Close";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frmEditApplicationType
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 452);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblApplicationTypeID);
            Controls.Add(btnSave);
            Controls.Add(txtFees);
            Controls.Add(txtTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(700, 500);
            Name = "frmEditApplicationType";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditApplicationType";
            Load += frmEditApplicationType_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtFees;
        private Button btnSave;
        private Label lblApplicationTypeID;
        private ErrorProvider errorProvider1;
        private Label label2;
        private Label label1;
        private Button button1;
        private Label label4;
        private Label label3;
    }
}