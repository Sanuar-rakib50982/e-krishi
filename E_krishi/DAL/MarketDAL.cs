using E_krishi.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_krishi.DAL
{
    class MarketDAL
    {
        private string connStr = "Data Source=localhost;Initial Catalog=E_Krishi_DB;Integrated Security=True";

        public bool Insert(Market m)
        {
            SqlConnection conn = new SqlConnection(connStr);
            string query = "INSERT INTO MarketInfo (Phone, CropName, Quantity, SellingPricePerKg, BuyerName) " +
                           "VALUES (@Phone, @CropName, @Quantity, @Price, @Buyer)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Phone", m.Phone);
            cmd.Parameters.AddWithValue("@CropName", m.CropName);
            cmd.Parameters.AddWithValue("@Quantity", m.Quantity);
            cmd.Parameters.AddWithValue("@Price", m.SellingPricePerKg);
            cmd.Parameters.AddWithValue("@Buyer", m.BuyerName);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Market> GetAll(string phone)
        {
            List<Market> list = new List<Market>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM MarketInfo WHERE Phone=@Phone";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Market
                    {
                        Id = (int)reader["Id"],
                        Phone = reader["Phone"].ToString(),
                        CropName = reader["CropName"].ToString(),
                        Quantity = (int)reader["Quantity"],
                        SellingPricePerKg = (decimal)reader["SellingPricePerKg"],
                        BuyerName = reader["BuyerName"].ToString()
                    });
                }
            }
            return list;
        }
    }
}

