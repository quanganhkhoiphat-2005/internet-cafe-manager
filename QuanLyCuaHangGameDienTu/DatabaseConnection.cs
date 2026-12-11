using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangGameDienTu
{
    internal class DatabaseConnection
    {
        private static string connectionString = "Data Source=LAPTOP-V1OBBOG0;" +
            "Initial Catalog=C#_QLCHGame;Integrated Security=True;Encrypt=False";
        private static SqlConnection conn;
        public static void Connect()
        {
            try
            {
                conn = new SqlConnection(connectionString);
                conn.Open();
            }
            catch (SqlException e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public static void CloseConnection()
        {
            try
            {
                if (conn != null)
                {
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        conn.Close();
                    }
                }
            }
            catch (SqlException e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public static SqlConnection GetConnection()
        {
            return conn;
        }
    }
}
