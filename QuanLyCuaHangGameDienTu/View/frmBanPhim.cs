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
    public partial class frmBanPhim : Form
    {
        public frmBanPhim()
        {
            InitializeComponent();
            loadData();
        }

        private void loadData()
        {
            DataTable dt = Functions.GetDataToTable("SELECT * FROM BanPhim");
            dgvBanPhim.DataSource = dt;
            dgvBanPhim.Columns[0].HeaderText = "Mã bàn phím";
            dgvBanPhim.Columns[1].HeaderText = "Tên bàn phím";
            dgvBanPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void clear()
        {
            txtMaBanPhim.Clear();
            txtTenBanPhim.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            txtMaBanPhim.Enabled = true;
            dgvBanPhim.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaBanPhim.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // ckek ho ten, que ko dc trong
            string sql = "update banphim set Tenbanphim = N'" + txtTenBanPhim.Text.Trim() +

                "' where Mabanphim = N'" + txtMaBanPhim.Text + "'";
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
            if (txtMaBanPhim.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để xóa","",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            String Mabanphimbixoa = dgvBanPhim.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Bạn có muốn xóa bàn phím " + Mabanphimbixoa + " không?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // user clicked yes
                string sql = "DELETE FROM banphim WHERE Mabanphim = " + "'" + Mabanphimbixoa + "'";
                try
                {
                    if (Functions.RunDelSql(sql))
                    {
                        MessageBox.Show("Xóa thành công " + Mabanphimbixoa + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtMaBanPhim.Text = dgvBanPhim.CurrentRow.Cells[0].Value.ToString();
            txtTenBanPhim.Text = dgvBanPhim.CurrentRow.Cells[1].Value.ToString();
            txtMaBanPhim.Enabled = false;
            dgvBanPhim.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // kiem tra dl
            if (txtMaBanPhim.Text == "" || txtTenBanPhim.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ dữ liệu","",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string sql = "insert into banphim values (N'" +
                        txtMaBanPhim.Text.Trim() + "', N'" + txtTenBanPhim.Text.Trim() +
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
                        MessageBox.Show("Trùng mã bàn phím", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                clear();
            }
        }
        private void dgvBanPhim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBanPhim.Rows.Count > 0)
            {
                txtMaBanPhim.Text = dgvBanPhim.CurrentRow.Cells[0].Value.ToString();
                txtTenBanPhim.Text = dgvBanPhim.CurrentRow.Cells[1].Value.ToString();
            }

        }

        private void frmBanPhim_Load(object sender, EventArgs e)
        {

        }
    }
}
