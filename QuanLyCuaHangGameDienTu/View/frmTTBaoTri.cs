using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmTTBaoTri : Form
    {
        public frmTTBaoTri()
        {
            InitializeComponent();
        }

        private void dgvBaoTri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaBaoTri.Text = dgvBaoTri.CurrentRow.Cells[0].Value.ToString();
            cbMaNhaBT.Text = dgvBaoTri.CurrentRow.Cells[1].Value.ToString();
            cbMaNguyenNhan.Text = dgvBaoTri.CurrentRow.Cells[2].Value.ToString();
            cbMaGiaiPhap.Text = dgvBaoTri.CurrentRow.Cells[3].Value.ToString();
            maskNgayBT.Text = Convert.ToDateTime(dgvBaoTri.CurrentRow.Cells[4].Value).ToString("dd/MM/yyyy");
            txtTongChiPhi.Text = dgvBaoTri.CurrentRow.Cells[5].Value.ToString();
        }
        private void LoadDataGridView()
        {
            try
            {
                dgvBaoTri.DataSource = Functions.GetDataToTable("SELECT * FROM BaoTri");
                dgvBaoTri.Columns[0].HeaderText = "Mã bảo trì";
                dgvBaoTri.Columns[1].HeaderText = "Mã nhà bảo trì";
                dgvBaoTri.Columns[2].HeaderText = "Mã nguyên nhân";
                dgvBaoTri.Columns[3].HeaderText = "Mã giải pháp";
                dgvBaoTri.Columns[4].HeaderText = "Ngày bảo trì";
                dgvBaoTri.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvBaoTri.Columns[5].HeaderText = "Tổng chi phí";
                dgvBaoTri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBaoTri.SelectionMode = DataGridViewSelectionMode.CellSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void resetValue()
        {
            txtMaBaoTri.Text = "";
            cbMaNhaBT.Text = "";
            cbMaNguyenNhan.Text = "";
            cbMaGiaiPhap.Text = "";
            txtTongChiPhi.Text = "";
            maskNgayBT.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaBaoTri.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaBaoTri.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaBaoTri.Text == "")
            {
                MessageBox.Show("Chưa nhập mã bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cbMaNhaBT.Text == "" || cbMaNguyenNhan.Text == "" || cbMaGiaiPhap.Text == "")
            {
                MessageBox.Show("Phải chọn đủ mã nhà bảo trì, nguyên nhân và giải pháp", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DateTime ngayBaoTri;
            MessageBox.Show(maskNgayBT.Text);
            if (maskNgayBT.Text == "  /  /")
            {
                
                MessageBox.Show("Chưa nhập ngày bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (maskNgayBT.MaskFull == false)
                {
                    MessageBox.Show("Chưa nhập đủ thông tin ngày bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    //MessageBox.Show(maskNgayBT.Text);
                    if(DateTime.TryParseExact(maskNgayBT.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayBaoTri) == false)
                    {
                        MessageBox.Show("Ngày bảo trì không hợp lệ, vui lòng nhập lại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            if (txtTongChiPhi.Text == "" || !float.TryParse(txtTongChiPhi.Text, out _))
            {
                MessageBox.Show("Tổng chi phí không hợp lệ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Functions.CheckKey("SELECT * FROM BaoTri WHERE MaBaoTri = N'" + txtMaBaoTri.Text.Trim() + "'") != null)
            {
                MessageBox.Show("Mã bảo trì đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string insert = "INSERT INTO BaoTri(MaBaoTri, MaNhaBaoTri, MaNguyenNhan, MaGiaiPhap, NgayBaoTri, TongChiPhi) " +
                "VALUES(N'" + txtMaBaoTri.Text.Trim() + "', N'" + cbMaNhaBT.Text.Trim() + "', N'" + cbMaNguyenNhan.Text.Trim() + "', " +
                "N'" + cbMaGiaiPhap.Text.Trim() + "', '" + ngayBaoTri + "', " +
                txtTongChiPhi.Text.Trim() + ")";

            if (Functions.RunSql(insert))
            {
                MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaBaoTri.Text == "")
            {
                MessageBox.Show("Chọn một bản ghi để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cbMaNhaBT.Text == "" || cbMaNguyenNhan.Text == "" || cbMaGiaiPhap.Text == "")
            {
                MessageBox.Show("Phải chọn đủ mã nhà bảo trì, nguyên nhân và giải pháp", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DateTime ngayBaoTri;
            if (maskNgayBT.Text == "")
            {
                MessageBox.Show("Chưa nhập ngày bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTongChiPhi.Text == "" || !float.TryParse(txtTongChiPhi.Text, out _))
            {
                MessageBox.Show("Tổng chi phí không hợp lệ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (maskNgayBT.MaskFull == false)
                {
                    MessageBox.Show("Chưa nhập đủ thông tin ngày bảo trì", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    //MessageBox.Show(maskNgayBT.Text);
                    if (DateTime.TryParseExact(maskNgayBT.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayBaoTri) == false)
                    {
                        MessageBox.Show("Ngày bảo trì không hợp lệ, vui lòng nhập lại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            string update = "UPDATE BaoTri SET MaNhaBaoTri = N'" + cbMaNhaBT.Text.Trim() + "', " +
                "MaNguyenNhan = N'" + cbMaNguyenNhan.Text.Trim() + "', " +
                "MaGiaiPhap = N'" + cbMaGiaiPhap.Text.Trim() + "', " +
                "NgayBaoTri = '" + ngayBaoTri + "', " +
                "TongChiPhi = " + txtTongChiPhi.Text.Trim() + " " +
                "WHERE MaBaoTri = N'" + txtMaBaoTri.Text.Trim() + "'";

            if (Functions.RunSql(update))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaBaoTri.Text == "")
            {
                MessageBox.Show("Chọn một bản ghi để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string delete = "DELETE FROM BaoTri WHERE MaBaoTri = N'" + txtMaBaoTri.Text.Trim() + "'";
                if (Functions.RunDelSql(delete))
                {
                    MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }

        private void frmTTBaoTri_Load(object sender, EventArgs e)
        {
            Functions.FillCombo("SELECT MaNhaBaoTri FROM NhaBaoTri", cbMaNhaBT, "MaNhaBaoTri", "MaNhaBaoTri");
            Functions.FillCombo("SELECT MaNguyenNhan FROM NguyenNhan", cbMaNguyenNhan, "MaNguyenNhan", "MaNguyenNhan");
            Functions.FillCombo("SELECT MaGiaiPhap FROM GiaiPhap", cbMaGiaiPhap, "MaGiaiPhap", "MaGiaiPhap");
            LoadDataGridView();
            resetValue();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiemBaoTri frmTimKiemBaoTri = new frmTimKiemBaoTri();
            frmTimKiemBaoTri.ShowDialog();
        }
    }
}
