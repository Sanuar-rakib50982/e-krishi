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
using System.Windows.Forms.DataVisualization.Charting;

namespace E_krishi.Forms
{
    public partial class ReportForm: Form
    {
        private readonly ReportDAL dal = new ReportDAL();
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            cbCrop.Items.Clear();
            DataTable crops = dal.GetDistinct("CropName");
            foreach (DataRow r in crops.Rows)
            {
                cbCrop.Items.Add(r[0].ToString());
            }

            cbSeason.Items.Clear();
            DataTable seasons = dal.GetDistinct("Season");
            foreach (DataRow r in seasons.Rows)
            {
                cbSeason.Items.Add(r[0].ToString());
            }

            cbCrop.SelectedIndex = cbCrop.Items.Count > 0 ? 0 : -1;
            cbSeason.SelectedIndex = cbSeason.Items.Count > 0 ? 0 : -1;

            dtFrom.Value = DateTime.Today.AddMonths(-6);
            dtTo.Value = DateTime.Today;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            string crop = cbCrop.SelectedItem != null ? cbCrop.SelectedItem.ToString() : string.Empty;
            string season = cbSeason.SelectedItem != null ? cbSeason.SelectedItem.ToString() : string.Empty;
            DateTime from = dtFrom.Value.Date;
            DateTime to = dtTo.Value.Date;

            DataTable data = dal.GetCropReport(crop, season, from, to);

      
            dgReport.AutoGenerateColumns = true;
            dgReport.DataSource = data;

       
            chartReport.Series.Clear();
            Series s = new Series("Estimated Yield (kg)");
            s.ChartType = SeriesChartType.Column;

            foreach (DataRow row in data.Rows)
            {
                string label = row["CropName"].ToString() + " (" + row["Season"].ToString() + ")";
                double yld = Convert.ToDouble(row["EstimatedYield"]);
                s.Points.AddXY(label, yld);
            }

            chartReport.Series.Add(s);

            MessageBox.Show("ফলাফল সংখ্যা: " + data.Rows.Count, "Report");
        }
    }
}
