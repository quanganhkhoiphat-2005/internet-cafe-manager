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
    public partial class frmTimKiemPhongChoi : Form
    {
        public frmTimKiemPhongChoi()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql = "select Phong.MaPhong, TenPhong, LoaiPhong, SoMay, DonGiaThueGio from Phong inner join DonGia on Phong.MaPhong = DonGia.MaPhong where 1=1";
            if (txtMaPhong.Text != "")
            {
                sql += " and Phong.MaPhong LIKE N'%" + txtMaPhong.Text.Trim() + "%'";
            }
            if (txtTenPhong.Text != "")
            {
                sql += " and TenPhong LIKE N'%" + txtTenPhong.Text.Trim() + "%'";
            }
            if (txtLoaiPhong.Text != "")
            {
                sql += " and LoaiPhong LIKE N'%" + txtLoaiPhong.Text.Trim() + "%'";
            }
            if (txtSoMay.Text != "")
            {
                sql += " and SoMay LIKE N'%" + txtSoMay.Text.Trim() + "%'";
            }
            if (txtDonGiaThueGio.Text != "")
            {
                sql += " and DonGiaThueGio LIKE N'%" + txtDonGiaThueGio.Text.Trim() + "%'";
            }
            if (Functions.GetDataToTable(sql).Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu nào phù hợp với điều kiện tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            LoadDatatoGridview(sql);
            Clear();
        }

        private void btnHuyTimKiem_Click(object sender, EventArgs e)
        {
            Clear();
            string sql = "select Phong.MaPhong, TenPhong, LoaiPhong, SoMay, DonGiaThueGio from Phong inner join DonGia on Phong.MaPhong = DonGia.MaPhong";
            LoadDatatoGridview(sql);
        }

        private void LoadDatatoGridview(string sql)
        {

            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvPhongChoi.DataSource = dt;
            dgvPhongChoi.Columns[0].HeaderText = "Mã phòng";
            dgvPhongChoi.Columns[1].HeaderText = "Tên phòng";
            dgvPhongChoi.Columns[2].HeaderText = "Loại phòng";
            dgvPhongChoi.Columns[3].HeaderText = "Số máy";
            dgvPhongChoi.Columns[4].HeaderText = "Đơn giá thuê giờ";
            dgvPhongChoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


        }
        private void Clear()
        {
            txtTenPhong.Text = "";
            txtSoMay.Text = "";
            txtDonGiaThueGio.Text = "";
            txtMaPhong.Text = "";
            txtLoaiPhong.Text = "";
        }

        private void frmTimKiemPhongChoi_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            string sql = "select Phong.MaPhong, TenPhong, LoaiPhong, SoMay, DonGiaThueGio from Phong inner join DonGia on Phong.MaPhong = DonGia.MaPhong";
            LoadDatatoGridview(sql);
        }
    }
}
