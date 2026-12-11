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
    public partial class frmRam : Form
    {
        public frmRam()
        {
            InitializeComponent();
            loadData();
            dgvRam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void loadData()
        {
            DataTable dt = Functions.GetDataToTable("SELECT * FROM ram");
            dgvRam.DataSource = dt;
            dgvRam.Columns[0].HeaderText = "Mã Ram";
            dgvRam.Columns[1].HeaderText = "Tên Ram";
        }

        private void clear()
        {
            txtMaRam.Clear();
            txtTenRam.Clear();
        }
        private void dgvRam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvRam.Rows.Count > 0)
            {
                txtMaRam.Text = dgvRam.CurrentRow.Cells[0].Value.ToString();
                txtTenRam.Text = dgvRam.CurrentRow.Cells[1].Value.ToString();
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            btnBoQua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnLuu.Enabled = true;
            txtMaRam.Enabled = true;
            dgvRam.Enabled = false;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaRam.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "update ram set Tenram = N'" + txtTenRam.Text.Trim() +

                "' where Maram = N'" + txtMaRam.Text + "'";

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
            if (txtMaRam.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            String Marambixoa = dgvRam.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Bạn có muốn xóa Ram " + Marambixoa + " không?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM ram WHERE Maram = " + "'" + Marambixoa + "'";
                try
                {
                    if (Functions.RunDelSql(sql))
                    {
                        MessageBox.Show("Xóa thành công " + Marambixoa + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            txtMaRam.Text = dgvRam.CurrentRow.Cells[0].Value.ToString();
            txtTenRam.Text = dgvRam.CurrentRow.Cells[1].Value.ToString();
            txtMaRam.Enabled = false;
            dgvRam.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaRam.Text == "" || txtTenRam.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ dữ liệu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string sql = "insert into ram values (N'" +
                        txtMaRam.Text.Trim() + "', N'" + txtTenRam.Text.Trim() +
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
                        MessageBox.Show("Trùng mã Ram", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                clear();
            }
        }

        private void frmRam_Load(object sender, EventArgs e)
        {

        }
    }
}
