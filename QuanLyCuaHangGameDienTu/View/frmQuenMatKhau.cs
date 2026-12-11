using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmQuenMatKhau : Form
    {
        public frmQuenMatKhau()
        {
            InitializeComponent();
        }
        private void btnDangKi_Click(object sender, EventArgs e)
        {
            string txtUsername1 = txtTaiKhoan.Text.Trim();
            string sql = "Select COUNT(*) From TaiKhoan where TenTaiKhoan COLLATE Latin1_General_CS_AS =@username";
            string sql1 = "Select MatKhau from TaiKhoan where TenTaiKhoan COLLATE Latin1_General_CS_AS =@username";
            DatabaseConnection.Connect();
            SqlCommand sqlCommand = new SqlCommand(sql, DatabaseConnection.GetConnection());
            try
            {
                sqlCommand.Parameters.AddWithValue("@username", txtUsername1);

                int userCount = (int)sqlCommand.ExecuteScalar();
                if (userCount > 0)
                {
                    SqlCommand sqlCommand1 = new SqlCommand(sql1, DatabaseConnection.GetConnection());
                    sqlCommand1.Parameters.AddWithValue("@username", txtUsername1);
                    object matkhau = sqlCommand1.ExecuteScalar();
                    if (matkhau != null)
                    {
                        lbKetQua.Text = "Kết Quả: Mật khẩu của bạn là: " + matkhau.ToString();
                    }
                }
                else
                {
                    lbKetQua.Text = "Kết Quả:Tài Khoản của bạn không tồn tại";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
