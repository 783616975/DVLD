namespace DVLD.User
{
    partial class FrmShowListUser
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            button3 = new Button();
            pictureBox2 = new PictureBox();
            txtFilterValue = new TextBox();
            panel3 = new Panel();
            panel5 = new Panel();
            cbIsActive = new ComboBox();
            button1 = new Button();
            cbFilterBy = new ComboBox();
            label5 = new Label();
            panel4 = new Panel();
            Close = new Button();
            label3 = new Label();
            lblRecordsCount = new Label();
            Count = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editetoolStripMenuItem = new ToolStripMenuItem();
            ConfirmeditetoolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            detailesStripMenuItem1 = new ToolStripMenuItem();
            panel2 = new Panel();
            dgvUsers = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1268, 75);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Users_2_64;
            pictureBox1.Location = new Point(676, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(102, 66);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(637, 3);
            label1.Name = "label1";
            label1.Padding = new Padding(3);
            label1.Size = new Size(194, 36);
            label1.TabIndex = 0;
            label1.Text = "Users Mangement";
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Highlight;
            button3.FlatAppearance.BorderColor = Color.Blue;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Red;
            button3.Location = new Point(1129, 52);
            button3.Name = "button3";
            button3.Size = new Size(117, 38);
            button3.TabIndex = 8;
            button3.Text = "add New User";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Add_New_User_72;
            pictureBox2.Location = new Point(1070, 51);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(54, 39);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Enabled = false;
            txtFilterValue.Location = new Point(302, 63);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(199, 30);
            txtFilterValue.TabIndex = 2;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel5);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 75);
            panel3.Name = "panel3";
            panel3.Size = new Size(1268, 99);
            panel3.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ButtonFace;
            panel5.Controls.Add(pictureBox2);
            panel5.Controls.Add(label1);
            panel5.Controls.Add(button3);
            panel5.Controls.Add(cbIsActive);
            panel5.Controls.Add(button1);
            panel5.Controls.Add(cbFilterBy);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(txtFilterValue);
            panel5.Cursor = Cursors.Hand;
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(1268, 99);
            panel5.TabIndex = 1;
            // 
            // cbIsActive
            // 
            cbIsActive.FormattingEnabled = true;
            cbIsActive.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbIsActive.Location = new Point(119, 17);
            cbIsActive.Name = "cbIsActive";
            cbIsActive.Size = new Size(158, 31);
            cbIsActive.TabIndex = 8;
            cbIsActive.SelectedIndexChanged += cbIsActive_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.FlatAppearance.BorderColor = Color.Blue;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Red;
            button1.Location = new Point(516, 55);
            button1.Name = "button1";
            button1.Size = new Size(117, 38);
            button1.TabIndex = 6;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "none", "User ID", "Person ID", "UserName", "Full Name" });
            cbFilterBy.Location = new Point(119, 64);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(158, 31);
            cbFilterBy.TabIndex = 4;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.792F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Red;
            label5.Location = new Point(20, 64);
            label5.Name = "label5";
            label5.Padding = new Padding(3);
            label5.Size = new Size(93, 29);
            label5.TabIndex = 3;
            label5.Text = "Filter BY :";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ButtonHighlight;
            panel4.Controls.Add(Close);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(lblRecordsCount);
            panel4.Controls.Add(Count);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 391);
            panel4.Name = "panel4";
            panel4.Size = new Size(1268, 63);
            panel4.TabIndex = 2;
            // 
            // Close
            // 
            Close.BackColor = SystemColors.Highlight;
            Close.FlatAppearance.BorderColor = Color.Blue;
            Close.FlatStyle = FlatStyle.Popup;
            Close.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Close.ForeColor = Color.Red;
            Close.Location = new Point(1070, 16);
            Close.Name = "Close";
            Close.Size = new Size(98, 38);
            Close.TabIndex = 3;
            Close.Text = "Close";
            Close.UseVisualStyleBackColor = false;
            Close.Click += Close_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Highlight;
            label3.Location = new Point(232, 22);
            label3.Name = "label3";
            label3.Size = new Size(60, 25);
            label3.TabIndex = 2;
            label3.Text = "Users";
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Segoe UI", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblRecordsCount.ForeColor = SystemColors.Highlight;
            lblRecordsCount.Location = new Point(203, 22);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(23, 25);
            lblRecordsCount.TabIndex = 1;
            lblRecordsCount.Text = "0";
            // 
            // Count
            // 
            Count.AutoSize = true;
            Count.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Count.ForeColor = Color.Red;
            Count.Location = new Point(21, 16);
            Count.Name = "Count";
            Count.Padding = new Padding(4);
            Count.Size = new Size(176, 38);
            Count.TabIndex = 0;
            Count.Text = "Count oF User  :";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.BackColor = SystemColors.ActiveCaptionText;
            contextMenuStrip1.ImageScalingSize = new Size(21, 21);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editetoolStripMenuItem, ConfirmeditetoolStripMenuItem, toolStripSeparator1, detailesStripMenuItem1 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(209, 94);
            // 
            // editetoolStripMenuItem
            // 
            editetoolStripMenuItem.ForeColor = Color.White;
            editetoolStripMenuItem.Image = Properties.Resources.Add_New_User_72;
            editetoolStripMenuItem.ImageTransparentColor = Color.FromArgb(64, 64, 64);
            editetoolStripMenuItem.Name = "editetoolStripMenuItem";
            editetoolStripMenuItem.Size = new Size(208, 28);
            editetoolStripMenuItem.Text = "EditeUser";
            editetoolStripMenuItem.Click += editetoolStripMenuItem_Click;
            // 
            // ConfirmeditetoolStripMenuItem
            // 
            ConfirmeditetoolStripMenuItem.ForeColor = Color.White;
            ConfirmeditetoolStripMenuItem.Image = Properties.Resources.Password_32;
            ConfirmeditetoolStripMenuItem.ImageTransparentColor = Color.FromArgb(224, 224, 224);
            ConfirmeditetoolStripMenuItem.Name = "ConfirmeditetoolStripMenuItem";
            ConfirmeditetoolStripMenuItem.Size = new Size(208, 28);
            ConfirmeditetoolStripMenuItem.Text = "ConfirmPassword";
            ConfirmeditetoolStripMenuItem.Click += ConfirmeditetoolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(205, 6);
            // 
            // detailesStripMenuItem1
            // 
            detailesStripMenuItem1.ForeColor = Color.White;
            detailesStripMenuItem1.Name = "detailesStripMenuItem1";
            detailesStripMenuItem1.Size = new Size(208, 28);
            detailesStripMenuItem1.Text = "Show Detalies";
            detailesStripMenuItem1.Click += detailesStripMenuItem1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvUsers);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 174);
            panel2.Name = "panel2";
            panel2.Size = new Size(1268, 217);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint_1;
            // 
            // dgvUsers
            // 
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.Fixed3D;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.ContextMenuStrip = contextMenuStrip1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Padding = new Padding(4);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle2;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.GridColor = Color.Gray;
            dgvUsers.Location = new Point(0, 0);
            dgvUsers.Name = "dgvUsers";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvUsers.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvUsers.RowHeadersWidth = 53;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.Teal;
            dgvUsers.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvUsers.Size = new Size(1268, 217);
            dgvUsers.TabIndex = 0;
            // 
            // FrmShowListUser
            // 
            AutoScaleDimensions = new SizeF(125F, 125F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1268, 454);
            Controls.Add(panel2);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9.792F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1000, 400);
            Name = "FrmShowListUser";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmShowListUser";
            Load += FrmShowListUser_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private Label label1;
        private PictureBox pictureBox2;
        private Panel panel3;
        private Panel panel5;
        private Panel panel4;
        private Label lblRecordsCount;
        private Label Count;
        private Button Close;
        private Label label3;
        private ComboBox cbFilterBy;
        private Label label5;
        private Button button1;
        private ComboBox cbIsActive;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editetoolStripMenuItem;
        private Button button3;
        private ToolStripMenuItem ConfirmeditetoolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem detailesStripMenuItem1;
        private Panel panel2;
        private DataGridView dgvUsers;
    }
}