namespace DVLD.Test.Test_Types
{
    partial class FrmEditeTestTypes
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
            panel1 = new Panel();
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            lblTestTypeID = new Label();
            label4 = new Label();
            txtDescription = new TextBox();
            txtFees = new TextBox();
            txtTitle = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSave = new Button();
            panel2 = new Panel();
            btnClose = new Button();
            errorProvider1 = new ErrorProvider(components);
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 118);
            panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 12.096F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(270, 80);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(152, 30);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Edite The Test ";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox6);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(lblTestTypeID);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDescription);
            groupBox1.Controls.Add(txtFees);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.Location = new Point(0, 118);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 332);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Edite Test Types ";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lblTestTypeID
            // 
            lblTestTypeID.AutoSize = true;
            lblTestTypeID.Location = new Point(331, 25);
            lblTestTypeID.Name = "lblTestTypeID";
            lblTestTypeID.Size = new Size(66, 21);
            lblTestTypeID.TabIndex = 9;
            lblTestTypeID.Text = "????????";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(130, 38);
            label4.Name = "label4";
            label4.Size = new Size(62, 21);
            label4.TabIndex = 8;
            label4.Text = "Test ID :";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(322, 167);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(298, 53);
            txtDescription.TabIndex = 7;
            txtDescription.Validating += txtDescription_Validating;
            // 
            // txtFees
            // 
            txtFees.Location = new Point(322, 120);
            txtFees.Name = "txtFees";
            txtFees.Size = new Size(201, 29);
            txtFees.TabIndex = 6;
            txtFees.Validating += txtFees_Validating;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(322, 71);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(201, 29);
            txtTitle.TabIndex = 5;
            txtTitle.Validating += txtTitle_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(130, 138);
            label3.Name = "label3";
            label3.Size = new Size(84, 21);
            label3.TabIndex = 4;
            label3.Text = "Test Fesss :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(130, 190);
            label2.Name = "label2";
            label2.Size = new Size(126, 21);
            label2.TabIndex = 3;
            label2.Text = "Test Description :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(112, 88);
            label1.Name = "label1";
            label1.Size = new Size(119, 21);
            label1.TabIndex = 2;
            label1.Text = "Test title Name :";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SaddleBrown;
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.Location = new Point(374, 235);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(149, 41);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnClose);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 401);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 49);
            panel2.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Bottom;
            btnClose.Location = new Point(0, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(800, 49);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.TestType_322;
            pictureBox1.Location = new Point(292, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 65);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.TestType_322;
            pictureBox2.Location = new Point(50, 25);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 46);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Test_323;
            pictureBox3.Location = new Point(50, 77);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(56, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_32___24;
            pictureBox4.Location = new Point(50, 124);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(56, 41);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.TestType_322;
            pictureBox5.Location = new Point(50, 174);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(56, 46);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 13;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Save_32;
            pictureBox6.Location = new Point(312, 235);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(56, 41);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 14;
            pictureBox6.TabStop = false;
            // 
            // FrmEditeTestTypes
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmEditeTestTypes";
            Text = "FrmEditeTestTypes";
            Load += FrmEditeTestTypes_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Panel panel2;
        private Button btnSave;
        private Button btnClose;
        private Label lblTitle;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtDescription;
        private TextBox txtFees;
        private TextBox txtTitle;
        private Label lblTestTypeID;
        private Label label4;
        private ErrorProvider errorProvider1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}