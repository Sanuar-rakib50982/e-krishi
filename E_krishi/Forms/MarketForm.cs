using E_krishi.DAL;
using E_krishi.Models;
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
    public partial class MarketForm: Form
    {

        public MarketForm(string phone)
        {
            InitializeComponent();
            farmerPhone = phone;
        }
        MarketDAL dal = new MarketDAL();
        string farmerPhone = "017XXXXXXXX";

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            Market m = new Market
            {
                Phone = farmerPhone,
                CropName = cmbCropName.Text,
                Quantity = int.Parse(txtQuantity.Text),
                SellingPricePerKg = decimal.Parse(txtSellingPrice.Text),
                BuyerName = txtBuyerName.Text
            };
            if (dal.Insert(m))
            {
                MessageBox.Show("বিক্রয় তথ্য সংরক্ষণ হয়েছে!");
                LoadData();
            }
        }
        private void LoadData()
        {
            dgvMarketData.DataSource = dal.GetAll(farmerPhone);

        }
        private void MarketForm_Load(object sender, EventArgs e)
        {
            cmbCropName.Items.AddRange(new string[] { "ধান", "পাট", "গম", "আলু" });
            LoadData();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }
    }
}
