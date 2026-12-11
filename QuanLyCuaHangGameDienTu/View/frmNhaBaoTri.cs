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
    public partial class frmNhaBaoTri : Form
    {
        public frmNhaBaoTri()
        {
            InitializeComponent();
        }
        private void LoadDataGridView()
        {
            try
            {
                dgvNhaBaoTri.DataSource = Functions.GetDataToTable("SELECT * FROM NhaBaoTri");
                dgvNhaBaoTri.Columns[0].HeaderText = "Mã nhà bảo trì";
                dgvNhaBaoTri.Columns[1].HeaderText = "Tên nhà bảo trì";
                dgvNhaBaoTri.Columns[2].HeaderText = "Địa chỉ";
                dgvNhaBaoTri.Columns[3].HeaderText = "Số điện thoại";
                dgvNhaBaoTri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNhaBaoTri.SelectionMode = DataGridViewSelectionMode.CellSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }

        }
        private void resetValue()
        {
            txtMaNhaBT.Text = string.Empty;
            txtTenNhaBT.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            maskSDT.Text = string.Empty;
        }
        private void dgvNhaBaoTri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaNhaBT.Text = dgvNhaBaoTri.CurrentRow.Cells[0].Value.ToString();
            txtTenNhaBT.Text = dgvNhaBaoTri.CurrentRow.Cells[1].Value.ToString();
            txtDiaChi.Text = dgvNhaBaoTri.CurrentRow.Cells[2].Value.ToString();
            maskSDT.Text = dgvNhaBaoTri.CurrentRow.Cells[3].Value.ToString();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaNhaBT.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaNhaBT.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            {
                if (txtMaNhaBT.Text == string.Empty)
                {
                    MessageBox.Show("Chưa nhập mã nhà bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (txtTenNhaBT.Text == string.Empty)
                {
                    MessageBox.Show("Chưa nhập tên nhà bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (txtDiaChi.Text == string.Empty)
                {
                    MessageBox.Show("Chưa nhập địa chỉ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (maskSDT.Text == string.Empty)
                {
                    MessageBox.Show("Chưa nhập số điện thoại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    if (maskSDT.MaskFull == false)
                    {
                        MessageBox.Show("Chưa nhập đủ số điện thoại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                if (Functions.CheckKey("SELECT * FROM NhaBaoTri WHERE MaNhaBaoTri = N'" + txtMaNhaBT.Text.Trim() + "'") != null)
                {
                    MessageBox.Show("Mã nhà bảo trì đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string insert = "INSERT INTO NhaBaoTri(MaNhaBaoTri, TenNhaBaoTri, DiaChi, DienThoai) " +
                 "VALUES(N'" + txtMaNhaBT.Text.Trim() + "', N'" + txtTenNhaBT.Text.Trim() + "', " +
                 "N'" + txtDiaChi.Text.Trim() + "', " +
                 "N'" + maskSDT.Text.Trim() + "')";
                if (Functions.RunSql(insert))
                {
                    MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhaBaoTri.Rows.Count == 0)
            {
                MessageBox.Show("Không còn nhà bảo trì nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaNhaBT.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 mã nhà bảo trì để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenNhaBT.Text == string.Empty)
            {
                MessageBox.Show("Chưa nhập tên nhà bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtDiaChi.Text == string.Empty)
            {
                MessageBox.Show("Chưa nhập địa chỉ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (maskSDT.Text == string.Empty)
            {
                MessageBox.Show("Chưa nhập số điện thoại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if(maskSDT.MaskFull == false)
                {
                    MessageBox.Show("Chưa nhập đủ số điện thoại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            string update = "UPDATE NhaBaoTri SET TenNhaBaoTri = N'" + txtTenNhaBT.Text.Trim() + "', " +
            "DiaChi = N'" + txtDiaChi.Text.Trim() + "', " +
            "DienThoai = N'" + maskSDT.Text.Trim() + "' " +
            "WHERE MaNhaBaoTri = N'" + txtMaNhaBT.Text.Trim() + "'";

            if (Functions.RunSql(update))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhaBaoTri.Rows.Count == 0)
            {
                MessageBox.Show("Không còn nhà bảo trì nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaNhaBT.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 nhà bảo trì để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maNhaBT = txtMaNhaBT.Text;
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà bảo trì có mã " + maNhaBT, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                String delete = "DELETE FROM NhaBaoTRi WHERE MaNhaBaoTri = N'" + maNhaBT + "'";
                if (Functions.RunDelSql(delete))
                {
                    MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
        private void frmNhaBaoTri_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
    }
}
