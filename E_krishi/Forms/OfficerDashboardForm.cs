using E_Krishi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_krishi.Forms
{
    public partial class OfficerDashboardForm: Form
    {
        private User currentUser;

        public OfficerDashboardForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            lblWelcome.Text = "স্বাগতম " + user.FullName;
        }

        private void OfficerDashboardForm_Load(object sender, EventArgs e)
        {
            if (currentUser != null && currentUser.Role == "কৃষি অফিসার")
            {
                btnOfficerAnalysis.Visible = true;
            }
            else
            {
                btnOfficerAnalysis.Visible = false;
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {

            ReportForm rf = new ReportForm();
            rf.ShowDialog();
        }

        private void btnNotice_Click(object sender, EventArgs e)
        {
            OfficerNoticeForm nf = new OfficerNoticeForm(currentUser.FullName);
            nf.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            new LoginForm().Show();
        }
    }
}
