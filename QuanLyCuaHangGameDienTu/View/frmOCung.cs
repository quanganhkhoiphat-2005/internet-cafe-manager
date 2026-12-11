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
    public partial class frmOCung : Form
    {
        public frmOCung()
        {
            InitializeComponent();
        }

        private void frmOCung_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDatatoGridView();
            dgvOCung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void LoadDatatoGridView()
        {
            string sql = "Select * from OCung";
            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvOCung.DataSource = dt;
            dgvOCung.Columns[0].HeaderText = "Mã ổ cứng";
            dgvOCung.Columns[1].HeaderText = "Tên ổ cứng";
        }

        private void dgvOCung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvOCung.Rows.Count > 0)
            {
                txtMaOCung.Text = dgvOCung.CurrentRow.Cells[0].Value.ToString();
                txtTenOCung.Text = dgvOCung.CurrentRow.Cells[1].Value.ToString();
                //txtMaOCung.Enabled = false;
            }
        }
        private void clear()
        {
            txtTenOCung.Text = "";
            txtMaOCung.Text = "";
            txtMaOCung.Enabled = false;
            txtMaOCung.ReadOnly = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenOCung.Text = "";
            txtMaOCung.Text = "";
            txtMaOCung.Enabled = true;
            txtMaOCung.ReadOnly = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;

        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaOCung.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mã ổ cứng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenOCung.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên ổ cứng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "Insert into OCung values(N'" + txtMaOCung.Text.Trim() + "',N'" + txtTenOCung.Text.Trim() + "')";
            string sqlCheck = "SELECT MaOCung FROM OCung WHERE MaOCung = N'" + txtMaOCung.Text.Trim() + "'";
            object result = Functions.CheckKey(sqlCheck);
            if (result != null)
            {
                MessageBox.Show("Mã ổ cứng đã tồn tại!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSql(sql);
            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDatatoGridView();
            clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvOCung.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaOCung.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenOCung.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên ổ cứng", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql = "Update OCung set TenOCung=N'" + txtTenOCung.Text.Trim() + "' where MaOCung = '" + txtMaOCung.Text.Trim() + "'";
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
            if (dgvOCung.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaOCung.Text == "")
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa ổ cứng có mã " + txtMaOCung.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string sql = "Delete from OCung where MaOCung ='" + txtMaOCung.Text + "'";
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
    }
}
