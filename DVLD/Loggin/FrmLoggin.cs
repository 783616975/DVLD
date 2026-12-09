using DVLD.Classes;
using DVLD.Global_Classes;
using DVLD.People;
using DVLD.Properties;
using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
namespace DVLD.Loggin
{
    public partial class FrmLoggin : Form
    {
        private const string V = @"HKEY_LOCAL_MECHIEN\SOFTWERE\DVDL";
        const string ValueName = "UserName";

        public static string V1 => V;

        public FrmLoggin()
        {
            InitializeComponent();
        }

        private void userControlLogin1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {


         string shaPasso = clsGlobal.hashPassword(txtPassword.Text.Trim());

            clsUser user = clsUser.FindByUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            // here define the current username In Register
            string pahtkay = V1;


            if (user != null)
            {
                if (chkRememberMe.Checked)
                {
                    //store username and password
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim(), true);

                }
                else
                {
                    //store empty username and password
                    clsGlobal.RememberUsernameAndPassword("", "", false);

                }

                //incase the user is not active
                if (!user.IsActive)
                {
                    txtUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clsGlobal.CurrentUser = user;
                //     this.Hide();
                try {
                    // writting In Registery
                 //   Registry.SetValue(V, ValueName, txtUserName.Text.Trim());
                    
                } catch (Exception ex) {
                    MessageBox.Show("Your accound is not Active, mmmmm Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                

            }
                MainFrm frm = new MainFrm();
                frm.ShowDialog();

            }
            else

            {
               // Logger.eventLoge("mohmmmmed", "passworde is not exit ");
                txtUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmLoggin_Load(object sender, EventArgs e)
        {

            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;
            }
            else
                chkRememberMe.Checked = false;

        }


        private void chkRememberMe_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkRememberMe_CheckedChanged_1(object sender, EventArgs e)
        {
            if (!chkRememberMe.Checked)
            {
                clsGlobal.RememberUsernameAndPassword("", "", false);
            }
        }
    }
}



