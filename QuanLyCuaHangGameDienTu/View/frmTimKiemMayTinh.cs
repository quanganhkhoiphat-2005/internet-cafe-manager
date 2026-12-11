using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangGameDienTu
{
    public partial class frmTimKiemMayTinh : Form
    {
        Dictionary<string, string> searchingData = new Dictionary<string, string>();


        public frmTimKiemMayTinh()
        {
            InitializeComponent();
            LoadData();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            searchingData["MaMay"] = txtMaMay.Text.Trim() + "%";
            searchingData["TenMay"] = txtTenMay.Text + "%";
            TimKiem(searchingData);
        }


        private void btnHuyTimKiem_Click(object sender, EventArgs e)
        {
            dgvMayTinh.DataSource = null;
            LoadData();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoadData()
        {
            Functions.FillCombo("select '' as MaPhong, N'Tất cả' as TenPhong union select MaPhong, TenPhong from phong", cbPhong, "MaPhong", "TenPhong");
            Functions.FillCombo("select '' as MaOCung, N'Tất cả' as TenOCung union select MaOCung, TenOCung from OCung", cbOCung, "MaOCung", "TenOCung");
            Functions.FillCombo("select '' as MaDungLuong, N'Tất cả' as TenDungLuong union select MaDungLuong, TenDungLuong from dungluong", cbDungLuong, "MaDungLuong", "TenDungLuong");
            Functions.FillCombo("select '' as MaChip, N'Tất cả' as TenChip union select MaChip, TenChip from chip", cbChip, "MaChip", "TenChip");
            Functions.FillCombo("select '' as MaRam, N'Tất cả' as TenRam union select MaRam, TenRam from ram", cbRam, "MaRam", "TenRam");
            Functions.FillCombo("select '' as MaTocDo, N'Tất cả' as TenTocDo union select MaTocDo, TenTocDo from tocdo", cbTocDo, "MaTocDo", "TenTocDo");
            Functions.FillCombo("select '' as MaMH, N'Tất cả' as TenMh union select MaMH, TenMh from manhinh", cbManHinh, "MaMH", "TenMh");
            Functions.FillCombo("select '' as MaCoMH, N'Tất cả' as TenCoMH union select MaCoMH, TenCoMH from comanhinh", cbCoManHinh, "MaCoMH", "TenCoMH");
            Functions.FillCombo("select '' as MaChuot, N'Tất cả' as TenChuot union select MaChuot, TenChuot from chuot", cbChuot, "MaChuot", "TenChuot");
            Functions.FillCombo("select '' as MaBanPhim, N'Tất cả' as TenBanPhim union select MaBanPhim, TenBanPhim from banphim", cbBanPhim, "MaBanPhim", "TenBanPhim");
            Functions.FillCombo("select '' as MaODia, N'Tất cả' as TenODia union select MaODia, TenODia from odia", cbODia, "MaODia", "TenODia");
            Functions.FillCombo("select '' as MaLoa, N'Tất cả' as TenLoa union select MaLoa, TenLoa from loa", cbLoa, "MaLoa", "TenLoa");
            Functions.FillCombo("select '' as MaTinhTrang, N'Tất cả' as TenTinhTrang union select MaTinhTrang, TenTinhTrang from tinhtrang", cbTinhTrang, "MaTinhTrang", "TenTinhTrang");
        }

        private void TimKiem(Dictionary<string, string> searchingData)
        {
            string sql = string.Format(
                "SELECT mt.*, cmh.MaCoMH FROM MayTinh mt INNER JOIN ManHinh cmh ON mt.MaMH = cmh.MaMH WHERE " +
                "mt.MaMay like '%{0}%' and mt.TenMay like N'%{1}%' and mt.MaMH like '%{2}%' and " +
                "mt.MaChuot like '%{3}%' and mt.MaBanPhim like '%{4}%' and mt.MaODia like '%{5}%' and " +
                "mt.MaLoa like '%{6}%' and mt.MaChip like '%{7}%' and mt.MaRam like '%{8}%' and " +
                "mt.MaDungLuong like '%{9}%' and mt.MaOCung like '%{10}%' and mt.MaPhong like '%{11}%' and " +
                "mt.MaTinhTrang like '%{12}%' and mt.MaTocDo like '%{13}%' and cmh.MaCoMH like '%{14}%'",
                searchingData["MaMay"],
                searchingData["TenMay"],
                searchingData["Mamh"],
                searchingData["machuot"],
                searchingData["mabanphim"],
                searchingData["maodia"],
                searchingData["maLoa"],
                searchingData["MaChip"],
                searchingData["MaRam"],
                searchingData["MaDungLuong"],
                searchingData["MaOCung"],
                searchingData["MaPhong"],
                searchingData["MaTinhTrang"],
                searchingData["MaTocDo"],
                searchingData["MacoMH"]
            );
            DataTable result = Functions.GetDataToTable(sql);
            if (result.Rows.Count > 0)
            {
                dgvMayTinh.DataSource = result;
                dgvMayTinh.Columns[0].HeaderText = "Mã máy";
                dgvMayTinh.Columns[1].HeaderText = "Tên máy";
                dgvMayTinh.Columns[2].HeaderText = "Mã màn hình";
                dgvMayTinh.Columns[3].HeaderText = "Mã chuột";
                dgvMayTinh.Columns[4].HeaderText = "Mã bàn phím";
                dgvMayTinh.Columns[5].HeaderText = "Mã ổ đĩa";
                dgvMayTinh.Columns[6].HeaderText = "Mã loa";
                dgvMayTinh.Columns[7].HeaderText = "Mã chip";
                dgvMayTinh.Columns[8].HeaderText = "Mã ram";
                dgvMayTinh.Columns[9].HeaderText = "Mã dung lượng";
                dgvMayTinh.Columns[10].HeaderText = "Mã ổ cứng";
                dgvMayTinh.Columns[11].HeaderText = "Mã phòng";
                dgvMayTinh.Columns[12].HeaderText = "Mã tình trạng";
                dgvMayTinh.Columns[13].HeaderText = "Ghi chú";
                dgvMayTinh.Columns[14].HeaderText = "Mã tốc độ";
                dgvMayTinh.Columns[15].HeaderText = "Mã cỡ màn hình";
            }
            else
            {
                MessageBox.Show("Không tìm thấy máy tính nào phù hợp với tiêu chí tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvMayTinh.DataSource = null;
            }
        }

        private void cbPhong_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaPhong"] = cbPhong.SelectedValue.ToString() == "" ? "%" : cbPhong.SelectedValue.ToString();
        }

        private void cbOCung_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaOCung"] = cbOCung.SelectedValue.ToString() == "" ? "%" : cbOCung.SelectedValue.ToString();
        }

        private void cbDungLuong_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaDungLuong"] = cbDungLuong.SelectedValue.ToString() == "" ? "%" : cbDungLuong.SelectedValue.ToString();
        }

        private void cbChip_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaChip"] = cbChip.SelectedValue.ToString() == "" ? "%" : cbChip.SelectedValue.ToString();
        }

        private void cbRam_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaRam"] = cbRam.SelectedValue.ToString() == "" ? "%" : cbRam.SelectedValue.ToString();
        }

        private void cbTocDo_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaTocDo"] = cbTocDo.SelectedValue.ToString() == "" ? "%" : cbTocDo.SelectedValue.ToString();
        }

        private void cbManHinh_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["Mamh"] = cbManHinh.SelectedValue.ToString() == "" ? "%" : cbManHinh.SelectedValue.ToString();
        }

        private void cbCoManHinh_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MacoMH"] = cbCoManHinh.SelectedValue.ToString() == "" ? "%" : cbCoManHinh.SelectedValue.ToString();
        }

        private void cbChuot_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["machuot"] = cbChuot.SelectedValue.ToString() == "" ? "%" : cbChuot.SelectedValue.ToString();
        }

        private void cbBanPhim_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["mabanphim"] = cbBanPhim.SelectedValue.ToString() == "" ? "%" : cbBanPhim.SelectedValue.ToString();
        }

        private void cbODia_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["maodia"] = cbODia.SelectedValue.ToString() == "" ? "%" : cbODia.SelectedValue.ToString();
        }

        private void cbLoa_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["maLoa"] = cbLoa.SelectedValue.ToString() == "" ? "%" : cbLoa.SelectedValue.ToString();
        }

        private void cbTinhTrang_SelectedValueChanged(object sender, EventArgs e)
        {
            searchingData["MaTinhTrang"] = cbTinhTrang.SelectedValue.ToString() == "" ? "%" : cbTinhTrang.SelectedValue.ToString();
        }

        private void frmTimKiemMayTinh_Load(object sender, EventArgs e)
        {

        }
    }
}
