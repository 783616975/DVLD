using DVLD.Applications.Local_Driver_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.Applications.Local_Driver_Licenses
{
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {
        private int _ApplicationID = -1;
       public frmLocalDrivingLicenseApplicationInfo(int ApplicationID)
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;

        }

        private void ctrlDrivingLicenseApplicationInf1_Load(object sender, EventArgs e)
        {

           // ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_ApplicationID);
        
}

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}





