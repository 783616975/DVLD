using DVLD.Application.Application_Type;
using DVLD.Applications.International_Licesnse_Applications;
using DVLD.Applications.Local_Driver_Licenses;
using DVLD.Applications.Releases_DetainedL_icenses;
using DVLD.Applications.Renew;
using DVLD.Applications.Replace_Lost_Or_Damaged;
using DVLD.Classes;
using DVLD.Driveres;
using DVLD.linceses.Detain_lincesnse;
using DVLD.Loggin;
using DVLD.People;
using DVLD.Test.Test_Types;
using DVLD.User;

namespace DVLD
{
    public partial class MainFrm : Form
    {
        public MainFrm()
        {
            InitializeComponent();
            label1.Text = clsGlobal.CurrentUser.UserName;
           // pbImageUser.Image= clsGlobal.CurrentUser.PersonInfo.ImagePath;
            pnlSidebar.BackColor = ColorTranslator.FromHtml("#151719");
            pnlMain.BackColor = ColorTranslator.FromHtml("#F5F6F8");
            pnlHeader.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            pnlContainer.BackColor = ColorTranslator.FromHtml("#F5F6F8");



        }
        private void _loadForm(Form frm)
        {

            pnlContainer.Controls.Clear();
            frm.TopLevel = false;

            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlContainer.Controls.Add(frm);
            frm.Show();

        }


        private void btnPeople_Click_2(object sender, EventArgs e)
        {
            _loadForm(new FrmShowListPepole());
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            _loadForm(new FrmShowListUser());
        }

        private void btnSinOut_Click(object sender, EventArgs e)
        {
            _loadForm(new FrmLoggin());
            this.Close();
        }

        private void MainFrm_Load(object sender, EventArgs e)
        {

        }

        private void btnAccount_Click(object sender, EventArgs e)
        {

        }

        private void mtApplicationSetting_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ShowLsitApplicationTypeStripMenuItem_Click(object sender, EventArgs e)
        {
            _loadForm(new FrmShowListTypes());

        }

        private void ShowTestTYpeStripMenuItem6_Click(object sender, EventArgs e)
        {
            _loadForm(new FrmShowListTestTypes());
        }

        private void ctApplicationType_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void LocalLincensesStripMenuItem3_Click(object sender, EventArgs e)
        {

            _loadForm(new frmListLocalDrivingLicesnseApplications());
        }

        private void DrivingLiceneseStripMenuItem2_Click(object sender, EventArgs e)
        {


        }

        private void driveresStripMenuItem2_Click(object sender, EventArgs e)
        {
            _loadForm(new frmListDrivers());
        }

        private void InternationalLincensestoolStripMenuItem4_Click(object sender, EventArgs e)
        {
            _loadForm(new frmNewInternationalLicenseApplication());
        }

        private void renewDrivingLicenseToolStripMenuIte_Click(object sender, EventArgs e)
        {
            //  _loadForm(new frmRenewLocalDrivingLicenseApplication());

            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();

        }

        private void ReplacementLostOrDamagedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.ShowDialog();
        }

        private void ManageDetainedLicensestoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuIte_Click(object sender, EventArgs e)
        {
            // frmManageApplicationTypes frm = new frmManageApplicationTypes();
            //frm.ShowDialog();
        }

        private void ctmAccountSetting_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void btnTestType_Click(object sender, EventArgs e)
        {
            _loadForm(new FrmShowListTestTypes());
        }
    }

}
    
