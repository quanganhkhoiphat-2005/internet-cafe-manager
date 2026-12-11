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
    public partial class frmChiTietCaLam : Form
    {
        public frmChiTietCaLam()
        {
            InitializeComponent();
        }

        private void dgvChiTietCaLam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvChiTietCaLam.Rows.Count > 0)
            {
                cbMaCaLam.Text = dgvChiTietCaLam.CurrentRow.Cells[1].Value.ToString();
                cbMaNV.Text = dgvChiTietCaLam.CurrentRow.Cells[0].Value.ToString();
            }
        }
        public void clear()
        {
            cbMaCaLam.SelectedIndex = -1;
            cbMaNV.SelectedIndex = -1;
        }

        private void frmChiTietCaLam_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            String sql1 = "select * from ChiTietCaLam";
            dgvChiTietCaLam.DataSource = Functions.GetDataToTable(sql1);
            dgvChiTietCaLam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            String sql = "SELECT DISTINCT MaCaLam FROM CaLam";
            Functions.FillCombo(sql, cbMaCaLam, "MaCaLam", "MaCaLam");
            String sql2 = "SELECT DISTINCT MaNV FROM NhanVien";
            Functions.FillCombo(sql2, cbMaNV, "MaNV", "MaNV");
            dgvChiTietCaLam.Columns[0].HeaderText = "Mã Ca Làm";
            dgvChiTietCaLam.Columns[1].HeaderText = "Mã Nhân Viên";

          
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            cbMaCaLam.Enabled = true;
            cbMaNV.Enabled = true;

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChiTietCaLam.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu nào để xoá", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                if (cbMaCaLam.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn mã ca làm và mã nhân viên.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(result == DialogResult.Yes)
                {
                    String sql1 = " delete from ChiTietCaLam where MaCaLam ='" + cbMaCaLam.SelectedValue.ToString() + "' " +
                    "AND MaNV = '" + cbMaNV.SelectedValue.ToString() + "'";
                    try
                    {

                        if (Functions.RunDelSql(sql1))
                        {
                            String sql = " select * from ChiTietCaLam ";
                            MessageBox.Show("Xoá thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvChiTietCaLam.DataSource = Functions.GetDataToTable(sql);
                            clear();
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
            cbMaCaLam.Enabled = false;
            cbMaNV.Enabled = false;
            btnBoQua.Enabled = false;
            btnLuu.Enabled = false;
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbMaCaLam.SelectedValue == null || cbMaNV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string manhanvien = cbMaNV.SelectedValue.ToString();
            string macalam = cbMaCaLam.SelectedValue.ToString();
            string sqlcheck = "select Count(*) from ChiTietCaLam where MaCaLam = @macalam AND MaNV =@manv";
            SqlCommand sqlCommand = new SqlCommand(sqlcheck, DatabaseConnection.GetConnection());
            try
            {
                sqlCommand.Parameters.AddWithValue("@macalam", macalam);
                sqlCommand.Parameters.AddWithValue("@manv", manhanvien);
                int userCount = (int)sqlCommand.ExecuteScalar();
                if (userCount > 0)
                {
                    MessageBox.Show("Mã ca làm và mã nhân viên đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string sql = "insert into ChiTietCaLam(MaCaLam,MaNV) values(N'" + macalam + "',N'" + manhanvien + "')";
                if (Functions.RunSql(sql))
                {
                    String sql1 = " select * from ChiTietCaLam";
                    MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvChiTietCaLam.DataSource = Functions.GetDataToTable(sql1);
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
