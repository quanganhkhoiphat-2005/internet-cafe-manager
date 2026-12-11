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
    public partial class frmChip : Form
    {
        public frmChip()
        {
            InitializeComponent();
        }

        private void dgvChip_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvChip.Rows.Count > 0)
            {
                txtMaChip.Text = dgvChip.CurrentRow.Cells[0].Value.ToString();
                txtTenChip.Text = dgvChip.CurrentRow.Cells[1].Value.ToString();
                //txtMaChip.Enabled = false;
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenChip.Text = "";
            txtMaChip.Text = "";
            txtMaChip.Enabled = true;
            txtMaChip.ReadOnly = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvChip.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaChip.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenChip.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên chip", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql = "Update Chip set TenChip=N'" + txtTenChip.Text.Trim() + "' where MaChip = '" + txtMaChip.Text.Trim() + "'";
            if (Functions.RunSql(sql) == false)
            {
                return;
            }
            LoadDatatoGridView();
            MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChip.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaChip.Text == "")
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa Chip có mã " + txtMaChip.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string sql = "Delete from Chip where MaChip ='" + txtMaChip.Text + "'";
            if(result == DialogResult.Yes)
            {
                if (Functions.RunDelSql(sql) == false)
                {
                    return;
                }
                LoadDatatoGridView();
                MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clear();
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaChip.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mã chip", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenChip.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên chip", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "Insert into Chip values(N'" + txtMaChip.Text.Trim() + "',N'" + txtTenChip.Text.Trim() + "')";
            string sqlCheck = "SELECT MaChip FROM Chip WHERE MaChip = N'" + txtMaChip.Text.Trim() + "'";
            object result = Functions.CheckKey(sqlCheck);
            if (result != null)
            {
                MessageBox.Show("Mã chip đã tồn tại!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSql(sql);
            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDatatoGridView();
            clear();
        }
        private void clear()
        {
            txtTenChip.Text = "";
            txtMaChip.Text = "";
            txtMaChip.Enabled = false;
            txtMaChip.ReadOnly = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }
        private void LoadDatatoGridView()
        {
            string sql = "Select * from Chip";
            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvChip.DataSource = dt;
            dgvChip.Columns[0].HeaderText = "Mã Chip";
            dgvChip.Columns[1].HeaderText = "Tên Chip";
        }
        private void frmChip_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDatatoGridView();
            dgvChip.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
