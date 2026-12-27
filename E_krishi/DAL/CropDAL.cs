using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using E_krishi.Models;
using E_Krishi.Models;

namespace E_Krishi.DAL
{
    public class CropDAL
    {
        private static string connectionString = "Data Source=localhost;Initial Catalog=E_Krishi_DB;Integrated Security=True";

        public static bool InsertCrop(Crop crop)
        {


            {
                SqlConnection conn = new SqlConnection(connectionString);
                string query = @"INSERT INTO Crops (FarmerPhone, CropName, Season, LandArea, SeedType, CultivationTips, EstimatedYield, EstimatedCost, EntryDate)
                             VALUES (@FarmerPhone, @CropName, @Season, @LandArea, @SeedType, @CultivationTips ,@EstimatedYield, @EstimatedCost, @EntryDate)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FarmerPhone", crop.FarmerPhone);
                cmd.Parameters.AddWithValue("@CropName", crop.CropName);
                cmd.Parameters.AddWithValue("@Season", crop.Season);
                cmd.Parameters.AddWithValue("@LandArea", crop.LandArea);
                cmd.Parameters.AddWithValue("@SeedType", crop.SeedType);
                cmd.Parameters.AddWithValue("@CultivationTips", crop.CultivationTips);
                cmd.Parameters.AddWithValue("@EstimatedYield", crop.EstimatedYield);
                cmd.Parameters.AddWithValue("@EstimatedCost", crop.EstimatedCost);
                cmd.Parameters.AddWithValue("@EntryDate", crop.EntryDate);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
            public static DataTable GetCropsByFarmer(string farmerPhone)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT * FROM Crops WHERE FarmerPhone = @FarmerPhone";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FarmerPhone", farmerPhone);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public static bool DeleteCrop(int cropId)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "DELETE FROM Crops WHERE CropID = @CropID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CropID", cropId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
        public static bool UpdateCrop(Crop crop)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = @"UPDATE Crops SET CropName = @CropName, Season = @Season,
                             LandArea = @LandArea, SeedType = @SeedType, CultivationTips = @CultivationTips
                             WHERE CropID = @CropID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CropName", crop.CropName);
            cmd.Parameters.AddWithValue("@Season", crop.Season);
            cmd.Parameters.AddWithValue("@LandArea", crop.LandArea);
            cmd.Parameters.AddWithValue("@SeedType", crop.SeedType);
            cmd.Parameters.AddWithValue("@CultivationTips", crop.CultivationTips);
            cmd.Parameters.AddWithValue("@CropID", crop.CropID);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
    }

