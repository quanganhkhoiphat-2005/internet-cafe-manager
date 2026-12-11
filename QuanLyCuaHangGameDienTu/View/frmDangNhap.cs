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
using QuanLyCuaHangGameDienTu.View;

namespace QuanLyCuaHangGameDienTu
{
    public partial class frmDangNhap : Form
    {
        bool trangthai = false;
        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = '●';//mặc định txtpassword sẽ hiển thị dấu chấm tròn khi mở form lên
            pictureeye.Image = Properties.Resources.hide; // ban đầu hiển thị hình ảnh mắt ẩn mật khẩu

        }
        private void pictureeye_Click(object sender, EventArgs e)
        {
            if (!trangthai)
            {
                txtMatKhau.UseSystemPasswordChar = true;
                pictureeye.Image = Properties.Resources.eye;
                trangthai = true;

            }
            else
           if (trangthai)
            {
                txtMatKhau.UseSystemPasswordChar = false;
                pictureeye.Image = Properties.Resources.hide;
                trangthai = false;

            }

        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {


            String Username = txtTaiKhoan.Text.Trim();
            String Password = txtMatKhau.Text.Trim();
            String sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenTaiKhoan COLLATE Latin1_General_CS_AS =@username AND MatKhau COLLATE Latin1_General_CS_AS =@password"; // kiểm  tra có đúng vs điều kiện và collate phân biệt chữ hoa và thường
            DatabaseConnection.Connect();
            SqlCommand sqlCommand = new SqlCommand(sql, DatabaseConnection.GetConnection());

            try
            {
                sqlCommand.Parameters.AddWithValue("@username", Username);
                sqlCommand.Parameters.AddWithValue("@password", Password);
                int userCount = (int)sqlCommand.ExecuteScalar();
                if (userCount > 0)
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    String select = "SELECT TenTaiKhoan, MaNV FROM TaiKhoan WHERE TenTaiKhoan = '" + Username + "'";
                    DataTable dt = Functions.GetDataToTable(select);
                    if (dt.Rows.Count == 1)
                    {
                        
                        String maNV = dt.Rows[0][1].ToString();
                        frmMain frmMain = new frmMain(Username, maNV);
                        this.Hide();
                        frmMain.ShowDialog();
                        this.Close();
                    }                       
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối : " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnQuenMatKhau_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmQuenMatKhau frmQuenMatKhau = new frmQuenMatKhau();
            frmQuenMatKhau.ShowDialog();
        }

        private void RightPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LeftPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
