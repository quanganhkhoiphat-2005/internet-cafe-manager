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
    public partial class frmTimKiemBaoTri : Form
    {
        public frmTimKiemBaoTri()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void LoadDataGridView()
        {
            try
            {
                dgvBaoTri.DataSource = Functions.GetDataToTable("SELECT * FROM BaoTri");
                dgvBaoTri.Columns[0].HeaderText = "Mã bảo trì";
                dgvBaoTri.Columns[1].HeaderText = "Mã nhà bảo trì";
                dgvBaoTri.Columns[2].HeaderText = "Mã nguyên nhân";
                dgvBaoTri.Columns[3].HeaderText = "Mã giải pháp";
                dgvBaoTri.Columns[4].HeaderText = "Ngày bảo trì";
                dgvBaoTri.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvBaoTri.Columns[5].HeaderText = "Tổng chi phí";
                dgvBaoTri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBaoTri.SelectionMode = DataGridViewSelectionMode.CellSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void resetValue()
        {
            txtMaBaoTri.Text = "";
            cbMaNhaBT.Text = "";
            cbMaNguyenNhan.Text = "";
            cbMaGiaiPhap.Text = "";
            txtTongChiPhi.Text = "";
            maskNgayBT.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void dgvBaoTri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBaoTri.Rows[e.RowIndex];
                txtMaBaoTri.Text = row.Cells[0].Value.ToString();
                cbMaNhaBT.Text = row.Cells[1].Value.ToString();
                cbMaNguyenNhan.Text = row.Cells[2].Value.ToString();
                cbMaGiaiPhap.Text = row.Cells[3].Value.ToString();
                maskNgayBT.Text = Convert.ToDateTime(row.Cells[4].Value).ToString("dd/MM/yyyy");
                txtTongChiPhi.Text = row.Cells[5].Value.ToString();

            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (txtMaBaoTri.Text.Trim() == "")
            {
                MessageBox.Show("Bạn cần nhập mã bảo trì để tìm!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sql = "SELECT * FROM BaoTri WHERE MaBaoTri LIKE N'%" + txtMaBaoTri.Text.Trim() + "%'";
            DataTable dt = Functions.GetDataToTable(sql);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy bản ghi nào!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dgvBaoTri.DataSource = dt;
                dgvBaoTri.Columns[0].HeaderText = "Mã bảo trì";
                dgvBaoTri.Columns[1].HeaderText = "Mã nhà bảo trì";
                dgvBaoTri.Columns[2].HeaderText = "Mã nguyên nhân";
                dgvBaoTri.Columns[3].HeaderText = "Mã giải pháp";
                dgvBaoTri.Columns[4].HeaderText = "Ngày bảo trì";
                dgvBaoTri.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvBaoTri.Columns[5].HeaderText = "Tổng chi phí";
            }
        }

        private void btnHuyTimKiem_Click(object sender, EventArgs e)
        {
            LoadDataGridView();
            resetValue();
            MessageBox.Show("Đã hủy kết quả tìm kiếm, hiển thị lại toàn bộ danh sách.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmTimKiemBaoTri_Load(object sender, EventArgs e)
        {

        }
    }
}
