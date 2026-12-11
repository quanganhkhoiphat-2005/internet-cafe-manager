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
    public partial class frmPhongChoi : Form
    {
        int thaotac = 0;
        float donGia;
        public frmPhongChoi()
        {
            InitializeComponent();
        }
        private void frmPhongChoi_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            string selectCommand = "SELECT p.MaPhong, p.TenPhong, p.LoaiPhong, p.SoMay, d.DonGiaThueGio FROM " +
                        "Phong p INNER JOIN DonGia d ON p.MaPhong = d.MaPhong";
            DataTable tblPhongChoi = Functions.GetDataToTable(selectCommand);
            dgvPhongChoi.DataSource = tblPhongChoi;
            dgvPhongChoi.Columns[0].HeaderText = "Mã phòng";
            dgvPhongChoi.Columns[1].HeaderText = "Tên phòng";
            dgvPhongChoi.Columns[2].HeaderText = "Loại phòng";
            dgvPhongChoi.Columns[3].HeaderText = "Số máy";
            dgvPhongChoi.Columns[4].HeaderText = "Đơn giá thuê giờ";

            dgvPhongChoi.Columns[0].Width = 120;
            dgvPhongChoi.Columns[1].Width = 150;
            dgvPhongChoi.Columns[2].Width = 250;
            dgvPhongChoi.Columns[3].Width = 120;
            dgvPhongChoi.Columns[4].Width = 150;

        }
        private void dgvPhongChoi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaPhong.Text = dgvPhongChoi.CurrentRow.Cells[0].Value.ToString();
            txtTenPhong.Text = dgvPhongChoi.CurrentRow.Cells[1].Value.ToString();
            txtLoaiPhong.Text = dgvPhongChoi.CurrentRow.Cells[2].Value.ToString();
            if (thaotac == 0)
                txtSoMay.Text = dgvPhongChoi.CurrentRow.Cells[3].Value.ToString();
            txtDonGiaThueGio.Text = dgvPhongChoi.CurrentRow.Cells[4].Value.ToString();
            donGia = float.Parse(txtDonGiaThueGio.Text);
        }
        private void resetValue()
        {
            txtMaPhong.Text = string.Empty;
            txtTenPhong.Text = string.Empty;
            txtLoaiPhong.Text = string.Empty;
            txtSoMay.Text = "0";
            txtDonGiaThueGio.Text = string.Empty;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaPhong.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
            thaotac = 1;
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaPhong.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            thaotac = 0;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaPhong.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập mã phòng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Functions.CheckKey("SELECT * FROM Phong WHERE MaPhong = N'" + txtMaPhong.Text + "'") != null)
            {
                MessageBox.Show("Mã phòng đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenPhong.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập tên phòng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtLoaiPhong.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập loại phòng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtDonGiaThueGio.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập đơn giá thuê giờ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                float donGia;
                if (float.TryParse(txtDonGiaThueGio.Text, out donGia) == false)
                {
                    MessageBox.Show("Đơn giá thuê giờ không hợp lệ, vui lòng nhập lại",
                        "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            string insertPhong = "INSERT INTO Phong(MaPhong, TenPhong, LoaiPhong, SoMay) VALUES" +
                "(N'" + txtMaPhong.Text.Trim() + "', N'" + txtTenPhong.Text.Trim() + "', N'" + txtLoaiPhong.Text.Trim() + "', 0)";
            string insertDonGia = "INSERT INTO DonGia(MaPhong, DonGiaThueGio) VALUES" +
                "(N'" + txtMaPhong.Text + "', " + float.Parse(txtDonGiaThueGio.Text) + ")";
            if (Functions.RunSql(insertPhong))
            {
                if (Functions.RunSql(insertDonGia))
                {
                    MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPhongChoi.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaPhong.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenPhong.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập tên phòng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtLoaiPhong.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập loại phòng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtDonGiaThueGio.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập đơn giá thuê giờ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                float donGia;
                if (float.TryParse(txtDonGiaThueGio.Text, out donGia) == false)
                {
                    MessageBox.Show("Đơn giá thuê giờ không hợp lệ, vui lòng nhập lại",
                        "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            string updatePhong = "UPDATE Phong SET TenPhong = N'" + txtTenPhong.Text.Trim() + "', LoaiPhong = N'"
                + txtLoaiPhong.Text.Trim() + "', SoMay = " + Int32.Parse(txtSoMay.Text) +
                " WHERE MaPhong = N'" + txtMaPhong.Text + "'";
            string updateDonGia = "UPDATE DonGia SET DonGiaThueGio = " + float.Parse(txtDonGiaThueGio.Text) +
                " WHERE MaPhong = N'" + txtMaPhong.Text + "'";
            if (Functions.RunSql(updatePhong) && Functions.RunSql(updateDonGia))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhongChoi.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaPhong.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa phòng có mã " + txtMaPhong.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string deletePhong = "DELETE FROM Phong WHERE MaPhong = N'" + txtMaPhong.Text + "'";
            string deleteDonGia = "DELETE FROM DonGia WHERE MaPhong = N'" + txtMaPhong.Text + "'";
            string insertDonGia = "INSERT INTO DonGia(MaPhong, DonGiaThueGio) VALUES" +
                "(N'" + txtMaPhong.Text + "', " + donGia + ")";
            if (result == DialogResult.Yes)
            {

                if (Functions.RunDelSql(deleteDonGia))
                {
                    if (Functions.RunDelSql(deletePhong))
                    {
                        MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataGridView();
                        resetValue();
                    }
                    else
                    {
                        Functions.RunSql(insertDonGia); 
                        //thêm lại đơn giá theo mã phòng nếu không xóa được phòng (do dữ liệu đang đc sử dụng)
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiemPhongChoi frmTimKiemPhongChoi = new frmTimKiemPhongChoi();
            frmTimKiemPhongChoi.ShowDialog();
        }

        private void dgvPhongChoi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
