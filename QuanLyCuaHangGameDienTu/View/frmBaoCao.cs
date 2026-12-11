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
using System.Xml.Linq;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmBaoCao : Form
    {
        string ngayBD;
        string ngayKT;

        public frmBaoCao()
        {
            InitializeComponent();
            string ngayBatDau = "01";
            if (DateTime.Now.Month.ToString().Length == 1)
            {
                ngayBatDau += "/0" + DateTime.Now.Month.ToString();
            }
            else
            {
                ngayBatDau += DateTime.Now.Month.ToString();
            }
            ngayBatDau += "/" + DateTime.Now.Year.ToString();
            //MessageBox.Show(ngayBatDau);
            maskNgayBatDau.Text = ngayBatDau;
            maskNgayKetThuc.Text = chinhSuaNgay(DateTime.Now);
            lblDoanhThu1.Text = "0đ";
            lblChiPhi1.Text = "0đ";
            lblSoGio1.Text = "0";
            lblPhongChoi1.Text = "";
        }
        private void LoadDgvDoanhThu(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string layDoanhThu = "SELECT t.MaSTT, mt.TenMay, p.TenPhong, k.TenKhach, nv.TenNV, t.NgayThue, " +
            "t.TongTien FROM ThueMay t " +
            "INNER JOIN MayTinh mt ON t.MaMay = mt.MaMay " +
            "INNER JOIN Khach k ON t.MaKhach = k.MaKhach " +
            "INNER JOIN NhanVien nv ON t.MaNV = nv.MaNV " +
            "INNER JOIN Phong p ON mt.MaPhong = p.MaPhong " +
            "WHERE NgayThue >= '" + ngayBatDau + "' AND NgayThue <= '" + ngayKetThuc + "'" + 
            "AND TongTien <> 0 ORDER BY t.NgayThue ASC";
            dgvDoanhThu.DataSource = Functions.GetDataToTable(layDoanhThu);
            dgvDoanhThu.Columns[0].HeaderText = "Mã phiên";
            dgvDoanhThu.Columns[1].HeaderText = "Tên máy";
            dgvDoanhThu.Columns[2].HeaderText = "Tên phòng";
            dgvDoanhThu.Columns[3].HeaderText = "Tên khách";
            dgvDoanhThu.Columns[4].HeaderText = "Nhân viên thực hiện";
            dgvDoanhThu.Columns[5].HeaderText = "Ngày thuê";
            dgvDoanhThu.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDoanhThu.Columns[6].HeaderText = "Tổng tiền";
            string tinhDoanhThu = "SELECT SUM(TongTien) FROM ThueMay " +
            "WHERE NgayThue >= '" + ngayBatDau + "' AND NgayThue <= '" + ngayKetThuc + "' " + 
            "AND TongTien <> 0";
            DataTable tbltongDoanhThu = Functions.GetDataToTable(tinhDoanhThu);
            if (tbltongDoanhThu.Rows.Count == 1)
            {
                if (tbltongDoanhThu.Rows[0][0] != DBNull.Value)
                {
                    float tongDoanhThu = float.Parse(tbltongDoanhThu.Rows[0][0].ToString());
                    lblDoanhThu1.Text = tongDoanhThu.ToString("N01") + "đ";
                }
                else
                {
                    lblDoanhThu1.Text = "0";
                }
            }
        }
        private void LoadSoGio(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string laySoGio = "SELECT GioVao, GioRa FROM ThueMay " +
            "WHERE NgayThue >= '" + ngayBatDau + "' AND NgayThue <= '" + ngayKetThuc + "'" +
            "AND TongTien <> 0";
            DataTable tblSoGio = Functions.GetDataToTable(laySoGio);
            int tongSoGio = tinhTongSoGio(tblSoGio);
            lblSoGio1.Text = tongSoGio.ToString("N0");
        }
        private int tinhTongSoGio(DataTable tblSoGio)
        {
            int tongSoGio = 0;
            for (int i = 0; i < tblSoGio.Rows.Count; i++)
            {
                DateTime gioVao = DateTime.Parse(tblSoGio.Rows[i][0].ToString());
                DateTime gioRa = DateTime.Parse(tblSoGio.Rows[i][1].ToString());
                TimeSpan thoiGianThue = new TimeSpan(gioRa.Hour, gioRa.Minute, 0) - new TimeSpan(gioVao.Hour, gioVao.Minute, 0);
                if (thoiGianThue.Hours == 0)
                {
                    tongSoGio++;
                }
                else
                {
                    if (thoiGianThue.Minutes >= 30)
                    {
                        tongSoGio += thoiGianThue.Hours + 1;
                    }
                    else
                    {
                        tongSoGio += thoiGianThue.Hours;
                    }
                }
            }
            return tongSoGio;
        }
        private void LoadPhongChoiNhieuNhat(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string laySoPhongChoiNhieuNhat = "SELECT TOP 1 COUNT(p.MaPhong), p.TenPhong FROM ThueMay t " +
                "INNER JOIN MayTinh mt ON t.MaMay = mt.MaMay " +
                "INNER JOIN Phong p ON mt.MaPhong = p.MaPhong " +
                "WHERE NgayThue >= '" + ngayBatDau + "' AND NgayThue <= '" + ngayKetThuc + "' " +
                "AND TongTien <> 0 " + "GROUP BY p.MaPhong, p.TenPhong ORDER BY COUNT(p.MaPhong) DESC";
            DataTable tblTenPhong = Functions.GetDataToTable(laySoPhongChoiNhieuNhat);
            if(tblTenPhong.Rows.Count == 1)
            {
                lblPhongChoi1.Text = tblTenPhong.Rows[0][1].ToString();
            }
            else
            {
                lblPhongChoi1.Text = "";
            }
        }
        private void LoadChiPhi(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string layChiPhi = "SELECT bt.MaBaoTri, nbt.TenNhaBaoTri, nn.TenNguyenNhan, gp.TenGiaiPhap, " +
            "bt.NgayBaoTri, bt.TongChiPhi FROM BaoTri bt " +
            "INNER JOIN NhaBaoTri nbt ON bt.MaNhaBaoTri = nbt.MaNhaBaoTri " +
            "INNER JOIN NguyenNhan nn ON bt.MaNguyenNhan = nn.MaNguyenNhan " +
            "INNER JOIN GiaiPhap gp ON bt.MaGiaiPhap = gp.MaGiaiPhap " +
            "WHERE bt.NgayBaoTri >= '" + ngayBatDau + "' AND bt.NgayBaoTri <= '" + ngayKetThuc + "' AND bt.TongChiPhi <> 0 ORDER BY bt.NgayBaoTri ASC";
            dgvChiPhi.DataSource = Functions.GetDataToTable(layChiPhi);
            dgvChiPhi.Columns[0].HeaderText = "Mã bảo trì";
            dgvChiPhi.Columns[1].HeaderText = "Nhà bảo trì";
            dgvChiPhi.Columns[2].HeaderText = "Nguyên nhân";
            dgvChiPhi.Columns[3].HeaderText = "Giải pháp";
            dgvChiPhi.Columns[4].HeaderText = "Ngày bảo trì";
            dgvChiPhi.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvChiPhi.Columns[5].HeaderText = "Tổng chi phí";
            string tinhChiPhi = "SELECT SUM(TongChiPhi) FROM BaoTri " +
            "WHERE NgayBaoTri >= '" + ngayBatDau + "' AND NgayBaoTri <= '" + ngayKetThuc + "' AND TongChiPhi <> 0 ";
            DataTable tblTongChiPhi = Functions.GetDataToTable(tinhChiPhi);
            if(tblTongChiPhi.Rows.Count == 1)
            {
                if (tblTongChiPhi.Rows[0][0] != DBNull.Value)
                {
                    float tongChiPhi = float.Parse(tblTongChiPhi.Rows[0][0].ToString());
                    lblChiPhi1.Text = tongChiPhi.ToString("N01") + "đ";
                }
                else
                {
                    lblChiPhi1.Text = "0";
                }
            }
        }
        private string chinhSuaNgay(DateTime ngay)
        {
            string ngayText = "";
            if (ngay.Day < 10)
            {
                ngayText += "0" + ngay.Day + "/";
            }
            else
            {
                ngayText += ngay.Day + "/";
            }
            if (ngay.Month < 10)
            {
                ngayText += "0" + ngay.Month + "/";
            }
            else
            {
                ngayText += ngay.Month + "/";
            }
            ngayText += ngay.Year;
            return ngayText;
        }
        private void datNgayBDvaNgayKT(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            ngayBD = ""; ngayKT = "";
            ngayBD += chinhSuaNgay(ngayBatDau);
            ngayKT += chinhSuaNgay(ngayKetThuc);
        }
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            DateTime ngayBatDau;
            DateTime ngayKetThuc;
            if(maskNgayBatDau.MaskFull == false)
            {
                MessageBox.Show("Bạn chưa nhập đầy đủ ngày bắt đầu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if(DateTime.TryParseExact(maskNgayBatDau.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayBatDau) == false)
                {
                    MessageBox.Show("Ngày bắt đầu không hợp lệ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (maskNgayKetThuc.MaskFull == false)
            {
                MessageBox.Show("Bạn chưa nhập đầy đủ ngày kết thúc", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (DateTime.TryParseExact(maskNgayKetThuc.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayKetThuc) == false)
                {
                    MessageBox.Show("Ngày kết thúc không hợp lệ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if(DateTime.Compare(ngayBatDau, ngayKetThuc) > 0) //Nếu ngày bắt đầu lớn ngày kết thúc
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            btnXuatBaoCao.Enabled = true;
            LoadDgvDoanhThu(ngayBatDau, ngayKetThuc);
            LoadSoGio(ngayBatDau, ngayKetThuc);
            LoadPhongChoiNhieuNhat(ngayBatDau, ngayKetThuc);
            LoadChiPhi(ngayBatDau, ngayKetThuc);
            datNgayBDvaNgayKT(ngayBatDau, ngayKetThuc);
        }
        
        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            DateTime ngayBatDau;
            DateTime ngayKetThuc;
            DateTime.TryParseExact(ngayBD, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayBatDau);
            DateTime.TryParseExact(ngayKT, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayKetThuc);
            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook; //Trong 1 chương trình Excel có nhiều Workbook
            COMExcel.Worksheet exSheet; //Trong 1 Workbook có nhiều Worksheet
            COMExcel.Range exRange;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = exBook.Worksheets[1];
            exRange = exSheet.Cells[1][1];

            exRange.Range["D1:D1"].ColumnWidth = 18;
            exRange.Range["E1:E1"].ColumnWidth = 20;
            exRange.Range["F1:F1"].ColumnWidth = 25;
            exRange.Range["G1:G1"].ColumnWidth = 25;

            exRange.Range["D3:G5"].Font.Size = 24;
            exRange.Range["D3:G5"].Font.Name = "Calibri";
            exRange.Range["D3:G5"].Font.Bold = true;
            exRange.Range["D3:G5"].MergeCells = true;
            exRange.Range["D3:G5"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D3:G5"].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D3:G5"].Value = "BÁO CÁO DOANH THU VÀ CHI PHÍ";

            exRange.Range["D6:G6"].Font.Size = 14;
            exRange.Range["D6:G6"].Font.Name = "Calibri";
            exRange.Range["D6:G6"].MergeCells = true;
            exRange.Range["D6:G6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D6:G6"].Value = "Từ ngày: " + ngayBD + "              " + "đến ngày: " + ngayKT;

            int currentRow = 8;
            int startRow = 9; //lưu vị trí hàng bắt đầu bảng 
            int endRow = 12; //lưu vị trí hàng kết thúc bảng 
            int soTuan = 1;
            double soNgay = (ngayKetThuc - ngayBatDau).Days + 1; // số ngày giữa ngày bắt đầu và ngày kết thúc
            if (soNgay % 7 == 0) // tính số tuần theo số ngày 
                soTuan = (int) soNgay / 7;
            else
                soTuan = (int) Math.Ceiling((decimal) soNgay / 7);
            DateTime startDay = ngayBatDau; 
            
            for (int i = 1; i <= soTuan; i++)
            {
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Size = 14;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Name = "Calibri";
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Bold = true;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Value = "TUẦN: " + i;
                currentRow++; //xuống dòng sau khi điền Tuần
                startRow = currentRow;

                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Size = 13;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Bold = true;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Value = "Ngày";

                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Size = 13;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Bold = true;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Value = "Thời gian sử dụng";

                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Size = 13;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Bold = true;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Value = "Doanh thu";

                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Size = 13;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Bold = true;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Value = "Chi phí bảo trì";
                currentRow++; //xuống dòng sau khi điền Tiêu đề bảng 

                int tongThoiGianSuDung = 0;
                float tongDoanhThu = 0;
                float tongChiPhi = 0;
                for(int j = 0; j < 7; j++)
                {
                    exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Size = 12;
                    exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Bold = true;
                    exRange.Range["D" + currentRow + ":" + "D" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                    exRange.Range["D" + currentRow + ":" + "D" + currentRow].Value = "'" + chinhSuaNgay(startDay);

                    exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Size = 12;
                    exRange.Range["E" + currentRow + ":" + "E" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;


                    exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Size = 12;
                    exRange.Range["F" + currentRow + ":" + "F" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;


                    exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Size = 12;
                    exRange.Range["G" + currentRow + ":" + "G" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;


                    int thoiGianSuDung;
                    float doanhThu;
                    float chiPhiBaoTri;
                    string layGioChoi = "SELECT GioVao, GioRa FROM ThueMay WHERE NgayThue = '" + startDay + "'" +
                        " AND TongTien <> 0";
                    DataTable tblGioChoi = Functions.GetDataToTable(layGioChoi);
                     
                    if(tblGioChoi.Rows.Count != 0)
                    {
                        thoiGianSuDung = tinhTongSoGio(tblGioChoi);
                        tongThoiGianSuDung += thoiGianSuDung;
                        exRange.Range["E" + currentRow + ":" + "E" + currentRow].Value = thoiGianSuDung;
                    }
                    else
                    {
                        exRange.Range["E" + currentRow + ":" + "E" + currentRow].Value = 0;
                    }
                    string layDoanhThu = "SELECT SUM(TongTien) FROM ThueMay WHERE NgayThue = '" + startDay + "'" + 
                        " AND TongTien <> 0";
                    DataTable tblDoanhThu = Functions.GetDataToTable(layDoanhThu);
                    if(tblDoanhThu.Rows[0][0] != DBNull.Value)
                    {
                        doanhThu = float.Parse(tblDoanhThu.Rows[0][0].ToString());
                        tongDoanhThu += doanhThu;
                        exRange.Range["F" + currentRow + ":" + "F" + currentRow].Value = doanhThu.ToString("N0");
                    }
                    else
                    {
                        exRange.Range["F" + currentRow + ":" + "F" + currentRow].Value = 0.0;
                    }
                    
                    string layChiPhi = "SELECT SUM(TongChiPhi) FROM BaoTri WHERE NgayBaoTri = '" + startDay + "'";
                    DataTable tblChiPhi = Functions.GetDataToTable(layChiPhi);
                    if(tblChiPhi.Rows[0][0] != DBNull.Value)
                    {
                        chiPhiBaoTri = float.Parse(tblChiPhi.Rows[0][0].ToString());    
                        tongChiPhi += chiPhiBaoTri;
                        exRange.Range["G" + currentRow + ":" + "G" + currentRow].Value = chiPhiBaoTri.ToString("N0");
                    }
                    else
                    {
                        exRange.Range["G" + currentRow + ":" + "G" + currentRow].Value = 0.0;
                    }
                    startDay = startDay.AddDays(1); //duyệt ngày tiếp theo 
                    currentRow++; //xuống dòng để điền Ngày tiếp theo 
                    soNgay--;
                    if (soNgay == 0) //nếu đã duyệt hết ngày 
                        break;
                }
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Size = 13;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Bold = true;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Value = "Tổng cộng:";

                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Size = 13;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Bold = true;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Value = tongThoiGianSuDung.ToString("N0");

                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Size = 13;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Bold = true;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Value = tongDoanhThu.ToString("N0");

                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Size = 13;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Bold = true;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Value = tongChiPhi.ToString("N0");

                currentRow++; //xuống dòng để điền tổng cộng bằng chữ 

                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Size = 13;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Font.Bold = true;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["D" + currentRow + ":" + "D" + currentRow].Value = "Bằng chữ:";

                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Size = 13;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Font.Bold = true;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].WrapText = true;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["E" + currentRow + ":" + "E" + currentRow].Value = (Functions.ChuyenSoSangChu(tongThoiGianSuDung.ToString("N0"))).Replace("đồng", "giờ");


                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Size = 13;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Font.Bold = true;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].WrapText = true;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["F" + currentRow + ":" + "F" + currentRow].Value = Functions.ChuyenSoSangChu(tongDoanhThu.ToString("N0"));

                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Size = 13;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Font.Bold = true;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].WrapText = true;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
                exRange.Range["G" + currentRow + ":" + "G" + currentRow].Value = Functions.ChuyenSoSangChu(tongChiPhi.ToString("N0"));

                endRow = currentRow;
                exRange.Range["D" + startRow + ":" + "G" + endRow].Borders[COMExcel.XlBordersIndex.xlEdgeLeft].LineStyle = COMExcel.XlLineStyle.xlContinuous;
                exRange.Range["D" + startRow + ":" + "G" + endRow].Borders[COMExcel.XlBordersIndex.xlEdgeRight].LineStyle = COMExcel.XlLineStyle.xlContinuous;
                exRange.Range["D" + startRow + ":" + "G" + endRow].Borders[COMExcel.XlBordersIndex.xlEdgeTop].LineStyle = COMExcel.XlLineStyle.xlContinuous;
                exRange.Range["D" + startRow + ":" + "G" + endRow].Borders[COMExcel.XlBordersIndex.xlEdgeBottom].LineStyle = COMExcel.XlLineStyle.xlContinuous;

                currentRow +=2;//xuống 2 dòng để chuyền sang Tuần mới 
            }
            exSheet.Name = "Báo cáo doanh thu và chí phí";
            exApp.Visible = true;
        }
    }
}
