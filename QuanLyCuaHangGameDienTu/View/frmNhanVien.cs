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
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
        }
        public void reset()
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            txtDiaChi.Text = "";
            maskNamSinh.Text = "";
            txtDiaChi.Text = "";
            cbGioiTinh.SelectedIndex = -1;
        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            String sql1 = "SELECT nv.MaNV,nv.TenNV,nv.GioiTinh,nv.DiaChi,nv.NamSinh,ctcl.MaCaLam  FROM NhanVien nv INNER JOIN ChiTietCaLam ctcl ON nv.MaNV = ctcl.MaNV";
            dgvNhanVien.DataSource = Functions.GetDataToTable(sql1);
            cbGioiTinh.Items.Clear();
            cbGioiTinh.Items.Add("Nam");
            cbGioiTinh.Items.Add("Nữ");
            cbGioiTinh.Items.Add("Khác");
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            txtMaNV.Enabled = true;
            dgvNhanVien.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvNhanVien.Columns[0].HeaderText = "Mã Nhân Viên";
            dgvNhanVien.Columns[1].HeaderText = "Tên Nhân Viên";
            dgvNhanVien.Columns[2].HeaderText = "Giới Tính";
            dgvNhanVien.Columns[3].HeaderText = "Địa Chỉ";
            dgvNhanVien.Columns[4].HeaderText = "Năm Sinh";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaNV.ReadOnly = false;
            reset();
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvNhanVien.Rows.Count > 0)
            {
                txtMaNV.Text = dgvNhanVien.CurrentRow.Cells[0].Value.ToString();
                txtTenNV.Text = dgvNhanVien.CurrentRow.Cells[1].Value.ToString();
                cbGioiTinh.Text = dgvNhanVien.CurrentRow.Cells[2].Value.ToString();
                txtDiaChi.Text = dgvNhanVien.CurrentRow.Cells[3].Value.ToString();
                object cellValue = dgvNhanVien.CurrentRow.Cells[4].Value;
                if (cellValue != null && DateTime.TryParse(cellValue.ToString(), out DateTime ngaySinh))
                {
                    maskNamSinh.Text = ngaySinh.ToString("dd/MM/yyyy");
                }
                else
                {
                    maskNamSinh.Text = "";
                }

            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                String TenNV = txtTenNV.Text.Trim();
                if (TenNV == "")
                {
                    MessageBox.Show("Bạn chưa nhập tên nhân viên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                String Diachi = txtDiaChi.Text.Trim();
                if (Diachi == "")
                {
                    MessageBox.Show("Bạn chưa nhập địa chỉ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string GioiTinh = cbGioiTinh.Text.Trim(); ;
                if (GioiTinh =="")
                {
                    MessageBox.Show("Hãy chọn giới tính để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime Namsinh;
                if (!DateTime.TryParseExact(maskNamSinh.Text.Trim(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out Namsinh))
                {
                    MessageBox.Show("Định dạng ngày sinh không hợp lệ. Vui lòng nhập theo định dạng dd/MM/yyyy.");
                    return;
                }
                try
                {
                    String sql = "UPDATE NhanVien SET TenNV = N'" + TenNV +
                         "', DiaChi = N'" + Diachi +
                         "', NamSinh = '" + Namsinh +
                         "', GioiTinh = N'" + GioiTinh +
                         "' WHERE MaNV = N'" + txtMaNV.Text.Trim() + "'";

                    if (Functions.RunSql(sql))
                    {
                        String sql1 = " select * from NhanVien";
                        MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvNhanVien.DataSource = Functions.GetDataToTable(sql1);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để xoá", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {

                try
                {
                    string manhanvien = txtMaNV.Text.Trim();
                    if (manhanvien == "")
                    {
                        MessageBox.Show("Hãy nhập mã nhân viên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        String sql = "delete from NhanVien where MaNV ='" + txtMaNV.Text.Trim() + "'";
                        if (Functions.RunDelSql(sql))
                        {
                            String sql1 = " select * from NhanVien";
                            MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvNhanVien.DataSource = Functions.GetDataToTable(sql1);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            reset();
            txtMaNV.ReadOnly = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

            String MaNV = txtMaNV.Text.Trim();
            String TenNV = txtTenNV.Text.Trim();
            String Diachi = txtDiaChi.Text.Trim();
            string GioiTinh = cbGioiTinh.Text.Trim();
            DateTime Namsinh;
            if (!DateTime.TryParseExact(maskNamSinh.Text.Trim(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out Namsinh))
            {
                MessageBox.Show("Định dạng ngày sinh không hợp lệ. Vui lòng nhập theo định dạng dd/MM/yyyy.");
                return;
            }
            if (TenNV == "")
            {
                MessageBox.Show("Bạn chưa nhập tên nhân viên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (GioiTinh == "")
            {
                MessageBox.Show("Bạn chưa nhập giới tính", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Diachi == "")
            {
                MessageBox.Show("Bạn chưa nhập địa chỉ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Namsinh == null)
            {
                MessageBox.Show("Bạn chưa nhập năm sinh", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MaNV == "")
            {
                MessageBox.Show("Bạn chưa nhập mã nhân viên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlCheck = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @MaNV";
            SqlCommand sqlCommand = new SqlCommand(sqlCheck, DatabaseConnection.GetConnection());
            try
            {
                sqlCommand.Parameters.AddWithValue("@MaNV", MaNV);
                int userCount = (int)sqlCommand.ExecuteScalar();
                if (userCount > 0)
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                String sql = "insert into NhanVien(MaNV,TenNV,GioiTinh,DiaChi,NamSinh) values(N'" + MaNV + "',N'" + TenNV + "',N'" + GioiTinh + "',N'" + Diachi + "','" + Namsinh + "')";
                if (Functions.RunSql(sql))
                {
                    String sql1 = " select * from NhanVien";
                    MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvNhanVien.DataSource = Functions.GetDataToTable(sql1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiemNhanVien frmTimKiemNhanVien = new frmTimKiemNhanVien();
            frmTimKiemNhanVien.ShowDialog();
        }
    }
}
