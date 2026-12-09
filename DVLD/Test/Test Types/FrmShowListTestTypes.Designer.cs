namespace DVLD.Test.Test_Types
{
    partial class FrmShowListTestTypes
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            label1 = new Label();
            lblRecordsCount = new Label();
            btnClose = new Button();
            dgvTestTypes = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editeTestStripMenuItem = new ToolStripMenuItem();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestTypes).BeginInit();
            contextMenuStrip1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1083, 147);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.TestType_512;
            pictureBox1.Location = new Point(488, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 81);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.9439993F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(517, 106);
            label2.Name = "label2";
            label2.Size = new Size(134, 25);
            label2.TabIndex = 2;
            label2.Text = "List  Test Type";
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblRecordsCount);
            panel2.Controls.Add(btnClose);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 385);
            panel2.Name = "panel2";
            panel2.Size = new Size(1083, 65);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(237, 34);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 3;
            label1.Text = "Count";
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Location = new Point(295, 34);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(31, 21);
            lblRecordsCount.TabIndex = 1;
            lblRecordsCount.Text = "???";
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.Highlight;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Location = new Point(814, 19);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(127, 36);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // dgvTestTypes
            // 
            dgvTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTestTypes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTestTypes.BackgroundColor = Color.White;
            dgvTestTypes.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dgvTestTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTestTypes.ContextMenuStrip = contextMenuStrip1;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.216F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.Padding = new Padding(3);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvTestTypes.DefaultCellStyle = dataGridViewCellStyle1;
            dgvTestTypes.Dock = DockStyle.Fill;
            dgvTestTypes.GridColor = SystemColors.Menu;
            dgvTestTypes.Location = new Point(0, 0);
            dgvTestTypes.Name = "dgvTestTypes";
            dgvTestTypes.RowHeadersWidth = 53;
            dgvTestTypes.Size = new Size(1083, 238);
            dgvTestTypes.TabIndex = 2;
            dgvTestTypes.CellContentClick += dgvTestTypes_CellContentClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(21, 21);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editeTestStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(186, 32);
            // 
            // editeTestStripMenuItem
            // 
            editeTestStripMenuItem.Image = Properties.Resources.edit_321;
            editeTestStripMenuItem.Name = "editeTestStripMenuItem";
            editeTestStripMenuItem.Size = new Size(185, 28);
            editeTestStripMenuItem.Text = "Edite Test Type";
            editeTestStripMenuItem.Click += editeTestStripMenuItem_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvTestTypes);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 147);
            panel3.Name = "panel3";
            panel3.Size = new Size(1083, 238);
            panel3.TabIndex = 2;
            // 
            // FrmShowListTestTypes
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmShowListTestTypes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmShowListTestTypes";
            Load += FrmShowListTestTypes_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestTypes).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Label lblRecordsCount;
        private Button btnClose;
        private DataGridView dgvTestTypes;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editeTestStripMenuItem;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel3;
    }
}