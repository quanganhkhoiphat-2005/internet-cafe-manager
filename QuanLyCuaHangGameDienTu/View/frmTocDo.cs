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
    public partial class frmTocDo : Form
    {
        public frmTocDo()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenTocDo.Text = "";
            txtMaTocDo.Text = "";
            txtMaTocDo.Enabled = true;
            txtMaTocDo.ReadOnly = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTocDo.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaTocDo.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenTocDo.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên tốc độ", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql = "Update TocDo set TenTocDo=N'" + txtTenTocDo.Text.Trim() + "' where MaTocDo = '" + txtMaTocDo.Text.Trim() + "'";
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
            if (dgvTocDo.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaTocDo.Text == "")
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tốc độ có mã " + txtMaTocDo.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string sql = "Delete from TocDo where MaTocDo ='" + txtMaTocDo.Text + "'";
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
            if (txtMaTocDo.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mã tốc độ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenTocDo.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên tốc độ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "Insert into TocDo values(N'" + txtMaTocDo.Text.Trim() + "',N'" + txtTenTocDo.Text.Trim() + "')";
            string sqlCheck = "SELECT MaTocDo FROM TocDo WHERE MaTocDo = N'" + txtMaTocDo.Text.Trim() + "'";
            object result = Functions.CheckKey(sqlCheck);
            if (result != null)
            {
                MessageBox.Show("Mã tốc độ đã tồn tại!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSql(sql);
            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDatatoGridView();
            clear();
        }

        private void dgvTocDo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTocDo.Rows.Count > 0)
            {
                txtMaTocDo.Text = dgvTocDo.CurrentRow.Cells[0].Value.ToString();
                txtTenTocDo.Text = dgvTocDo.CurrentRow.Cells[1].Value.ToString();
                //txtMaTocDo.Enabled = false;
            }
        }
        private void clear()
        {
            txtTenTocDo.Text = "";
            txtMaTocDo.Text = "";
            txtMaTocDo.Enabled = false;
            txtMaTocDo.ReadOnly = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }
        private void LoadDatatoGridView()
        {
            string sql = "Select * from TocDo";
            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvTocDo.DataSource = dt;
            dgvTocDo.Columns[0].HeaderText = "Mã tốc độ";
            dgvTocDo.Columns[1].HeaderText = "Tên tốc độ";
        }

        private void frmTocDo_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDatatoGridView();
            dgvTocDo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
