namespace DVLD.Application.Application_Type
{
    partial class FrmShowListTypes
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            dgvApplicationTypes = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editeStripMenuItem1 = new ToolStripMenuItem();
            lblRecordsCount = new Label();
            panel2 = new Panel();
            ctnClose = new Button();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvApplicationTypes).BeginInit();
            contextMenuStrip1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(770, 175);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Application_Types_512;
            pictureBox1.Location = new Point(364, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(179, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.096F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(352, 129);
            label1.Name = "label1";
            label1.Size = new Size(191, 30);
            label1.TabIndex = 0;
            label1.Text = "Applcations Types";
            // 
            // dgvApplicationTypes
            // 
            dgvApplicationTypes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplicationTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplicationTypes.ContextMenuStrip = contextMenuStrip1;
            dgvApplicationTypes.Location = new Point(0, 181);
            dgvApplicationTypes.Name = "dgvApplicationTypes";
            dgvApplicationTypes.RowHeadersWidth = 53;
            dgvApplicationTypes.Size = new Size(770, 269);
            dgvApplicationTypes.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(21, 21);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editeStripMenuItem1 });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(112, 32);
            // 
            // editeStripMenuItem1
            // 
            editeStripMenuItem1.Image = Properties.Resources.edit_32;
            editeStripMenuItem1.Name = "editeStripMenuItem1";
            editeStripMenuItem1.Size = new Size(111, 28);
            editeStripMenuItem1.Text = "Edit";
            editeStripMenuItem1.Click += editeStripMenuItem1_Click;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Location = new Point(162, 40);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(52, 21);
            lblRecordsCount.TabIndex = 0;
            lblRecordsCount.Text = "label1";
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(ctnClose);
            panel2.Controls.Add(lblRecordsCount);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 367);
            panel2.Name = "panel2";
            panel2.Size = new Size(770, 83);
            panel2.TabIndex = 2;
            // 
            // ctnClose
            // 
            ctnClose.BackColor = SystemColors.MenuHighlight;
            ctnClose.FlatStyle = FlatStyle.Popup;
            ctnClose.ForeColor = SystemColors.ActiveCaptionText;
            ctnClose.Location = new Point(610, 29);
            ctnClose.Name = "ctnClose";
            ctnClose.Size = new Size(148, 42);
            ctnClose.TabIndex = 1;
            ctnClose.Text = "Close";
            ctnClose.UseVisualStyleBackColor = false;
            ctnClose.Click += ctnClose_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 40);
            label2.Name = "label2";
            label2.Size = new Size(56, 21);
            label2.TabIndex = 2;
            label2.Text = "Count ";
            // 
            // FrmShowListTypes
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 450);
            Controls.Add(panel2);
            Controls.Add(dgvApplicationTypes);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmShowListTypes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmShowListTypes";
            Load += FrmShowListTypes_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvApplicationTypes).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dgvApplicationTypes;
        private Label lblRecordsCount;
        private Panel panel2;
        private Button ctnClose;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editeStripMenuItem1;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
    }
}