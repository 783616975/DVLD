using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class ShowInfoPerson : Form
    {
        public ShowInfoPerson(int PersonID)
        {
            InitializeComponent();


            ctrlPersonCard1.LoadPersonInfo(PersonID);

        }

        public ShowInfoPerson(string NationalNo)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadPersonInfo(NationalNo);
        }



        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowInfoPerson_Load(object sender, EventArgs e)
        {

        }
    }
}
