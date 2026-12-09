namespace DVLD.People
{
    partial class frmAddUpdatePeople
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddUpdatePeople));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            lblTitle = new Label();
            lblPersonID = new Label();
            label2 = new Label();
            panel2 = new Panel();
            panel5 = new Panel();
            btnSave = new Button();
            btnClose = new Button();
            panel4 = new Panel();
            pictureBox9 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            txtPhone = new TextBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            panel7 = new Panel();
            llRemoveImage = new LinkLabel();
            llSetImage = new LinkLabel();
            pbPersonImage = new PictureBox();
            panel6 = new Panel();
            txtAddress = new TextBox();
            txtNationalNo = new TextBox();
            txtEmail = new TextBox();
            dtpDateOfBirth = new DateTimePicker();
            cbCountry = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            label6 = new Label();
            panel3 = new Panel();
            txtLastName = new TextBox();
            txtThirdName = new TextBox();
            txtFirstName = new TextBox();
            txtSecondName = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label3 = new Label();
            errorProvider1 = new ErrorProvider(components);
            openFileDialog1 = new OpenFileDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.CausesValidation = false;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblPersonID);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(1200, 130);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Add_Person_72;
            pictureBox1.Location = new Point(418, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 78);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Emoji", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(568, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(3);
            lblTitle.Size = new Size(183, 32);
            lblTitle.TabIndex = 12;
            lblTitle.Text = "Add New Persone";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblPersonID
            // 
            lblPersonID.AutoSize = true;
            lblPersonID.Location = new Point(121, 84);
            lblPersonID.Name = "lblPersonID";
            lblPersonID.Size = new Size(150, 26);
            lblPersonID.TabIndex = 11;
            lblPersonID.Text = "                     N/A";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 84);
            label2.Name = "label2";
            label2.Size = new Size(102, 26);
            label2.TabIndex = 1;
            label2.Text = "Person ID :";
            // 
            // panel2
            // 
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.ForeColor = Color.Blue;
            panel2.Location = new Point(0, 130);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(1200, 406);
            panel2.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Transparent;
            panel5.Controls.Add(btnSave);
            panel5.Controls.Add(btnClose);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(10, 344);
            panel5.Name = "panel5";
            panel5.Size = new Size(1180, 52);
            panel5.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(1057, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(98, 46);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.MenuHighlight;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(78, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(98, 46);
            btnClose.TabIndex = 11;
            btnClose.Text = "close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panel4
            // 
            panel4.AllowDrop = true;
            panel4.Controls.Add(pictureBox9);
            panel4.Controls.Add(pictureBox8);
            panel4.Controls.Add(pictureBox7);
            panel4.Controls.Add(pictureBox6);
            panel4.Controls.Add(pictureBox5);
            panel4.Controls.Add(pictureBox4);
            panel4.Controls.Add(pictureBox3);
            panel4.Controls.Add(pictureBox2);
            panel4.Controls.Add(rbMale);
            panel4.Controls.Add(rbFemale);
            panel4.Controls.Add(txtPhone);
            panel4.Controls.Add(label15);
            panel4.Controls.Add(label14);
            panel4.Controls.Add(label13);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(panel7);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(txtAddress);
            panel4.Controls.Add(txtNationalNo);
            panel4.Controls.Add(txtEmail);
            panel4.Controls.Add(dtpDateOfBirth);
            panel4.Controls.Add(cbCountry);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label6);
            panel4.Dock = DockStyle.Fill;
            panel4.ForeColor = SystemColors.ActiveCaptionText;
            panel4.Location = new Point(10, 110);
            panel4.Margin = new Padding(6);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(10);
            panel4.Size = new Size(1180, 286);
            panel4.TabIndex = 8;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.Phone_32;
            pictureBox9.Location = new Point(122, 170);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(67, 52);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 26;
            pictureBox9.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.Calendar_32;
            pictureBox8.Location = new Point(523, 80);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(71, 40);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 31;
            pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.Phone_32;
            pictureBox7.Location = new Point(521, 136);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(67, 34);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 30;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Country_32;
            pictureBox6.Location = new Point(521, 21);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(67, 42);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 29;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.Number_32;
            pictureBox5.Location = new Point(136, 71);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(67, 42);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 28;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Email_32;
            pictureBox4.Location = new Point(136, 17);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(67, 42);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 27;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(136, 122);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(67, 42);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 26;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(297, 128);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(67, 42);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 25;
            pictureBox2.TabStop = false;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Location = new Point(209, 134);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(74, 30);
            rbMale.TabIndex = 24;
            rbMale.TabStop = true;
            rbMale.Text = "male";
            rbMale.UseVisualStyleBackColor = true;
            rbMale.CheckedChanged += rbMale_CheckedChanged;
            rbMale.Click += rbMale_Click;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(382, 134);
            rbFemale.Name = "rbFemale";
            rbFemale.RightToLeft = RightToLeft.Yes;
            rbFemale.Size = new Size(93, 30);
            rbFemale.TabIndex = 23;
            rbFemale.TabStop = true;
            rbFemale.Text = "Female";
            rbFemale.UseVisualStyleBackColor = true;
            rbFemale.CheckedChanged += rbFemale_CheckedChanged;
            rbFemale.Click += rbFemale_Click_1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(707, 144);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(221, 33);
            txtPhone.TabIndex = 21;
            // 
            // label15
            // 
            label15.AllowDrop = true;
            label15.AutoSize = true;
            label15.Location = new Point(588, 28);
            label15.Name = "label15";
            label15.Size = new Size(98, 26);
            label15.TabIndex = 19;
            label15.Text = "Countery :";
            // 
            // label14
            // 
            label14.AllowDrop = true;
            label14.AutoSize = true;
            label14.Location = new Point(600, 87);
            label14.Name = "label14";
            label14.Size = new Size(86, 26);
            label14.TabIndex = 18;
            label14.Text = "BrithOf  :";
            // 
            // label13
            // 
            label13.AllowDrop = true;
            label13.AutoSize = true;
            label13.Location = new Point(611, 144);
            label13.Name = "label13";
            label13.Size = new Size(75, 26);
            label13.TabIndex = 17;
            label13.Text = "Phone :";
            // 
            // label12
            // 
            label12.AllowDrop = true;
            label12.AutoSize = true;
            label12.Image = (Image)resources.GetObject("label12.Image");
            label12.Location = new Point(408, 136);
            label12.Name = "label12";
            label12.Size = new Size(0, 26);
            label12.TabIndex = 16;
            // 
            // panel7
            // 
            panel7.Controls.Add(llRemoveImage);
            panel7.Controls.Add(llSetImage);
            panel7.Controls.Add(pbPersonImage);
            panel7.Location = new Point(994, 22);
            panel7.Name = "panel7";
            panel7.Size = new Size(183, 206);
            panel7.TabIndex = 15;
            // 
            // llRemoveImage
            // 
            llRemoveImage.AutoSize = true;
            llRemoveImage.Enabled = false;
            llRemoveImage.LinkBehavior = LinkBehavior.HoverUnderline;
            llRemoveImage.Location = new Point(42, 157);
            llRemoveImage.Name = "llRemoveImage";
            llRemoveImage.Size = new Size(136, 26);
            llRemoveImage.TabIndex = 4;
            llRemoveImage.TabStop = true;
            llRemoveImage.Text = "Remove Image";
            llRemoveImage.LinkClicked += llRemoveImage_LinkClicked_1;
            // 
            // llSetImage
            // 
            llSetImage.AutoSize = true;
            llSetImage.Location = new Point(44, 122);
            llSetImage.Name = "llSetImage";
            llSetImage.Size = new Size(134, 26);
            llSetImage.TabIndex = 3;
            llSetImage.TabStop = true;
            llSetImage.Text = "UpLoad Image";
            llSetImage.LinkClicked += llSetImage_LinkClicked_1;
            // 
            // pbPersonImage
            // 
            pbPersonImage.BackColor = Color.White;
            pbPersonImage.Image = (Image)resources.GetObject("pbPersonImage.Image");
            pbPersonImage.Location = new Point(57, 10);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(99, 88);
            pbPersonImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbPersonImage.TabIndex = 2;
            pbPersonImage.TabStop = false;
            // 
            // panel6
            // 
            panel6.Dock = DockStyle.Right;
            panel6.Location = new Point(1170, 10);
            panel6.MaximumSize = new Size(0, 200);
            panel6.Name = "panel6";
            panel6.Size = new Size(0, 200);
            panel6.TabIndex = 14;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(209, 176);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(367, 52);
            txtAddress.TabIndex = 13;
            // 
            // txtNationalNo
            // 
            txtNationalNo.Location = new Point(209, 80);
            txtNationalNo.Name = "txtNationalNo";
            txtNationalNo.Size = new Size(221, 33);
            txtNationalNo.TabIndex = 12;
            txtNationalNo.Validating += txtNationalNo_Validating_1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(209, 21);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(221, 33);
            txtEmail.TabIndex = 11;
            txtEmail.Validating += txtEmail_Validating_1;
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.CalendarForeColor = SystemColors.ControlLightLight;
            dtpDateOfBirth.CustomFormat = "dd/MM/yyyyy";
            dtpDateOfBirth.Format = DateTimePickerFormat.Custom;
            dtpDateOfBirth.Location = new Point(707, 87);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(217, 33);
            dtpDateOfBirth.TabIndex = 8;
            dtpDateOfBirth.UseWaitCursor = true;
            // 
            // cbCountry
            // 
            cbCountry.FormattingEnabled = true;
            cbCountry.Location = new Point(711, 25);
            cbCountry.Name = "cbCountry";
            cbCountry.Size = new Size(217, 34);
            cbCountry.TabIndex = 7;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Location = new Point(13, 87);
            label4.Name = "label4";
            label4.Size = new Size(123, 26);
            label4.TabIndex = 3;
            label4.Text = "Netional No :";
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Location = new Point(21, 131);
            label5.Name = "label5";
            label5.Size = new Size(83, 26);
            label5.TabIndex = 4;
            label5.Text = "Gender :";
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.Location = new Point(23, 186);
            label7.Name = "label7";
            label7.Size = new Size(93, 26);
            label7.TabIndex = 6;
            label7.Text = "Address  :";
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Location = new Point(18, 25);
            label6.Name = "label6";
            label6.Size = new Size(67, 26);
            label6.TabIndex = 5;
            label6.Text = "Email :";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtLastName);
            panel3.Controls.Add(txtThirdName);
            panel3.Controls.Add(txtFirstName);
            panel3.Controls.Add(txtSecondName);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Top;
            panel3.ForeColor = SystemColors.ActiveCaptionText;
            panel3.Location = new Point(10, 10);
            panel3.MaximumSize = new Size(1000, 100);
            panel3.MinimumSize = new Size(600, 100);
            panel3.Name = "panel3";
            panel3.Size = new Size(1000, 100);
            panel3.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(828, 49);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(130, 33);
            txtLastName.TabIndex = 10;
            // 
            // txtThirdName
            // 
            txtThirdName.Location = new Point(643, 49);
            txtThirdName.Name = "txtThirdName";
            txtThirdName.Size = new Size(130, 33);
            txtThirdName.TabIndex = 9;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(273, 49);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(130, 33);
            txtFirstName.TabIndex = 8;
            // 
            // txtSecondName
            // 
            txtSecondName.Location = new Point(458, 49);
            txtSecondName.Name = "txtSecondName";
            txtSecondName.Size = new Size(130, 33);
            txtSecondName.TabIndex = 7;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(839, 16);
            label11.Name = "label11";
            label11.Size = new Size(106, 26);
            label11.TabIndex = 6;
            label11.Text = "last  Name ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(646, 16);
            label10.Name = "label10";
            label10.Size = new Size(132, 26);
            label10.TabIndex = 5;
            label10.Text = "threed  Name ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(453, 16);
            label9.Name = "label9";
            label9.Size = new Size(139, 26);
            label9.TabIndex = 4;
            label9.Text = " Second Name ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(260, 16);
            label8.Name = "label8";
            label8.Size = new Size(109, 26);
            label8.TabIndex = 3;
            label8.Text = " first Name ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(37, 38);
            label3.Name = "label3";
            label3.Size = new Size(139, 26);
            label3.TabIndex = 2;
            label3.Text = "Person  Name :";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmAddUpdatePeople
            // 
            AutoScaleDimensions = new SizeF(11F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(1200, 536);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Emoji", 10.9439993F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            Margin = new Padding(4);
            MaximumSize = new Size(1218, 731);
            MinimumSize = new Size(974, 48);
            Name = "frmAddUpdatePeople";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAddUpdatePeople";
            Load += frmAddUpdatePeople_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Label label3;
        private Panel panel3;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private TextBox txtLastName;
        private TextBox txtThirdName;
        private TextBox txtFirstName;
        private TextBox txtSecondName;
        private Panel panel5;
        private Button btnSave;
        private Button btnClose;
        private Panel panel4;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Panel panel7;
        private LinkLabel llSetImage;
        private PictureBox pbPersonImage;
        private Panel panel6;
        private TextBox txtAddress;
        private TextBox txtNationalNo;
        private TextBox txtEmail;
        private DateTimePicker dtpDateOfBirth;
        private ComboBox cbCountry;
        private Label label4;
        private Label label5;
        private Label label7;
        private Label label6;
        private TextBox txtPhone;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private RadioButton rbMale;
        private RadioButton rbFemale;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox9;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private Label lblPersonID;
        private LinkLabel llRemoveImage;
        private Label lblTitle;
        private ErrorProvider errorProvider1;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox1;
    }
}