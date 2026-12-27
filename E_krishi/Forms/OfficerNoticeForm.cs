using E_krishi.DAL;
using E_Krishi.DAL;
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
    public partial class OfficerNoticeForm: Form
    {
        private string officerName;
        private NoticeDAL dal = new NoticeDAL();
        UserDAL userDAL = new UserDAL();
        public OfficerNoticeForm(string name)
        {
            InitializeComponent();
            officerName = name;
            lblOfficerName.Text = "স্বাগতম " + officerName;
        }

        private void OfficerNoticeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text;
            string message = rtxtMessage.Text;

            if (dal.InsertNotice(title, message, officerName))
                MessageBox.Show("নোটিশ পাঠানো হয়েছে!");
            else
                MessageBox.Show("ত্রুটি ঘটেছে।");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
