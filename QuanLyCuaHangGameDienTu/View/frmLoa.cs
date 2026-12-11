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
    public partial class frmLoa : Form
    {
        public frmLoa()
        {
            InitializeComponent();
            loadData();
            txtMaLoa.ReadOnly = false;
            dgvLoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void loadData()
        {
            DataTable dt = Functions.GetDataToTable("SELECT * FROM loa");
            dgvLoa.DataSource = dt;
            dgvLoa.Columns[0].HeaderText = "Mã Loa";
            dgvLoa.Columns[1].HeaderText = "Tên Loa";
        }

        private void clear()
        {
            txtMaLoa.Clear();
            txtTenLoa.Clear();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            btnBoQua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnLuu.Enabled = true;
            txtMaLoa.Enabled = true;
            dgvLoa.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaLoa.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "update loa set Tenloa = N'" + txtTenLoa.Text.Trim() +

                "' where Maloa = N'" + txtMaLoa.Text + "'";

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
            if (txtMaLoa.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            String Maloabixoa = dgvLoa.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Bạn có muốn xóa loa " + Maloabixoa + " không?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM loa WHERE Maloa = " + "'" + Maloabixoa + "'";
                try
                {
                    if (Functions.RunDelSql(sql))
                    {
                        MessageBox.Show("Xóa thành công " + Maloabixoa + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtMaLoa.Text = dgvLoa.CurrentRow.Cells[0].Value.ToString();
            txtTenLoa.Text = dgvLoa.CurrentRow.Cells[1].Value.ToString();
            txtMaLoa.Enabled = false;
            dgvLoa.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaLoa.Text == "" || txtTenLoa.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ dữ liệu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string sql = "insert into loa values (N'" +
                        txtMaLoa.Text.Trim() + "', N'" + txtTenLoa.Text.Trim() +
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
                        MessageBox.Show("Trùng mã loa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                clear();
            }
        }

        private void dgvLoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLoa.Rows.Count > 0)
            {
                txtMaLoa.Text = dgvLoa.CurrentRow.Cells[0].Value.ToString();
                txtTenLoa.Text = dgvLoa.CurrentRow.Cells[1].Value.ToString();
            }
        }

    }
}
