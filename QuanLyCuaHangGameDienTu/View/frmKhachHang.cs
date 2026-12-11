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
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenKhach.Text = "";
            txtMaKhach.Text = "";
            txtMaKhach.Enabled = true;
            txtMaKhach.ReadOnly = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
        }
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKhachHang.Rows.Count > 0)
            {
                txtMaKhach.Text = dgvKhachHang.CurrentRow.Cells[0].Value.ToString();
                txtTenKhach.Text = dgvKhachHang.CurrentRow.Cells[1].Value.ToString();
                //txtMaKhach.Enabled = false;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaKhach.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenKhach.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên khách", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql = "Update Khach set TenKhach=N'" + txtTenKhach.Text.Trim() + "' where MaKhach = '" + txtMaKhach.Text.Trim() + "'";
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
            if (dgvKhachHang.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaKhach.Text == "")
            {
                MessageBox.Show("Vui lòng chọn mục cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng có mã " + txtMaKhach.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string sql = "Delete from Khach where MaKhach ='" + txtMaKhach.Text + "'";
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
            if (txtMaKhach.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mã khách", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenKhach.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên khách", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "Insert into Khach values(N'" + txtMaKhach.Text.Trim() + "',N'" + txtTenKhach.Text.Trim() + "')";
            string sqlCheck = "SELECT MaKhach FROM Khach WHERE MaKhach = N'" + txtMaKhach.Text.Trim() + "'";
            object result = Functions.CheckKey(sqlCheck);
            if (result != null)
            {
                MessageBox.Show("Mã khách đã tồn tại!", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Functions.RunSql(sql);
            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDatatoGridView();
            clear();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDatatoGridView();
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void clear()
        {
            txtTenKhach.Text = "";
            txtMaKhach.Text = "";
            txtMaKhach.Enabled = false;
            txtMaKhach.ReadOnly = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }
        private void LoadDatatoGridView()
        {
            string sql = "Select * from Khach";
            DataTable dt = new DataTable();
            dt = Functions.GetDataToTable(sql);
            dgvKhachHang.DataSource = dt;

        }
    }
}
