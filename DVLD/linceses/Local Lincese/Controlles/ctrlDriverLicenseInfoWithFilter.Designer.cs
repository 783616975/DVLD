namespace DVLD.linceses.Local_Lincese.Controlles
{
    partial class ctrlDriverLicenseInfoWithFilter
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
            ctrlDriverLicenseInfo1 = new ctrlDriverLicenseInfo();
            label1 = new Label();
            txtLicenseID = new TextBox();
            btnFind = new Button();
            errorProvider1 = new ErrorProvider(components);
            gbFilters = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            gbFilters.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfo1
            // 
            ctrlDriverLicenseInfo1.Location = new Point(13, 99);
            ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            ctrlDriverLicenseInfo1.Size = new Size(908, 447);
            ctrlDriverLicenseInfo1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 42);
            label1.Name = "label1";
            label1.Size = new Size(85, 21);
            label1.TabIndex = 2;
            label1.Text = "Search By :";
            // 
            // txtLicenseID
            // 
            txtLicenseID.Location = new Point(151, 39);
            txtLicenseID.Name = "txtLicenseID";
            txtLicenseID.Size = new Size(275, 29);
            txtLicenseID.TabIndex = 4;
            txtLicenseID.TextChanged += txtLicenseID_TextChanged;
            txtLicenseID.KeyPress += txtLicenseID_KeyPress;
            txtLicenseID.Validating += txtLicenseID_Validating;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(457, 31);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(156, 40);
            btnFind.TabIndex = 5;
            btnFind.Text = "Search ";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            btnFind.KeyPress += btnFind_KeyPress;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // gbFilters
            // 
            gbFilters.Controls.Add(btnFind);
            gbFilters.Controls.Add(txtLicenseID);
            gbFilters.Controls.Add(label1);
            gbFilters.Location = new Point(13, 8);
            gbFilters.Name = "gbFilters";
            gbFilters.Size = new Size(752, 85);
            gbFilters.TabIndex = 6;
            gbFilters.TabStop = false;
            gbFilters.Text = "Fillter ";
            // 
            // ctrlDriverLicenseInfoWithFilter
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gbFilters);
            Controls.Add(ctrlDriverLicenseInfo1);
            Name = "ctrlDriverLicenseInfoWithFilter";
            Size = new Size(924, 565);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            gbFilters.ResumeLayout(false);
            gbFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private Label label1;
        private TextBox txtLicenseID;
        private Button btnFind;
        private ErrorProvider errorProvider1;
        private GroupBox gbFilters;
    }
}
