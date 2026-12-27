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
    public partial class AdminDashboardForm: Form
    {
        private User currentUser;

        public AdminDashboardForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            lblWelcome.Text = "স্বাগতম অ্যাডমিন " + " " + user.FullName;
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCrop_Click(object sender, EventArgs e)
        {
            CropForm cf = new CropForm(currentUser.Phone);
            cf.ShowDialog();

        }

        private void btnMarket_Click(object sender, EventArgs e)
        {
            MarketForm mf = new MarketForm(currentUser.Phone);
            mf.ShowDialog();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm();
            rf.ShowDialog();
        }

        private void btnUserManage_Click(object sender, EventArgs e)
        {
            UserManageForm umf = new UserManageForm();
            umf.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            new LoginForm().Show();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
