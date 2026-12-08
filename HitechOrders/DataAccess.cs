using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HitechOrders
{
    public class DataAccess
    {
        //я взял строку подключения из App.config
        private static string connString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        //это метод для выполнения SELECT-запросов для возрата таблиц
        public static DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        //метод для выполнения INSERT, UPDATE, DELETE возращает количество затронутых строкк
        public static int ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

