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
    public partial class frmTinhTrang : Form
    {
        public frmTinhTrang()
        {
            InitializeComponent();
        }
        private void frmTinhTrang_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            DataTable dt = Functions.GetDataToTable("SELECT * FROM TinhTrang");
            dgvTinhTrang.DataSource = dt;
            dgvTinhTrang.Columns[0].HeaderText = "Mã tình trạng";
            dgvTinhTrang.Columns[1].HeaderText = "Tên tình trạng";
            dgvTinhTrang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTinhTrang.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 13);
        }
        private void dgvTinhTrang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaTinhTrang.Text = dgvTinhTrang.CurrentRow.Cells[0].Value.ToString();
            txtTenTinhTrang.Text = dgvTinhTrang.CurrentRow.Cells[1].Value.ToString();
        }
        private void resetValue()
        {
            txtMaTinhTrang.Text = string.Empty;
            txtTenTinhTrang.Text = string.Empty;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaTinhTrang.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaTinhTrang.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if(txtMaTinhTrang.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập mã tình trạng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(Functions.CheckKey("SELECT * FROM TinhTrang WHERE MaTinhTrang = N'" + txtMaTinhTrang.Text.Trim() + "'") != null)
            {
                MessageBox.Show("Mã tình trạng đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenTinhTrang.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập tên tình trạng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string inserCommand = "INSERT INTO TinhTrang (MaTinhTrang, TenTinhTrang) VALUES(" + 
                "N'" + txtMaTinhTrang.Text + "', N'" + txtTenTinhTrang.Text + "')";
            if (Functions.RunSql(inserCommand))
            {
                MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTinhTrang.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaTinhTrang.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                if (txtMaTinhTrang.Text.Equals("TT01") || txtMaTinhTrang.Text.Equals("TT02"))
                {
                    MessageBox.Show("Dữ liệu cố định, không thể sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            if (txtTenTinhTrang.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập tên tình trạng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string updateCommand = "UPDATE TinhTrang SET TenTinhTrang = N'" + txtTenTinhTrang.Text.Trim() + "' WHERE " +
                "MaTinhTrang = N'" + txtMaTinhTrang.Text + "'";
            if (Functions.RunSql(updateCommand))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if(dgvTinhTrang.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if(txtMaTinhTrang.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                if(txtMaTinhTrang.Text.Equals("TT01") || txtMaTinhTrang.Text.Equals("TT02"))
                {
                    MessageBox.Show("Dữ liệu cố định, không thể xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tình trạng có mã " + txtMaTinhTrang.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string deleteCommand = "DELETE FROM TinhTrang WHERE MaTinhTrang = N'" + txtMaTinhTrang.Text.Trim() + "'";
            if (result == DialogResult.Yes)
            {
                if (Functions.RunDelSql(deleteCommand))
                {
                    MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
    }
}
