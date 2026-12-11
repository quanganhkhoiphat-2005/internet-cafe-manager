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
    public partial class frmDungLuong : Form
    {
        public frmDungLuong()
        {
            InitializeComponent();
            DungLuongdData();
            dgvDungLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DungLuongdData()
        {
            DataTable dt = Functions.GetDataToTable("SELECT * FROM DungLuong");
            dgvDungLuong.DataSource = dt;
            dgvDungLuong.Columns[0].HeaderText = "Mã Dung Lượng";
            dgvDungLuong.Columns[1].HeaderText = "Tên Dung Lượng";
        }

        private void clear()
        {
            txtMaDungLuong.Clear();
            txtTenDungLuong.Clear();
        }
        private void frmDungLuong_Load(object sender, EventArgs e)
        {
            DungLuongdData();
            dgvDungLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            txtMaDungLuong.Enabled = true;
            dgvDungLuong.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaDungLuong.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "update DungLuong set TenDungLuong = N'" + txtTenDungLuong.Text.Trim() +

                "' where MaDungLuong = N'" + txtMaDungLuong.Text + "'";

            try
            {
                if (Functions.RunSql(sql))
                {
                    MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DungLuongdData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaDungLuong.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            String MaDungLuongbixoa = dgvDungLuong.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Xác nhận xóa ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM DungLuong WHERE MaDungLuong = " + "'" + MaDungLuongbixoa + "'";
                try
                {
                    if (Functions.RunDelSql(sql))
                    {
                        MessageBox.Show("Xóa thành công " + MaDungLuongbixoa + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DungLuongdData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoQua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaDungLuong.Text = dgvDungLuong.CurrentRow.Cells[0].Value.ToString();
            txtTenDungLuong.Text = dgvDungLuong.CurrentRow.Cells[1].Value.ToString();
            txtMaDungLuong.Enabled = false;
            dgvDungLuong.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaDungLuong.Text == "" || txtTenDungLuong.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ dữ liệu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string sql = "insert into DungLuong values (N'" +
                        txtMaDungLuong.Text.Trim() + "', N'" + txtTenDungLuong.Text.Trim() +
                        "')";

                try
                {
                    if (Functions.RunSql(sql))
                    {
                        MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DungLuongdData();
                    }
                    else
                    {
                        MessageBox.Show("Trùng mã dung lượng", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                clear();
            }
        }
        private void dgvDungLuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDungLuong.Rows.Count > 0)
            {
                txtMaDungLuong.Text = dgvDungLuong.CurrentRow.Cells[0].Value.ToString();
                txtTenDungLuong.Text = dgvDungLuong.CurrentRow.Cells[1].Value.ToString();
            }
        }
    }
}
