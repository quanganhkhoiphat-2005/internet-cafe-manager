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
    public partial class frmNguyenNhan : Form
    {
        public frmNguyenNhan()
        {
            InitializeComponent();
        }
        private void resetValue()
        {
            txtMaNguyenNhan.Text = "";
            txtTenNguyenNhan.Text = "";
        }
        private void LoadDataGridView()
        {
            try
            {
                dgvNguyenNhan.DataSource = Functions.GetDataToTable("SELECT * FROM NguyenNhan");
                dgvNguyenNhan.Columns[0].HeaderText = "Mã nguyên nhân";
                dgvNguyenNhan.Columns[1].HeaderText = "Tên nguyên nhân";
                dgvNguyenNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNguyenNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void dgvNguyenNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaNguyenNhan.Text = dgvNguyenNhan.CurrentRow.Cells[0].Value.ToString();
            txtTenNguyenNhan.Text = dgvNguyenNhan.CurrentRow.Cells[1].Value.ToString();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaNguyenNhan.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaNguyenNhan.Text == "")
            {
                MessageBox.Show("Chưa nhập mã nguyên nhân", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtTenNguyenNhan.Text == "")
            {
                MessageBox.Show("Chưa nhập tên nguyên nhân", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Functions.CheckKey("SELECT * FROM NguyenNhan WHERE MaNguyenNhan = N'" + txtMaNguyenNhan.Text.Trim() + "'") != null)
            {
                MessageBox.Show("Mã nguyên nhân đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "INSERT INTO NguyenNhan(MaNguyenNhan, TenNguyenNhan) VALUES(N'" +
                txtMaNguyenNhan.Text.Trim() + "', N'" + txtTenNguyenNhan.Text.Trim() + "')";
            if (Functions.RunSql(sql))
            {
                MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaNguyenNhan.Text == "")
            {
                MessageBox.Show("Hãy chọn mã nguyên nhân để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtTenNguyenNhan.Text == "")
            {
                MessageBox.Show("Chưa nhập tên nguyên nhân", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sql = "UPDATE NguyenNhan SET TenNguyenNhan = N'" + txtTenNguyenNhan.Text.Trim() +
                         "' WHERE MaNguyenNhan = N'" + txtMaNguyenNhan.Text.Trim() + "'";
            if (Functions.RunSql(sql))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNguyenNhan.Text == "")
            {
                MessageBox.Show("Hãy chọn mã nguyên nhân để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nguyên nhân này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM NguyenNhan WHERE MaNguyenNhan = N'" + txtMaNguyenNhan.Text.Trim() + "'";
                if (Functions.RunDelSql(sql))
                {
                    MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaNguyenNhan.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void frmNguyenNhan_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
    }
}
