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
    public partial class FarmerDashboardForm: Form
    {
        private User currentUser;
        public FarmerDashboardForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            lblWelcome.Text = "স্বাগতম " + user.FullName;
        }

        private void FarmerDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCrop_Click(object sender, EventArgs e)
        {
            CropForm cropForm = new CropForm(currentUser.Phone);
            cropForm.ShowDialog();
        }

        private void btnMarket_Click(object sender, EventArgs e)
        {
            MarketForm marketForm = new MarketForm(currentUser.Phone);
            marketForm.ShowDialog();
        }

        private void btnAdvice_Click(object sender, EventArgs e)
        {
            FarmerNoticeForm fnf = new FarmerNoticeForm();
            fnf.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            new LoginForm().Show();
        }
    }
}
