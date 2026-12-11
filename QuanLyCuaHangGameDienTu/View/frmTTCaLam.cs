using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmTTCaLam : Form
    {
        public frmTTCaLam()
        {
            InitializeComponent();
        }

        private void dgvCaLam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCaLam.Rows.Count > 0)
            {
                txtMaCa.Text = dgvCaLam.CurrentRow.Cells[0].Value.ToString();
                txtTenCa.Text = dgvCaLam.CurrentRow.Cells[1].Value.ToString();
                object cellValue = dgvCaLam.CurrentRow.Cells[2].Value;
                if (cellValue != DBNull.Value && DateTime.TryParse(cellValue.ToString(), out DateTime thoigian))
                {
                    dtpThoiGian.Value = thoigian;
                }
                else
                {
                    dtpThoiGian.Text = "";
                }
            }
        }
        public void clear()
        {
            txtMaCa.Text = "";
            txtTenCa.Text = "";
            dtpThoiGian.Value = dtpThoiGian.MinDate; // reset về nhỏ nhất
        }
        private void frmTTCaLam_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            String sql1 = "select * from CaLam";
            dgvCaLam.DataSource = Functions.GetDataToTable(sql1);
            dgvCaLam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCaLam.Columns[2].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dtpThoiGian.CustomFormat = "dd/MM/yyyy HH:mm";
            dgvCaLam.Columns[0].HeaderText = "Mã Ca Làm";
            dgvCaLam.Columns[1].HeaderText = "Tên Ca Làm";
            dgvCaLam.Columns[2].HeaderText = "Thời gian";

            
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            txtMaCa.ReadOnly = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;

        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCaLam.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string Maca = txtMaCa.Text.Trim();
                string Tenca = txtTenCa.Text.Trim();
                if (Maca == "")
                {
                    MessageBox.Show("bạn chưa nhập mã ca", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (Tenca == "")
                {
                    MessageBox.Show("tên ca không được để trống", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!DateTime.TryParseExact(dtpThoiGian.Text, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime dtThoiGian))
                {
                    MessageBox.Show("Thời gian không đúng định dạng dd/MM/yyyy HH:mm", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string sql = "UPDATE CaLam set TenCaLam = '" + Tenca + "',thoigian='" + dtThoiGian + "' WHERE MaCaLam = '" + Maca + "'";
                try
                {
                    if (Functions.RunSql(sql))
                    {
                        String sql1 = " select * from CaLam";
                        MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvCaLam.DataSource = Functions.GetDataToTable(sql1);
                        clear();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCaLam.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để xoá", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string Maca = txtMaCa.Text.Trim();
                if (Maca == "")
                {
                    MessageBox.Show("bạn chưa nhập mã ca", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string sql = "delete from CaLam where MaCaLam = '" + Maca + "'";
                    try
                    {

                        if (Functions.RunDelSql(sql))
                        {
                            String sql1 = " select * from CaLam";
                            MessageBox.Show("xoá thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvCaLam.DataSource = Functions.GetDataToTable(sql1);
                            clear();
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
            txtMaCa.ReadOnly = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string Maca = txtMaCa.Text.Trim();
            string Tenca = txtTenCa.Text.Trim();

            if (Maca == "")
            {
                MessageBox.Show("Bạn chưa nhập mã ca", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            if (Tenca == "")
            {
                MessageBox.Show("Tên ca không được để trống", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!DateTime.TryParseExact(dtpThoiGian.Text, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime dtThoiGian))
            {
                MessageBox.Show("Thời gian không đúng định dạng dd/MM/yyyy HH:mm", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlcheck = "select Count(*) from CaLam where MaCaLam = @macalam";
            SqlCommand sqlCommand = new SqlCommand(sqlcheck, DatabaseConnection.GetConnection());
            try
            {
                sqlCommand.Parameters.AddWithValue("@macalam", Maca);
                int userCount = (int)sqlCommand.ExecuteScalar();
                if (userCount > 0)
                {
                    MessageBox.Show("Mã ca đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string sql = "insert into CaLam(MaCaLam,TenCaLam,ThoiGian) values(N'" + Maca + "',N'" + Tenca + "',N'" + dtThoiGian + "')";
                if (Functions.RunSql(sql))
                {
                    String sql1 = " select * from CaLam";
                    MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvCaLam.DataSource = Functions.GetDataToTable(sql1);
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
