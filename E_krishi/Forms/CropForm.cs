using E_Krishi.DAL;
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
 

    public partial class CropForm: Form
    {

        public CropForm(string farmerPhone)
        {
            InitializeComponent();
            this.farmerPhone = farmerPhone;
        }

        private string farmerPhone;
        private int hiddenCropId ;
   


        private void LoadCropData()
        {
            DataTable dt = CropDAL.GetCropsByFarmer(farmerPhone);
            dataGridViewCrops.DataSource = dt;
        }

        private void CropForm_Load(object sender, EventArgs e)
        {
            LoadCropData();

        }

        private void btnSuggest_Click(object sender, EventArgs e)
        {
            string crop = cmbCropName.Text;
            string season = cmbSeason.Text;
            if (!double.TryParse(txtLandArea.Text, out double land))
            {
                MessageBox.Show("সঠিক জমির পরিমাণ লিখুন।");
                return;
            }

            txtSeedType.Text = GetSeedType(crop, season, land);
            txtTips.Text = GetCultivationTips(crop, season, land);
        }

        private string GetSeedType(string crop, string season, double land)
        {
            if (crop == "ধান")
            {
                if (season == "বোরো")
                {
                    if (land <= 0.5)
                        return "• BRRI dhan28\n• Hybrid dhan (Heera-2)";
                    else if (land <= 2)
                        return "• BRRI dhan29\n• Aloron\n• Hybrid dhan";
                    else
                        return "• BRRI dhan74\n• BRRI dhan81\n• উচ্চফলনশীল জাত (UFV)";
                }
                else if (season == "আমন")
                {
                    if (land <= 0.5)
                        return "• BRRI dhan49\n• স্থানীয় জাত";
                    else if (land <= 2)
                        return "• BR11\n• BRRI dhan52";
                    else
                        return "• BRRI dhan71\n• BRRI dhan87";
                }
                else if (season == "রবি")
                {
                    return "• BRRI dhan55\n• BRRI dhan57";
                }
            }
            else if (crop == "গম")
            {
                if (land <= 0.5)
                    return "• BARI Gom-28\n• BARI Gom-30";
                else
                    return "• BARI Gom-33\n• উচ্চ ফলনশীল জাত (UFV)";
            }
            else if (crop == "পাট")
            {
                if (land <= 0.5)
                    return "• BJRI Deshi-5";
                else if (land <= 2)
                    return "• BJRI Tossa-8\n• BJRI Deshi-6";
                else
                    return "• HC-95\n• Tossa Super Hybrid";
            }
            else if (crop == "ভুট্টা")
            {
                if (land <= 0.5)
                    return "• NK-40\n• BARI Maize-7";
                else if (land <= 2)
                    return "• Pioneer 30V92\n• PAC-999";
                else
                    return "• BARI Hybrid Maize-9\n• Shakti Hybrid";
            }

            return "• সাধারণ জাত বা স্থানীয় জাত ব্যবহার করুন।";
        }

        private string GetCultivationTips(string crop, string season, double land)
        {
            if (crop == "ধান")
            {
                if (season == "বোরো")
                {
                    if (land <= 0.5)
                        return "• ছোট জমিতে ম্যানুয়ালি রোপণ করুন।\n• চারা লাগানোর ২০ দিন পর প্রথম সেচ দিন।\n• প্রতি শতকে ২০-২৫ গ্রাম ইউরিয়া দিন।";
                    else if (land <= 2)
                        return "• বিঘা প্রতি সার প্রয়োগ করুন: ইউরিয়া ২৫ কেজি, ডিএপি ১৫ কেজি।\n• রোপণের পর ১৫ দিন পরপর আগাছা পরিষ্কার করুন।";
                    else
                        return "• মেশিনে চারা রোপণ করলে সময় ও খরচ বাঁচে।\n• ৩-৪ বার সেচ দিন (রোপণের ২০, 40, 60 দিন পর)।";
                }
                else if (season == "আমন")
                {
                    return "• জুন-জুলাই মাসে রোপণ করুন।\n• ছোট জমিতে হাতে রোপণ, বড় জমিতে মেশিনে।\n• নিয়মিত আগাছা পরিষ্কার ও সেচ দিন।";
                }
                else if (season == "রবি")
                {
                    return "• রবি মৌসুমে জলাবদ্ধতা এড়াতে উঁচু জমি বেছে নিন।\n• বপনের আগে জমিতে পর্যাপ্ত জৈব সার দিন।";
                }
            }
            else if (crop == "গম")
            {
                if (land <= 0.5)
                    return "• ম্যানুয়াল বপন পদ্ধতি ব্যবহার করুন।\n• প্রতি শতকে প্রাথমিক চাষের পর গোবর ব্যবহার করুন।";
                else if (land <= 2)
                    return "• বিঘা প্রতি: ইউরিয়া ২৫ কেজি, ডিএপি ২০ কেজি দিন।\n• চাষের ৩০ ও ৬০ দিনে সেচ দিন।";
                else
                    return "• ট্রাক্টর ও ডিস্ক হ্যারো ব্যবহার করে জমি চাষ করুন।\n• বড় ফার্মে ফার্মার টিম দিয়ে পরিচর্যা করুন।";
            }
            else if (crop == "পাট")
            {
                if (land <= 0.5)
                    return "• দেশি জাত বেছে নিন।\n• বপনের ১৫ দিন পর পাতলা করে গাছ সাজান।";
                else if (land <= 2)
                    return "• বিঘা প্রতি ৩-৪ কেজি বীজ ব্যবহার করুন।\n• বৃষ্টির পরে জমি পরিচর্যা করুন।";
                else
                    return "• বড় জমিতে নিয়মিত আগাছা নিয়ন্ত্রণ ও হালকা সার প্রয়োগ করুন।\n• চাষের ৪ মাস পরে আঁশ কাটুন।";
            }
            else if (crop == "ভুট্টা")
            {
                if (land <= 0.5)
                    return "• প্রতি গর্তে ২টি বীজ, গর্ত থেকে গর্ত ৩০ সেমি দূরত্ব।";
                else if (land <= 2)
                    return "• সারির দূরত্ব ৭৫ সেমি, প্রতি বিঘায় ইউরিয়া ৩০ কেজি দিন।";
                else
                    return "• বড় জমিতে সেচ মেশিন ব্যবহার করুন।\n• চাষের ৩ ধাপে সেচ দিন (২০, ৪০, ৬০ দিন)।";
            }

            return "• ফসল অনুযায়ী সার, সেচ এবং আগাছা নিয়ন্ত্রণের সুপারিশ মেনে চলুন।";
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            Crop crop = new Crop
            {
                FarmerPhone = farmerPhone,
                CropName = cmbCropName.Text,
                Season = cmbSeason.Text,
                LandArea = Convert.ToDouble(txtLandArea.Text),
                EstimatedYield = double.Parse(txtYield.Text),
                EstimatedCost = double.Parse(txtCost.Text),
                EntryDate = dtEntryDate.Value,
                SeedType = txtSeedType.Text,
                CultivationTips = txtTips.Text
            };

        

            if (CropDAL.InsertCrop(crop))
            {
                MessageBox.Show("ফসলের তথ্য সফলভাবে সংরক্ষণ হয়েছে!");
                LoadCropData();
            }
            else
            {
                MessageBox.Show("ফসল সংরক্ষণ ব্যর্থ হয়েছে!");
            }

        }

        private void btnDeleteCrop_Click(object sender, EventArgs e)
        {
            if (dataGridViewCrops.SelectedRows.Count > 0)
            {
                int cropId = Convert.ToInt32(dataGridViewCrops.SelectedRows[0].Cells["CropID"].Value);
                if (CropDAL.DeleteCrop(cropId))
                {
                    MessageBox.Show("মুছে ফেলা হয়েছে!");
                    LoadCropData();
                }
            }
        }

        private void dataGridViewCrops_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                cmbCropName.Text = dataGridViewCrops.Rows[e.RowIndex].Cells["CropName"].Value.ToString();
                cmbSeason.Text = dataGridViewCrops.Rows[e.RowIndex].Cells["Season"].Value.ToString();
                txtLandArea.Text = dataGridViewCrops.Rows[e.RowIndex].Cells["LandArea"].Value.ToString();
                txtSeedType.Text = dataGridViewCrops.Rows[e.RowIndex].Cells["SeedType"].Value.ToString();
                txtTips.Text = dataGridViewCrops.Rows[e.RowIndex].Cells["CultivationTips"].Value.ToString();

                hiddenCropId = Convert.ToInt32(dataGridViewCrops.Rows[e.RowIndex].Cells["CropID"].Value);
            }
        }

        private void btnUpdateCrop_Click(object sender, EventArgs e)
        {
            Crop crop = new Crop()
            {

                CropID = hiddenCropId,
                CropName = cmbCropName.Text,
                Season = cmbSeason.Text,
                LandArea = Convert.ToDouble(txtLandArea.Text),
                SeedType = txtSeedType.Text,
                CultivationTips = txtTips.Text
            };

            if (CropDAL.UpdateCrop(crop))
            {
                MessageBox.Show("আপডেট সম্পন্ন!");
                LoadCropData();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
        }

        private void txtSeedType_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
