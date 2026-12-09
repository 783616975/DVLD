using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.User
{
    public partial class FormShowDetaliescs : Form
    {
        private int UserID = -1;
        public FormShowDetaliescs(int UserID)
        {
            InitializeComponent();
            userControl11.LoadUserInfo(UserID);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormShowDetaliescs_Load(object sender, EventArgs e)
        {
        }
    }
}
