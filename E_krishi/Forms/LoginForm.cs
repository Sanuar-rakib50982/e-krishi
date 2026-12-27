using E_Krishi.DAL;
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
    public partial class LoginForm: Form
    {
        private UserDAL userDAL = new UserDAL();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();

            User u = userDAL.Login(phone, password);

            if (u != null)
            {
                MessageBox.Show("লগইন সফল", "Success");

                if (u.Role == "কৃষক")
                {
                    FarmerDashboardForm fdf = new FarmerDashboardForm(u);
                    fdf.Show();
                }
                else if (u.Role == "কৃষি অফিসার")
                {
                    OfficerDashboardForm odf = new OfficerDashboardForm(u);
                    odf.Show();
                }
                else if (u.Role == "অ্যাডমিন")
                {
                    MessageBox.Show("Admin Logged In");
                    AdminDashboardForm ad = new AdminDashboardForm(u);
                    ad.Show();
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("ভুল নম্বর বা পাসওয়ার্ড", "ত্রুটি");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
