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
    public partial class frmCoMH : Form
    {
        public frmCoMH()
        {
            InitializeComponent();
            loadData();
            dgvCoManHinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void loadData()
        {
            DataTable dt = Functions.GetDataToTable("SELECT * FROM comanhinh");
            dgvCoManHinh.DataSource = dt;
            dgvCoManHinh.Columns[0].HeaderText = "Mã cỡ màn hình";
            dgvCoManHinh.Columns[1].HeaderText = "Tên cỡ màn hình";
        }

        private void clear()
        {
            txtMaCoMH.Clear();
            txtTenCoMH.Clear();
        }
        private void frmCoMH_Load(object sender, EventArgs e)
        {
            loadData();
            dgvCoManHinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            txtMaCoMH.Enabled = true;
            dgvCoManHinh.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaCoMH.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "update comanhinh set TenCoMH = N'" + txtTenCoMH.Text.Trim() +
                "' where MaCoMH = N'" + txtMaCoMH.Text + "'";

            try
            {
                if (Functions.RunSql(sql))
                {
                    MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaCoMH.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            String MaCoMHbixoa = dgvCoManHinh.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Xác nhận xóa ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM comanhinh WHERE MaCoMH = " + "'" + MaCoMHbixoa + "'";
                try
                {
                    if (Functions.RunDelSql(sql))
                    {
                        MessageBox.Show("Xóa thành công " + MaCoMHbixoa + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadData();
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
            txtMaCoMH.Text = dgvCoManHinh.CurrentRow.Cells[0].Value.ToString();
            txtTenCoMH.Text = dgvCoManHinh.CurrentRow.Cells[1].Value.ToString();
            txtMaCoMH.Enabled = false;
            dgvCoManHinh.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaCoMH.Text == "" || txtTenCoMH.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ dữ liệu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string sql = "insert into comanhinh values (N'" +
                        txtMaCoMH.Text.Trim() + "', N'" + txtTenCoMH.Text.Trim() +
                        "')";
                try
                {
                    if (Functions.RunSql(sql))
                    {
                        MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadData();
                    }
                    else
                    {
                        MessageBox.Show("Trùng mã cỡ màn hình", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                clear();
            }
        }

        private void dgvCoManHinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCoManHinh.Rows.Count > 0)
            {
                txtMaCoMH.Text = dgvCoManHinh.CurrentRow.Cells[0].Value.ToString();
                txtTenCoMH.Text = dgvCoManHinh.CurrentRow.Cells[1].Value.ToString();
            }
        }

    }
}
