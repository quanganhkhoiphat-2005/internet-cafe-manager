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

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmTaiKhoanNV : Form
    {
        public frmTaiKhoanNV()
        {
            InitializeComponent();
        }

        public void clear()
        {
            txtTenDN.Text = "";
            txtMatKhau.Text = "";
            cbMaNV.SelectedIndex = -1;
        }
        private void dgvTaiKhoanNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTaiKhoanNV.Rows.Count > 0)
            {
                txtTenDN.Text = dgvTaiKhoanNV.CurrentRow.Cells[0].Value.ToString();
                txtMatKhau.Text = dgvTaiKhoanNV.CurrentRow.Cells[1].Value.ToString();
                cbMaNV.Text = dgvTaiKhoanNV.CurrentRow.Cells[2].Value.ToString();
            }
        }

        private void frmTaiKhoanNV_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            String sql1 = "select * from TaiKhoan";
            dgvTaiKhoanNV.DataSource = Functions.GetDataToTable(sql1);
            string sql = "SELECT MaNV FROM NhanVien";
            Functions.FillCombo(sql, cbMaNV, "MaNV", "MaNV");
            dgvTaiKhoanNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoanNV.Columns[0].HeaderText = "Tên Đăng Nhập";
            dgvTaiKhoanNV.Columns[1].HeaderText = "Mật Khẩu";
            dgvTaiKhoanNV.Columns[2].HeaderText = "Mã Nhân Viên";

          

        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenDN.ReadOnly = false;
            clear();
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoanNV.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string tendangnhap = txtTenDN.Text.Trim();
                string matkhau = txtMatKhau.Text.Trim();
                string manhanvien = cbMaNV.Text.Trim();
                if (tendangnhap == "")
                {
                    MessageBox.Show("Bạn chưa nhập tên tài khoản", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (cbMaNV.SelectedIndex == -1)
                {
                    MessageBox.Show("Bạn chưa chọn mã nhân viên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (matkhau == "")
                {
                    MessageBox.Show("Bạn chưa nhập mật khẩu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string sql = "UPDATE TaiKhoan set MatKhau = '" + matkhau + "',MaNV='" + manhanvien + "' WHERE TenTaiKhoan = '" + tendangnhap + "'";
                try
                {
                    if (Functions.RunSql(sql))
                    {
                        String sql1 = " select * from TaiKhoan";
                        MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvTaiKhoanNV.DataSource = Functions.GetDataToTable(sql1);
                        clear();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoanNV.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                if (txtTenDN.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn tên tài khoản", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sql = "delete from Taikhoan where TenTaiKhoan = '" + txtTenDN.Text.Trim() + "'";
                    try
                    {

                        if (Functions.RunDelSql(sql))
                        {
                            String sql1 = " select * from TaiKhoan";
                            MessageBox.Show("Xoá thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvTaiKhoanNV.DataSource = Functions.GetDataToTable(sql1);
                            clear();
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
            txtTenDN.ReadOnly = true;
            btnLuu.Enabled = false;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnBoQua.Enabled = false;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tendangnhap = txtTenDN.Text.Trim();
            string matkhau = txtMatKhau.Text.Trim();
            string manhanvien = "";
            if (cbMaNV.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn mã nhân viên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            manhanvien = cbMaNV.SelectedValue.ToString();
            if (tendangnhap == "")
            {
                MessageBox.Show("Tên tài khoản không được để trống", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (matkhau == "")
            {
                MessageBox.Show("Mật khẩu không được để trống", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sqlcheck = "select Count(*) from TaiKhoan where TenTaiKhoan = @tendangnhap";
            SqlCommand sqlCommand = new SqlCommand(sqlcheck, DatabaseConnection.GetConnection());
            try
            {
                sqlCommand.Parameters.AddWithValue("@tendangnhap", tendangnhap);
                int userCount = (int)sqlCommand.ExecuteScalar();
                if (userCount > 0)
                {
                    MessageBox.Show("Tên tài khoản đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string sql = "insert into TaiKhoan(TenTaiKhoan,MatKhau,MaNV) values(N'" + tendangnhap + "',N'" + matkhau + "',N'" + manhanvien + "')";
                if (Functions.RunSql(sql))
                {
                    String sql1 = " select * from TaiKhoan";
                    MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvTaiKhoanNV.DataSource = Functions.GetDataToTable(sql1);
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
