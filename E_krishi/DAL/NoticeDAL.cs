using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_krishi.DAL
{
    class NoticeDAL
    {
        private string connStr = "Data Source=localhost;Initial Catalog=E_Krishi_DB;Integrated Security=True";

        public bool InsertNotice(string title, string message, string createdBy)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Notices (Title, Message, CreatedBy) VALUES (@Title, @Message, @CreatedBy)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Message", message);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAllNotices()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT Title, Message, CreatedBy, CreatedAt FROM Notices ORDER BY CreatedAt DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            return dt;
        }
    }
}
