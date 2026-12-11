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
    public partial class frmODia : Form
    {
        public frmODia()
        {
            InitializeComponent();
        }

        private void dgvODia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvODia.Rows.Count > 0)
            {
                txtMaODia.Text = dgvODia.CurrentRow.Cells[0].Value.ToString();
                txtTenODia.Text = dgvODia.CurrentRow.Cells[1].Value.ToString();
                //txtMaODia.Enabled = false;
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenODia.Text = "";
            txtMaODia.Text = "";
            txtMaODia.Enabled = true;
            txtMaODia.ReadOnly = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvODia.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaODia.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenODia.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên ổ đĩa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql = "Update ODia set TenODia=N'" + txtTenODia.Text.Trim() + "' where MaODia = '" + txtMaODia.Text.Trim() + "'";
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
            if (dgvODia.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaODia.Text == "")
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa ổ đĩa có mã " + txtMaODia.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string sql = "Delete from ODia where MaODia ='" + txtMaODia.Text + "'";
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
            if (txtMaODia.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mã ổ đĩa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenODia.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên ổ đĩa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "Insert into ODia values(N'" + txtMaODia.Text.Trim() + "',N'" + txtTenODia.Text.Trim() + "')";
            string sqlCheck = "SELECT MaODia FROM ODia WHERE MaODia = N'" + txtMaODia.Text.Trim() + "'";
            object result = Functions.CheckKey(sqlCheck);
            if (result != null)
            {
                MessageBox.Show("Mã ổ đĩa đã tồn tại!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSql(sql);
            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDatatoGridView();
            clear();
        }
        private void clear()
        {
            txtTenODia.Text = "";
            txtMaODia.Text = "";
            txtMaODia.Enabled = false;
            txtMaODia.ReadOnly = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }
        private void LoadDatatoGridView()
        {
            string sql = "Select * from ODia";
            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvODia.DataSource = dt;
            dgvODia.Columns[0].HeaderText = "Mã ổ đĩa";
            dgvODia.Columns[1].HeaderText = "Tên ổ đĩa";
        }
        private void frmODia_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDatatoGridView();
            dgvODia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
