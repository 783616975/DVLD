using DVLD.User.controlles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.User
{
    public partial class FrmShowPersonDetailescs : Form
    {
        public FrmShowPersonDetailescs(int ID)
        {
            InitializeComponent();
            userControl12.LoadUserInfo(ID);
        }

        private void FrmShowPersonDetailescs_Load(object sender, EventArgs e)
        {


        }

        private void userControl12_Load(object sender, EventArgs e)
        {

        }
    }
}
