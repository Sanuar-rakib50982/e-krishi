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
    public partial class UserManageForm: Form
    {
        private readonly UserDAL userDAL = new UserDAL();
        public UserManageForm()
        {
            InitializeComponent();
        }

        private void UserManageForm_Load(object sender, EventArgs e)
        {
            cbRole.Items.AddRange(new string[] { "কৃষক", "কৃষি অফিসার", "অ্যাডমিন" });
            LoadUsers();
        }
        private void LoadUsers()
        {
            List<User> users = userDAL.GetAllUsers(); 
            dgvUsers.AutoGenerateColumns = true;      
            dgvUsers.DataSource = users;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            User user = new User
            {
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                Password = txtPassword.Text,
                Role = cbRole.Text
            };

            if (userDAL.Register(user))
            {
                MessageBox.Show("ইউজার যোগ হয়েছে");
                LoadUsers();
            }
            else MessageBox.Show("ব্যর্থ হয়েছে");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            User user = new User
            {
                UserID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value),
                FullName = txtFullName.Text,
                Phone = txtPhone.Text,
                Password = txtPassword.Text,
                Role = cbRole.Text
            };

            if (userDAL.UpdateUser(user))
            {
                MessageBox.Show("আপডেট সফল");
                LoadUsers();
            }
            else MessageBox.Show("আপডেট ব্যর্থ");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            if (userDAL.DeleteUser(id))
            {
                MessageBox.Show("মুছা হয়েছে");
                LoadUsers();
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                txtFullName.Text = dgvUsers.CurrentRow.Cells["FullName"].Value.ToString();
                txtPhone.Text = dgvUsers.CurrentRow.Cells["Phone"].Value.ToString();
                txtPassword.Text = dgvUsers.CurrentRow.Cells["Password"].Value.ToString();
                cbRole.Text = dgvUsers.CurrentRow.Cells["Role"].Value.ToString();
            }
        }
    }
}
