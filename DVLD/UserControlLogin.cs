using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD
{
    public partial class UserControlLogin : UserControl
    {
        public UserControlLogin()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                Properties.Settings1.Default.RememberMe = radioButton1.Checked;
                Properties.Settings1.Default.UserName = txtb_name.Text;
                Properties.Settings1.Default.UserPassword = txtb_pass.Text;

            }
            else
            {
                Properties.Settings1.Default.RememberMe = radioButton1.Checked;
                Properties.Settings1.Default.UserName ="";
                Properties.Settings1.Default.UserPassword = "";


            }
            Properties.Settings1.Default.Save();


        }
    }
}
