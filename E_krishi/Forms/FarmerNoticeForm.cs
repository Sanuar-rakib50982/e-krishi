using E_krishi.DAL;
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
    public partial class FarmerNoticeForm: Form
    {
        private NoticeDAL dal = new NoticeDAL();
        public FarmerNoticeForm()
        {
            InitializeComponent();
        }

        private void FarmerNoticeForm_Load(object sender, EventArgs e)
        {
            dgvNotices.DataSource = dal.GetAllNotices();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
