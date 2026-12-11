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
    public partial class frmChuot : Form
    {
        public frmChuot()
        {
            InitializeComponent();
        }

        private void frmChuot_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDatatoGridView();
            dgvChuot.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenChuot.Text = "";
            txtMaChuot.Text = "";
            txtMaChuot.Enabled = true;
            txtMaChuot.ReadOnly = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvChuot.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaChuot.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenChuot.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên chuột", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql = "Update Chuot set TenChuot=N'" + txtTenChuot.Text.Trim() + "' where MaChuot = '" + txtMaChuot.Text.Trim() + "'";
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
            if (dgvChuot.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaChuot.Text == "")
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa chuột có mã " + txtMaChuot.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string sql = "Delete from Chuot where MaChuot ='" + txtMaChuot.Text + "'";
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
            if (txtMaChuot.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mã chuột", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenChuot.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên chuột", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "Insert into Chuot values(N'" + txtMaChuot.Text.Trim() + "',N'" + txtTenChuot.Text.Trim() + "')";
            string sqlCheck = "SELECT MaChuot FROM Chuot WHERE MaChuot = N'" + txtMaChuot.Text.Trim() + "'";
            object result = Functions.CheckKey(sqlCheck);
            if (result != null)
            {
                MessageBox.Show("Mã chuột đã tồn tại!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSql(sql);
            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDatatoGridView();
            clear();
        }
        private void clear()
        {
            txtTenChuot.Text = "";
            txtMaChuot.Text = "";
            txtMaChuot.Enabled = false;
            txtMaChuot.ReadOnly = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }
        private void LoadDatatoGridView()
        {
            string sql = "Select * from Chuot";
            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvChuot.DataSource = dt;
            dgvChuot.Columns[0].HeaderText = "Mã chuột";
            dgvChuot.Columns[1].HeaderText = "Tên chuột";
        }

        private void dgvChuot_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvChuot.Rows.Count > 0)
            {
                txtMaChuot.Text = dgvChuot.CurrentRow.Cells[0].Value.ToString();
                txtTenChuot.Text = dgvChuot.CurrentRow.Cells[1].Value.ToString();
                //txtMaChuot.Enabled = false;
            }
        }
    }
}
