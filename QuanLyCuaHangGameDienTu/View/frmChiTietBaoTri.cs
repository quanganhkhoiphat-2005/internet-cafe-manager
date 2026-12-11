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
    public partial class frmChiTietBaoTri : Form
    {
        public frmChiTietBaoTri()
        {
            InitializeComponent();
        }
        private void LoadDataGridView()
        {
            try
            {
                dgvChiTietBaoTri.DataSource = Functions.GetDataToTable("SELECT * FROM ChiTietBaoTri");
                dgvChiTietBaoTri.Columns[0].HeaderText = "Mã bảo trì";
                dgvChiTietBaoTri.Columns[1].HeaderText = "Mã máy";
                dgvChiTietBaoTri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvChiTietBaoTri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void resetValue()
        {
            cbMaBaoTri.Text = "";
            cbMaMay.Text = "";
        }

        private void dgvChiTietBaoTri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cbMaBaoTri.Text = dgvChiTietBaoTri.CurrentRow.Cells[0].Value.ToString();
            cbMaMay.Text = dgvChiTietBaoTri.CurrentRow.Cells[1].Value.ToString();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            cbMaBaoTri.Enabled = true;
            cbMaMay.Enabled = true;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbMaBaoTri.Text == "")
            {
                MessageBox.Show("Chưa chọn mã bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cbMaMay.Text == "")
            {
                MessageBox.Show("Chưa chọn mã máy", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Functions.CheckKey("SELECT * FROM ChiTietBaoTri WHERE MaBaoTri = N'" + cbMaBaoTri.Text + "' AND MaMay = N'" + cbMaMay.Text + "'") != null)
            {
                MessageBox.Show("Chi tiết bảo trì này đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sql = "INSERT INTO ChiTietBaoTri(MaBaoTri, MaMay) VALUES(N'" + cbMaBaoTri.Text + "', N'" + cbMaMay.Text + "')";
            if (Functions.RunSql(sql))
            {
                MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cbMaBaoTri.Text == "" || cbMaMay.Text == "")
            {
                MessageBox.Show("Hãy chọn dòng cần xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string sql = "DELETE FROM ChiTietBaoTri WHERE MaBaoTri = N'" + cbMaBaoTri.Text + "' AND MaMay = N'" + cbMaMay.Text + "'";
                if (Functions.RunDelSql(sql))
                {
                    MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            cbMaBaoTri.Enabled = false;
            cbMaMay.Enabled = false;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void frmChiTietBaoTri_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            Functions.FillCombo("SELECT MaBaoTri FROM BaoTri", cbMaBaoTri, "MaBaoTri", "MaBaoTri");
            Functions.FillCombo("SELECT MaMay FROM MayTinh", cbMaMay, "MaMay", "MaMay");
            LoadDataGridView();
            resetValue();
        }
    }
}
