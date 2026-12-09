namespace DVLD.People.Controlles
{
    partial class PepoleWithFillter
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            gbFilters = new GroupBox();
            cbFilterBy = new ComboBox();
            btnAddNewPerson = new Button();
            btnFind = new Button();
            label1 = new Label();
            txtFilterValue = new TextBox();
            ctrlPersonCard1 = new ctrlPersonCard();
            errorProvider1 = new ErrorProvider(components);
            panel1.SuspendLayout();
            gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(gbFilters);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(780, 77);
            panel1.TabIndex = 0;
            // 
            // gbFilters
            // 
            gbFilters.Controls.Add(cbFilterBy);
            gbFilters.Controls.Add(btnAddNewPerson);
            gbFilters.Controls.Add(btnFind);
            gbFilters.Controls.Add(label1);
            gbFilters.Controls.Add(txtFilterValue);
            gbFilters.Dock = DockStyle.Top;
            gbFilters.Location = new Point(0, 0);
            gbFilters.Name = "gbFilters";
            gbFilters.Size = new Size(780, 74);
            gbFilters.TabIndex = 5;
            gbFilters.TabStop = false;
            gbFilters.Text = "groupBox1";
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "Person ID", "National No." });
            cbFilterBy.Location = new Point(114, 34);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(158, 29);
            cbFilterBy.TabIndex = 1;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // btnAddNewPerson
            // 
            btnAddNewPerson.ForeColor = Color.Red;
            btnAddNewPerson.Location = new Point(624, 34);
            btnAddNewPerson.Name = "btnAddNewPerson";
            btnAddNewPerson.Size = new Size(98, 30);
            btnAddNewPerson.TabIndex = 4;
            btnAddNewPerson.Text = "Add New";
            btnAddNewPerson.UseVisualStyleBackColor = true;
            btnAddNewPerson.Click += btnAddNewPerson_Click_1;
            // 
            // btnFind
            // 
            btnFind.ForeColor = Color.Red;
            btnFind.Location = new Point(499, 34);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(119, 30);
            btnFind.TabIndex = 3;
            btnFind.Text = "search";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            btnFind.KeyPress += btnFind_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Red;
            label1.Location = new Point(35, 34);
            label1.Name = "label1";
            label1.Size = new Size(73, 21);
            label1.TabIndex = 0;
            label1.Text = "Filter By :";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(278, 34);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(215, 29);
            txtFilterValue.TabIndex = 2;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            txtFilterValue.Validating += txtFilterValue_Validating_1;
            // 
            // ctrlPersonCard1
            // 
            ctrlPersonCard1.BackColor = SystemColors.Desktop;
            ctrlPersonCard1.Location = new Point(35, 83);
            ctrlPersonCard1.MaximumSize = new Size(800, 500);
            ctrlPersonCard1.MinimumSize = new Size(350, 400);
            ctrlPersonCard1.Name = "ctrlPersonCard1";
            ctrlPersonCard1.Padding = new Padding(12);
            ctrlPersonCard1.Size = new Size(745, 500);
            ctrlPersonCard1.TabIndex = 1;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // PepoleWithFillter
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            Controls.Add(ctrlPersonCard1);
            Controls.Add(panel1);
            ForeColor = Color.White;
            Name = "PepoleWithFillter";
            Size = new Size(780, 541);
            Load += PepoleWithFillter_Load;
            panel1.ResumeLayout(false);
            gbFilters.ResumeLayout(false);
            gbFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox cbFilterBy;
        private Label label1;
        private ctrlPersonCard ctrlPersonCard1;
        private Button btnFind;
        private TextBox txtFilterValue;
        private Button btnAddNewPerson;
        private ErrorProvider errorProvider1;
        private GroupBox gbFilters;
    }
}
