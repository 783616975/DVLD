namespace DVLD.People.Controlles
{
    partial class ctrlPersonCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlPersonCard));
            tlpMain = new TableLayoutPanel();
            panel4 = new Panel();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox8 = new PictureBox();
            label10 = new Label();
            label8 = new Label();
            lblDateOfBirth = new Label();
            lblCountry = new Label();
            lblAddress = new Label();
            label3 = new Label();
            pnlHeader = new Panel();
            pictureBox7 = new PictureBox();
            pictureBox1 = new PictureBox();
            lnkEidetPersonInfo = new LinkLabel();
            lblTitil = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            lblGendor = new Label();
            pbPersonImage = new PictureBox();
            label1 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel2 = new Panel();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            lblPhone = new Label();
            lblEmail = new Label();
            label7 = new Label();
            label9 = new Label();
            lblFullName = new Label();
            lblNationalNo = new Label();
            label5 = new Label();
            label6 = new Label();
            label4 = new Label();
            label2 = new Label();
            lblPersonID = new Label();
            tlpMain.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(panel4, 0, 2);
            tlpMain.Controls.Add(pnlHeader, 0, 0);
            tlpMain.Controls.Add(tableLayoutPanel1, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ForeColor = Color.White;
            tlpMain.Location = new Point(12, 12);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(10);
            tlpMain.RowCount = 3;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 15.17972F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 59.7385864F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 25.08169F));
            tlpMain.Size = new Size(776, 450);
            tlpMain.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(pictureBox10);
            panel4.Controls.Add(pictureBox9);
            panel4.Controls.Add(pictureBox8);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(lblDateOfBirth);
            panel4.Controls.Add(lblCountry);
            panel4.Controls.Add(lblAddress);
            panel4.Controls.Add(label3);
            panel4.Dock = DockStyle.Fill;
            panel4.Font = new Font("Segoe UI Semibold", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel4.Location = new Point(13, 334);
            panel4.Name = "panel4";
            panel4.Size = new Size(750, 103);
            panel4.TabIndex = 2;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = Properties.Resources.Address_321;
            pictureBox10.Location = new Point(0, 5);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(62, 37);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 15;
            pictureBox10.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.Country_323;
            pictureBox9.Location = new Point(2, 48);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(60, 47);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 14;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox9_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.Calendar_321;
            pictureBox8.Location = new Point(386, 31);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(68, 47);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 13;
            pictureBox8.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(460, 42);
            label10.Name = "label10";
            label10.Size = new Size(110, 23);
            label10.TabIndex = 12;
            label10.Text = "DateOfBirth :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(76, 55);
            label8.Name = "label8";
            label8.Size = new Size(96, 23);
            label8.TabIndex = 11;
            label8.Text = "Countery  :";
            // 
            // lblDateOfBirth
            // 
            lblDateOfBirth.AutoSize = true;
            lblDateOfBirth.Location = new Point(577, 42);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Size = new Size(170, 23);
            lblDateOfBirth.TabIndex = 10;
            lblDateOfBirth.Text = "????????????????????";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(172, 55);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(170, 23);
            lblCountry.TabIndex = 9;
            lblCountry.Text = "????????????????????";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(172, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(170, 23);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "????????????????????";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 4);
            label3.Name = "label3";
            label3.Size = new Size(84, 23);
            label3.TabIndex = 0;
            label3.Text = "Address  :";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pictureBox7);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Controls.Add(lnkEidetPersonInfo);
            pnlHeader.Controls.Add(lblTitil);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(13, 13);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(750, 59);
            pnlHeader.TabIndex = 0;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.PersonDetails_325;
            pictureBox7.Location = new Point(3, 12);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(68, 47);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 15;
            pictureBox7.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.edit_324;
            pictureBox1.Location = new Point(426, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(68, 47);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lnkEidetPersonInfo
            // 
            lnkEidetPersonInfo.AutoSize = true;
            lnkEidetPersonInfo.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lnkEidetPersonInfo.LinkColor = Color.White;
            lnkEidetPersonInfo.Location = new Point(489, 19);
            lnkEidetPersonInfo.Name = "lnkEidetPersonInfo";
            lnkEidetPersonInfo.Padding = new Padding(3);
            lnkEidetPersonInfo.Size = new Size(231, 31);
            lnkEidetPersonInfo.TabIndex = 1;
            lnkEidetPersonInfo.TabStop = true;
            lnkEidetPersonInfo.Text = "Edit Person Inforamation";
            lnkEidetPersonInfo.TextAlign = ContentAlignment.MiddleCenter;
            lnkEidetPersonInfo.VisitedLinkColor = Color.Red;
            lnkEidetPersonInfo.LinkClicked += lnkEidetPersonInfo_LinkClicked;
            // 
            // lblTitil
            // 
            lblTitil.AutoSize = true;
            lblTitil.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitil.Location = new Point(77, 18);
            lblTitil.Name = "lblTitil";
            lblTitil.Size = new Size(204, 30);
            lblTitil.TabIndex = 0;
            lblTitil.Text = "Person Inforamtion";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Font = new Font("Segoe UI Semibold", 9.792F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tableLayoutPanel1.Location = new Point(10, 75);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(756, 256);
            tableLayoutPanel1.TabIndex = 1;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblGendor);
            panel1.Controls.Add(pbPersonImage);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(532, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(221, 250);
            panel1.TabIndex = 2;
            // 
            // lblGendor
            // 
            lblGendor.AutoSize = true;
            lblGendor.BackColor = Color.Red;
            lblGendor.BorderStyle = BorderStyle.Fixed3D;
            lblGendor.FlatStyle = FlatStyle.Popup;
            lblGendor.ImageAlign = ContentAlignment.TopLeft;
            lblGendor.Location = new Point(79, 212);
            lblGendor.Margin = new Padding(0);
            lblGendor.Name = "lblGendor";
            lblGendor.Size = new Size(52, 25);
            lblGendor.TabIndex = 5;
            lblGendor.Text = "MAN";
            lblGendor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = (Image)resources.GetObject("pbPersonImage.Image");
            pbPersonImage.Location = new Point(44, 69);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(137, 104);
            pbPersonImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbPersonImage.TabIndex = 4;
            pbPersonImage.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 26);
            label1.Name = "label1";
            label1.Size = new Size(58, 23);
            label1.TabIndex = 3;
            label1.Text = "Image";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67.96117F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(panel2, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(523, 250);
            tableLayoutPanel2.TabIndex = 3;
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(lblPhone);
            panel2.Controls.Add(lblEmail);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(lblFullName);
            panel2.Controls.Add(lblNationalNo);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblPersonID);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(517, 224);
            panel2.TabIndex = 2;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Number_3210;
            pictureBox6.Location = new Point(3, 3);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(68, 43);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 14;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.PersonDetails_326;
            pictureBox5.Location = new Point(3, 52);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(64, 37);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 13;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Country_322;
            pictureBox4.Location = new Point(3, 97);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(68, 47);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.Email_322;
            pictureBox3.Location = new Point(0, 145);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(68, 40);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Phone_321;
            pictureBox2.Location = new Point(0, 191);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(67, 33);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(231, 195);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(58, 23);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "??????";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(207, 150);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(130, 23);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "???????????????";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(71, 195);
            label7.Name = "label7";
            label7.Size = new Size(119, 23);
            label7.TabIndex = 5;
            label7.Text = "PersonPhone :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(217, 115);
            label9.Name = "label9";
            label9.Size = new Size(122, 23);
            label9.TabIndex = 9;
            label9.Text = "??????????????";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(207, 66);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(186, 23);
            lblFullName.TabIndex = 8;
            lblFullName.Text = "??????????????????????";
            // 
            // lblNationalNo
            // 
            lblNationalNo.AutoSize = true;
            lblNationalNo.Location = new Point(71, 234);
            lblNationalNo.Name = "lblNationalNo";
            lblNationalNo.Size = new Size(170, 23);
            lblNationalNo.TabIndex = 7;
            lblNationalNo.Text = "????????????????????";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(71, 150);
            label5.Name = "label5";
            label5.Size = new Size(111, 23);
            label5.TabIndex = 3;
            label5.Text = "PersonEmail :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(71, 115);
            label6.Name = "label6";
            label6.Size = new Size(112, 23);
            label6.TabIndex = 4;
            label6.Text = "NationalNo  :";
            label6.Click += label6_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 66);
            label4.Name = "label4";
            label4.Size = new Size(92, 23);
            label4.TabIndex = 2;
            label4.Text = "FullName :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 23);
            label2.Name = "label2";
            label2.Size = new Size(92, 23);
            label2.TabIndex = 0;
            label2.Text = "PersonID  :";
            // 
            // lblPersonID
            // 
            lblPersonID.AutoSize = true;
            lblPersonID.Location = new Point(217, 23);
            lblPersonID.Name = "lblPersonID";
            lblPersonID.Size = new Size(138, 23);
            lblPersonID.TabIndex = 1;
            lblPersonID.Text = "????????????????";
            // 
            // ctrlPersonCard
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            Controls.Add(tlpMain);
            MaximumSize = new Size(800, 500);
            MinimumSize = new Size(350, 400);
            Name = "ctrlPersonCard";
            Padding = new Padding(12);
            Size = new Size(800, 474);
            tlpMain.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlHeader;
        private Label lblTitil;
        private LinkLabel lnkEidetPersonInfo;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label label1;
        private PictureBox pbPersonImage;
        private Label lblGendor;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel2;
        private Label label2;
        private Label lblPersonID;
        private Label lblNationalNo;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label lblFullName;
        private Label lblEmail;
        private Label lblPhone;
        private Panel panel4;
        private Label label3;
        private Label label10;
        private Label label8;
        private Label lblDateOfBirth;
        private Label lblCountry;
        private Label lblAddress;
        private Label label9;
        private PictureBox pictureBox1;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox10;
        private PictureBox pictureBox9;
        private PictureBox pictureBox8;
    }
}
