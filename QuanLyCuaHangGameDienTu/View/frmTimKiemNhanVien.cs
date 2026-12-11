using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmTimKiemNhanVien : Form
    {
        public frmTimKiemNhanVien()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnHuyTimKiem_Click(object sender, EventArgs e)
        {
            reset();
            dgvNhanVien.DataSource = null;
            dgvNhanVien.Rows.Clear();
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

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql;
            // - !string.IsNullOrWhiteSpace(ngaySinhText): chuỗi không rỗng, không chỉ toàn khoảng trắng
            // - ngaySinhText != "  /  /": chuỗi không phải giá trị mặc định rỗng của MaskedTextBox ngày sinh
            bool daNhapNgay = maskNamSinh.Text != "  /  /";
            bool isNgayHopLe = DateTime.TryParseExact(maskNamSinh.Text.Trim(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime Namsinh);
            if (txtMaNV.Text.Trim() == "" && txtTenNV.Text.Trim() == "" && !daNhapNgay && cbGioiTinh.Text.Trim() == "" && txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Hãy nhập một điều kiện tìm kiếm!!!", "Yêu cầu ...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (daNhapNgay)
            {
                if(!isNgayHopLe)
                {
                    MessageBox.Show("Ngày sinh không đúng định dạng dd/MM/yyyy!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            sql = "select * from NhanVien where 1=1";
            if (txtMaNV.Text.Trim() != "")
            {
                sql += " and MaNV like N'%" + txtMaNV.Text.Trim() + "%'";
            }
            if (txtTenNV.Text.Trim() != "")
            {
                sql += " and TenNV like N'%" + txtTenNV.Text.Trim() + "%'";
            }
            if (cbGioiTinh.Text.Trim() != "")
            {
                sql += " and GioiTinh like N'%" + cbGioiTinh.Text.Trim() + "%'";
            }
            if (isNgayHopLe)
            {
                sql += " and NamSinh = '" + Namsinh.ToString("yyyy-MM-dd") + "'";
            }
            if (txtDiaChi.Text.Trim() != "")
            {
                sql += " and DiaChi like N'%" + txtDiaChi.Text.Trim() + "%'";
            }

            if (Functions.GetDataToTable(sql).Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu nào phù hợp với điều kiện tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
                dgvNhanVien.DataSource = Functions.GetDataToTable(sql);
                dgvNhanVien.Columns[0].HeaderText = "Mã Nhân Viên";
                dgvNhanVien.Columns[1].HeaderText = "Tên Nhân Viên";
                dgvNhanVien.Columns[2].HeaderText = "Giới Tính";
                dgvNhanVien.Columns[3].HeaderText = "Địa Chỉ";
                dgvNhanVien.Columns[4].HeaderText = "Năm Sinh";
               dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                reset();
                dgvNhanVien.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
         
        }

        private void frmTimKiemNhanVien_Load(object sender, EventArgs e)
        {
            cbGioiTinh.Items.Clear();
            cbGioiTinh.Items.Add("Nam");
            cbGioiTinh.Items.Add("Nữ");
            cbGioiTinh.Items.Add("Khác");
        }

        private void maskNamSinh_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbGioiTinh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void maskNamSinh_MaskInputRejected_1(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
