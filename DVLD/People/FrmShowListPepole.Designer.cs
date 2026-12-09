namespace DVLD.People
{
    partial class FrmShowListPepole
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            btnAdd = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtFilterValue = new TextBox();
            cbFilterBy = new ComboBox();
            label3 = new Label();
            panel2 = new Panel();
            lblRecordsCount = new Label();
            label2 = new Label();
            btnClose = new Button();
            dgvPeople = new DataGridView();
            cmsPeople = new ContextMenuStrip(components);
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            sendEmailToolStripMenuItem = new ToolStripMenuItem();
            sendPhoneToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            addNewtoolStripMenuItem = new ToolStripMenuItem();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).BeginInit();
            cmsPeople.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtFilterValue);
            panel1.Controls.Add(cbFilterBy);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1160, 194);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.MenuHighlight;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Location = new Point(1013, 156);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(147, 35);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add New";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Manage_People1;
            pictureBox1.Location = new Point(541, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 69);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(518, 96);
            label1.Name = "label1";
            label1.Padding = new Padding(5);
            label1.Size = new Size(171, 40);
            label1.TabIndex = 0;
            label1.Text = "Mange Pepople";
            // 
            // txtFilterValue
            // 
            txtFilterValue.BackColor = Color.GhostWhite;
            txtFilterValue.ForeColor = Color.Black;
            txtFilterValue.Location = new Point(404, 156);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(234, 29);
            txtFilterValue.TabIndex = 3;
            txtFilterValue.Visible = false;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged_1;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress_1;
            // 
            // cbFilterBy
            // 
            cbFilterBy.BackColor = Color.FloralWhite;
            cbFilterBy.FlatStyle = FlatStyle.Flat;
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "None", "Email", "Phone", "GendorCaption", "CountryName", "LastName", "ThirdName", "SecondName", "FirstName", "NationalNo", "PersonID" });
            cbFilterBy.Location = new Point(152, 156);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(207, 29);
            cbFilterBy.TabIndex = 2;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12.096F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(44, 139);
            label3.Name = "label3";
            label3.Padding = new Padding(8);
            label3.Size = new Size(102, 46);
            label3.TabIndex = 1;
            label3.Text = "Filter By";
            label3.Click += label3_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblRecordsCount);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnClose);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 406);
            panel2.Name = "panel2";
            panel2.Size = new Size(1160, 68);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblRecordsCount.ForeColor = Color.Red;
            lblRecordsCount.Location = new Point(404, 17);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Padding = new Padding(5);
            lblRecordsCount.Size = new Size(33, 35);
            lblRecordsCount.TabIndex = 5;
            lblRecordsCount.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 319);
            label2.Name = "label2";
            label2.Padding = new Padding(5);
            label2.Size = new Size(169, 35);
            label2.TabIndex = 1;
            label2.Text = "Count of Pepole :";
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.Highlight;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Location = new Point(1033, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(98, 39);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // dgvPeople
            // 
            dgvPeople.BackgroundColor = Color.WhiteSmoke;
            dgvPeople.BorderStyle = BorderStyle.Fixed3D;
            dgvPeople.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            dgvPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeople.ContextMenuStrip = cmsPeople;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.216F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPeople.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPeople.Dock = DockStyle.Fill;
            dgvPeople.GridColor = Color.Black;
            dgvPeople.Location = new Point(0, 0);
            dgvPeople.Margin = new Padding(10);
            dgvPeople.Name = "dgvPeople";
            dgvPeople.RowHeadersWidth = 53;
            dgvPeople.Size = new Size(1160, 212);
            dgvPeople.TabIndex = 0;
            // 
            // cmsPeople
            // 
            cmsPeople.ImageScalingSize = new Size(21, 21);
            cmsPeople.Items.AddRange(new ToolStripItem[] { showDetailsToolStripMenuItem, editToolStripMenuItem, toolStripSeparator1, sendEmailToolStripMenuItem, sendPhoneToolStripMenuItem, deleteToolStripMenuItem, toolStripSeparator2, addNewtoolStripMenuItem });
            cmsPeople.Name = "cmsPeople";
            cmsPeople.Size = new Size(178, 184);
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(177, 28);
            showDetailsToolStripMenuItem.Text = "showDetailes";
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click_1;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Image = Properties.Resources.Edit_User_32;
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(177, 28);
            editToolStripMenuItem.Text = "edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click_1;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(174, 6);
            // 
            // sendEmailToolStripMenuItem
            // 
            sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            sendEmailToolStripMenuItem.Size = new Size(177, 28);
            sendEmailToolStripMenuItem.Text = "sendEmail";
            sendEmailToolStripMenuItem.Click += sendEmailToolStripMenuItem_Click_1;
            // 
            // sendPhoneToolStripMenuItem
            // 
            sendPhoneToolStripMenuItem.Name = "sendPhoneToolStripMenuItem";
            sendPhoneToolStripMenuItem.Size = new Size(177, 28);
            sendPhoneToolStripMenuItem.Text = "SendPhone";
            sendPhoneToolStripMenuItem.Click += sendPhoneToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.BackgroundImage = Properties.Resources.Delete_32_2;
            deleteToolStripMenuItem.BackgroundImageLayout = ImageLayout.None;
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(177, 28);
            deleteToolStripMenuItem.Text = "Deleted";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click_1;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(174, 6);
            // 
            // addNewtoolStripMenuItem
            // 
            addNewtoolStripMenuItem.Image = Properties.Resources.Add_Person_40;
            addNewtoolStripMenuItem.Name = "addNewtoolStripMenuItem";
            addNewtoolStripMenuItem.Size = new Size(177, 28);
            addNewtoolStripMenuItem.Text = "Add new ";
            addNewtoolStripMenuItem.Click += addNewtoolStripMenuItem_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvPeople);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 194);
            panel3.Name = "panel3";
            panel3.Size = new Size(1160, 212);
            panel3.TabIndex = 2;
            // 
            // FrmShowListPepole
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 474);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "FrmShowListPepole";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmShowListPepole";
            Load += FrmShowListPepole_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).EndInit();
            cmsPeople.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label1;
        private Panel panel2;
        private Label label2;
        private DataGridView dgvPeople;
        private Button btnAdd;
        private TextBox txtFilterValue;
        private ComboBox cbFilterBy;
        private Label lblRecordsCount;
        private Button btnClose;
        private ContextMenuStrip cmsPeople;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem sendEmailToolStripMenuItem;
        private ToolStripMenuItem sendPhoneToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem addNewtoolStripMenuItem;
        private PictureBox pictureBox1;
        private Panel panel3;
    }
}