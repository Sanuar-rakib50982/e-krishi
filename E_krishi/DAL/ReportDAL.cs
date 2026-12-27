using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_krishi.DAL
{
    class ReportDAL
    {

        private readonly string connStr =
            @"Data Source=localhost;Initial Catalog=E_Krishi_DB;Integrated Security=True";

        
       public DataTable GetCropReport(string cropName, string season,
                               DateTime from, DateTime to)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"SELECT CropName, Season,
                              LandArea, EstimatedYield, EstimatedCost, EntryDate
                       FROM   Crops
                       WHERE  (@Crop=''  OR CropName = @Crop)
                         AND  (@Season='' OR Season   = @Season)
                         AND  CAST(EntryDate AS DATE) BETWEEN @From AND @To";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Crop", cropName);
                cmd.Parameters.AddWithValue("@Season", season);
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }

            return dt;
        }

        public DataTable GetDistinct(string column)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = $"SELECT DISTINCT {column} FROM Crops ORDER BY {column}";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }

            return dt;
        }
    }
}

