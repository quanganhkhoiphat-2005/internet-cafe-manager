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
    public partial class frmGiaiPhap : Form
    {
        public frmGiaiPhap()
        {
            InitializeComponent();
        }
        private void resetValue()
        {
            txtMaGiaiPhap.Text = "";
            txtTenGiaiPhap.Text = "";
        }
        private void LoadDataGridView()
        {
            try
            {
                dgvGiaiPhap.DataSource = Functions.GetDataToTable("SELECT * FROM GiaiPhap");
                dgvGiaiPhap.Columns[0].HeaderText = "Mã giải pháp";
                dgvGiaiPhap.Columns[1].HeaderText = "Tên giải pháp";
                dgvGiaiPhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvGiaiPhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaGiaiPhap.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaGiaiPhap.Text == "")
            {
                MessageBox.Show("Chưa nhập mã giải pháp", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtTenGiaiPhap.Text == "")
            {
                MessageBox.Show("Chưa nhập tên giải pháp", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Functions.CheckKey("SELECT * FROM GiaiPhap WHERE MaGiaiPhap = N'" + txtMaGiaiPhap.Text.Trim() + "'") != null)
            {
                MessageBox.Show("Mã giải pháp đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sql = "INSERT INTO GiaiPhap(MaGiaiPhap, TenGiaiPhap) VALUES(N'" +
                         txtMaGiaiPhap.Text.Trim() + "', N'" + txtTenGiaiPhap.Text.Trim() + "')";
            if (Functions.RunSql(sql))
            {
                MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaGiaiPhap.Text == "")
            {
                MessageBox.Show("Hãy chọn mã giải pháp để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtTenGiaiPhap.Text == "")
            {
                MessageBox.Show("Chưa nhập tên giải pháp", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sql = "UPDATE GiaiPhap SET TenGiaiPhap = N'" + txtTenGiaiPhap.Text.Trim() +
                         "' WHERE MaGiaiPhap = N'" + txtMaGiaiPhap.Text.Trim() + "'";
            if (Functions.RunSql(sql))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaGiaiPhap.Text == "")
            {
                MessageBox.Show("Hãy chọn mã giải pháp để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa giải pháp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM GiaiPhap WHERE MaGiaiPhap = N'" + txtMaGiaiPhap.Text.Trim() + "'";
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
            txtMaGiaiPhap.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void frmGiaiPhap_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
        private void dgvGiaiPhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaGiaiPhap.Text = dgvGiaiPhap.CurrentRow.Cells[0].Value.ToString();
            txtTenGiaiPhap.Text = dgvGiaiPhap.CurrentRow.Cells[1].Value.ToString();
        }
    }
}
