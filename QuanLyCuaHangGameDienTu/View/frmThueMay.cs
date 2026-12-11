using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmThueMay : Form
    {
        private string maNV;
        int thaotac = 0;
        public frmThueMay(String maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
        }
        private void setTime()
        {
            string gioVao;
            if (DateTime.Now.Hour.ToString().Length == 1)
            {
                gioVao = "0" + DateTime.Now.Hour + ":";
            }
            else
            {
                gioVao = DateTime.Now.Hour.ToString() + ":";
            }
            if (DateTime.Now.Minute.ToString().Length == 1)
            {
                gioVao += "0" + DateTime.Now.Minute;
            }
            else
            {
                gioVao += DateTime.Now.Minute;
            }
            txtGioVao.Text = gioVao;
            string ngayThue;
            string day = DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString();

            if (day.Length == 1)
            {
                ngayThue = "0" + day;
            }
            else
            {
                ngayThue = day;
            }
            if (month.Length == 1)
            {
                ngayThue += "0" + month;
            }
            else
            {
                ngayThue += month;
            }
            ngayThue += year;
            maskNgayThue.Text = ngayThue;
        }
        private void frmThueMay_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            setTime();
            txtNVThucHien.Text = maNV;
            LoadDataGridView();
            LoadComboBox();
        }
        private void LoadDataGridView()
        {
            string selectCommand = "SELECT * FROM ThueMay ";
            string today = DateTime.Today.ToString();
            if (ckbNgayHomNay.Checked && ckbDangThue.Checked)
            {
                selectCommand += "WHERE NgayThue = '" + today + "' AND TongTien = 0";

            }
            if (ckbNgayHomNay.Checked && ckbDangThue.Checked == false)
            {
                selectCommand += "WHERE NgayThue = '" + today + "'";

            }
            if (ckbNgayHomNay.Checked == false && ckbDangThue.Checked)
            {
                selectCommand += "WHERE TongTien = 0";
            }
            if (ckbNgayHomNay.Checked == false && ckbDangThue.Checked == false)
            {
                // SELECT mặc định 
            }
            selectCommand += " ORDER BY NgayThue ASC"; //sắp xếp theo ngày thuê
            DataTable dt = Functions.GetDataToTable(selectCommand);
            dgvThueMay.DataSource = dt;
            dgvThueMay.Columns[0].HeaderText = "Mã phiên";
            dgvThueMay.Columns[1].HeaderText = "Mã máy";
            dgvThueMay.Columns[2].HeaderText = "Mã khách";
            dgvThueMay.Columns[3].HeaderText = "Giờ vào";
            dgvThueMay.Columns[3].DefaultCellStyle.Format = "HH:mm";
            dgvThueMay.Columns[4].HeaderText = "Giờ ra";
            dgvThueMay.Columns[4].DefaultCellStyle.Format = "HH:mm";
            dgvThueMay.Columns[5].HeaderText = "Ngày thuê";
            dgvThueMay.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvThueMay.Columns[6].HeaderText = "Nhân viên thực hiện";
            dgvThueMay.Columns[7].HeaderText = "Tổng tiền";
            dgvThueMay.Columns[8].HeaderText = "Ghi chú";

        }
        private void dgvThueMay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaPhien.Text = dgvThueMay.CurrentRow.Cells[0].Value.ToString();
            setItemInComboBox(cbMaKhach, dgvThueMay.CurrentRow.Cells[2].Value.ToString());
            //Thông tin cố định khi thêm thuê máy là giờ vào, ngày thuê và mã nhân viên
            //Thông tin ko đc nhập là giờ ra và tổng tiền
            if (thaotac == 0)
            {
                setItemInComboBox(cbMaMay, dgvThueMay.CurrentRow.Cells[1].Value.ToString());
                string gioVao;
                DateTime gioVao1;
                if (DateTime.TryParse(dgvThueMay.CurrentRow.Cells[3].Value.ToString(), out gioVao1))
                {
                    //MessageBox.Show(gioVao1 + "");
                    if (gioVao1.Hour.ToString().Length == 1)
                    {
                        gioVao = "0" + gioVao1.Hour + ":";
                    }
                    else
                    {
                        gioVao = gioVao1.Hour.ToString() + ":";
                    }
                    if (gioVao1.Minute.ToString().Length == 1)
                    {
                        gioVao += "0" + gioVao1.Minute;
                    }
                    else
                    {
                        gioVao += gioVao1.Minute;
                    }
                    txtGioVao.Text = gioVao;
                }
                if (dgvThueMay.CurrentRow.Cells[4].Value.ToString() != string.Empty)
                {
                    string gioRa;
                    DateTime gioRa1;
                    if (DateTime.TryParse(dgvThueMay.CurrentRow.Cells[4].Value.ToString(), out gioRa1))
                    {
                        if (gioRa1.Hour.ToString().Length == 1)
                        {
                            gioRa = "0" + gioRa1.Hour + ":";
                        }
                        else
                        {
                            gioRa = gioRa1.Hour.ToString() + ":";
                        }
                        if (gioRa1.Minute.ToString().Length == 1)
                        {
                            gioRa += "0" + gioRa1.Minute;
                        }
                        else
                        {
                            gioRa += gioRa1.Minute;
                        }
                        txtGioRa.Text = gioRa;
                    }
                }
                else
                {
                    txtGioRa.Text = "";
                }

                string ngayThue;
                DateTime ngayThue1;
                if (DateTime.TryParse(dgvThueMay.CurrentRow.Cells[5].Value.ToString(), out ngayThue1))
                {
                    string day = ngayThue1.Day.ToString();
                    string month = ngayThue1.Month.ToString();
                    string year = ngayThue1.Year.ToString();
                    if (day.Length == 1)
                    {
                        ngayThue = "0" + day;
                    }
                    else
                    {
                        ngayThue = day;
                    }
                    if (month.Length == 1)
                    {
                        ngayThue += "0" + month;
                    }
                    else
                    {
                        ngayThue += month;
                    }
                    ngayThue += year;
                    maskNgayThue.Text = ngayThue;
                }
                txtNVThucHien.Text = dgvThueMay.CurrentRow.Cells[6].Value.ToString();
                txtThanhTien.Text = dgvThueMay.CurrentRow.Cells[7].Value.ToString();
            }
            txtGhiChu.Text = dgvThueMay.CurrentRow.Cells[8].Value.ToString();
        }
        private void setItemInComboBox(ComboBox comboBox, string value)
        //Thiết lập item đc chọn trong ô thành Value nếu tìm thấy
        {
            //Ép kiểu về DataTable 
            DataTable item = (DataTable)comboBox.DataSource;
            for (int i = 0; i < item.Rows.Count; i++)
            {
                string id = item.Rows[i][0].ToString(); //Lấy mã (thường là cột 0)
                //MessageBox.Show(id);
                if (id == value)
                {
                    comboBox.SelectedIndex = i;
                    //nếu tìm thấy item trùng với giá trị trong ô trong bảng thì thay item đc chọn trong ComboBox
                    break;
                }
            }
        }
        private string getItemInComboBox(ComboBox cb) //Lấy mã của Item hiện đang được chọn
        {
            DataTable item = (DataTable)cb.DataSource;
            int selectedIndex = cb.SelectedIndex;
            if (selectedIndex != -1) //Nếu có 1 Item đc chọn 
                return item.Rows[selectedIndex][0].ToString();
            else
                return "";
        }
        private void LoadComboBox()
        {
            Functions.FillCombo("SELECT * FROM MayTinh ", cbMaMay, "MaMay", "TenMay"); //Chỉ lấy máy đang trống
            Functions.FillCombo("SELECT * FROM Khach", cbMaKhach, "MaKhach", "TenKhach");
        }
        private void ckbNgayHomNay_CheckedChanged(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
        private void ckbDangThue_CheckedChanged(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            setTime();
        }
        private void resetValue()
        {
            setTime();
            txtMaPhien.Text = string.Empty;
            txtGioRa.Text = string.Empty;
            txtGhiChu.Text = string.Empty;
            txtNVThucHien.Text = maNV;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaPhien.Enabled = true;
            cbMaMay.Enabled = true;
            cbMaKhach.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
            btnTraMay.Enabled = false;
            btnIn.Enabled = false;
            btnLoad.Enabled = true;
            //Khi ở thao tác cho thuê thì chỉ hiện các máy đang trống lên ComboBox
            Functions.FillCombo("SELECT * FROM MayTinh WHERE MaTinhTrang = N'TT01'", cbMaMay, "MaMay", "TenMay");
            thaotac = 1;
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaPhien.Enabled = false;
            cbMaMay.Enabled = false;
            cbMaKhach.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnTraMay.Enabled = true;
            btnIn.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnLoad.Enabled = false;
            //Thoát khỏi trạng thái Thêm thuê máy thì cho combobox về bình thường
            Functions.FillCombo("SELECT * FROM MayTinh", cbMaMay, "MaMay", "TenMay");
            thaotac = 0;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Chuyển trạng thái của máy tính từ "Đang trống" sang "Đang hoạt động"
            if (txtMaPhien.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập mã phiên", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Functions.CheckKey("SELECT * FROM ThueMay WHERE MaSTT = N'" + txtMaPhien.Text.Trim() + "'") != null)
            {
                MessageBox.Show("Mã phiên đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cbMaMay.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy thêm thông tin máy tính trước khi cho thuê", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cbMaKhach.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy thêm thông tin khách hàng trước khi cho thuê", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maPhien = "N'" + txtMaPhien.Text.Trim() + "'";
            string maMay = "N'" + getItemInComboBox(cbMaMay) + "'";
            string maKhach = "N'" + getItemInComboBox(cbMaKhach) + "'";
            string gioVao = "'" + txtGioVao.Text.Trim() + "'";
            string ngayThue = "'" + DateTime.Now + "'";
            string maNhanVien = "N'" + maNV + "'";
            string ghiChu = "N'" + txtGhiChu.Text.Trim() + "'";
            //Không thêm giờ ra, tổng tiền thêm vào là 0 
            string insertCommand = "INSERT INTO ThueMay (MaSTT, MaMay, MaKhach, GioVao, NgayThue," +
            " MaNV, TongTien, GhiChu) " +
            "VALUES (" + maPhien + ", " + maMay + ", " + maKhach + ", " + gioVao + ", " +
            ngayThue + ", " + maNhanVien + ", 0, " + ghiChu + ")";
            //Chuyển tình trạng sang Online ("Đang hoạt động") là TT02
            string chuyenTrangThaiSangOnlineCommand = "UPDATE MayTinh SET MaTinhTrang = N'TT02' " +
                                                      "WHERE MaMay = " + maMay;
            //MessageBox.Show(chuyenTrangThaiSangOnline);
            DialogResult result = MessageBox.Show("Xác nhận cho thuê máy tính có mã " + getItemInComboBox(cbMaMay) + "-" + cbMaMay.Text,
                "Xác nhận cho thuê", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (Functions.RunSql(insertCommand))
                {
                    if (Functions.RunSql(chuyenTrangThaiSangOnlineCommand))
                    {
                        MessageBox.Show("Cho khách hàng " + cbMaKhach.Text + " thuê thành công", "",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataGridView();
                        resetValue();
                        Functions.FillCombo("SELECT * FROM MayTinh WHERE MaTinhTrang = N'TT01'", cbMaMay, "MaMay", "TenMay");
                    }
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvThueMay.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaPhien.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string updateCommand = "UPDATE ThueMay SET GhiChu = N'" + txtGhiChu.Text + "' " +
                "WHERE MaSTT = N'" + txtMaPhien.Text + "'";
            if (Functions.RunSql(updateCommand))
            {
                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGridView();
                resetValue();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvThueMay.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaPhien.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtThanhTien.Text.Trim().Equals("0"))
            {
                MessageBox.Show("Phiên thuê chưa kết thúc, không thể xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiên thuê có mã: " + txtMaPhien.Text,
                "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            string deleteCommand = "DELETE FROM ThueMay WHERE MaSTT = N'" + txtMaPhien.Text + "'";
            if (result == DialogResult.Yes)
            {
                if (Functions.RunDelSql(deleteCommand))
                {
                    MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
        private void btnTraMay_Click(object sender, EventArgs e)
        {
            if (dgvThueMay.Rows.Count == 0)
            {
                MessageBox.Show("Không còn thông tin thuê máy nào để kết thúc phiên thuê", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaPhien.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 phiên thuê để kết thúc thuê máy", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtThanhTien.Text.Trim().Equals("0") == false) //Thành tiền = 0 thể hiện máy đang thuê
            {
                MessageBox.Show("Phiên thuê này đã kết thúc", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TimeSpan gioVao, gioRa;
            if (TimeSpan.TryParse(txtGioVao.Text, out gioVao))
            {
                gioRa = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, 0);
                //MessageBox.Show(gioVao + " " + gioRa);
                TimeSpan thoiGianThue = gioRa - gioVao;
                int tongThoiGian;
                if (thoiGianThue.Hours == 0) //Thời gian thuê nhỏ hơn 1 giờ thì làm tròn thành 1 giờ 
                {
                    tongThoiGian = 1;
                }
                else
                {
                    //Làm tròn theo 30 phút, ví dụ thuê 2h15 thì tính là 2h, 2h35 thì tính là 3h 
                    if (thoiGianThue.Minutes <= 30)
                        tongThoiGian = thoiGianThue.Hours;
                    else
                        tongThoiGian = thoiGianThue.Hours + 1;
                }
                //MessageBox.Show(tongThoiGian + " ");
                DialogResult result = MessageBox.Show("Xác nhận kết thúc phiên thuê " + txtMaPhien.Text,
                    "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //Lấy mã phòng theo mã máy tính 
                    string maMay = "N'" + getItemInComboBox(cbMaMay) + "'";
                    string layMaPhongTheoMaMayCommand = "SELECT MaPhong FROM MayTinh WHERE MaMay = " + maMay;
                    DataTable tblMay = Functions.GetDataToTable(layMaPhongTheoMaMayCommand);
                    if (tblMay.Rows.Count == 1)
                    {
                        //Lấy đơn giá thuê giờ theo mã phòng 
                        string maPhong = "N'" + tblMay.Rows[0][0].ToString() + "'";
                        string layDonGiaTheoMaPhongCommand = "SELECT d.DonGiaThueGio FROM Phong p INNER JOIN DonGia d " +
                        "ON p.MaPhong = d.MaPhong WHERE p.MaPhong = " + maPhong;
                        DataTable tblDonGia = Functions.GetDataToTable(layDonGiaTheoMaPhongCommand);
                        if (tblDonGia.Rows.Count == 1)
                        {
                            string donGia = tblDonGia.Rows[0][0].ToString();
                            float donGiaThueGio;
                            if (float.TryParse(donGia, out donGiaThueGio))
                            {
                                //MessageBox.Show(donGiaThueGio + " ");
                                float tongTien = tongThoiGian * donGiaThueGio;
                                string updateCommand = "UPDATE ThueMay SET GioRa = '" + gioRa + "', " +
                                    "TongTien = " + tongTien + " WHERE MaSTT = N'" + txtMaPhien.Text.Trim() + "'";
                                //MessageBox.Show(updateCommand);
                                string chuyenTrangThaiVeOffline = "UPDATE MayTinh SET MaTinhTrang = N'TT01' " +
                                    "WHERE MaMay = " + maMay;
                                //MessageBox.Show(chuyenTrangThaiVeOffline);
                                if (Functions.RunSql(updateCommand))
                                {
                                    if (Functions.RunSql(chuyenTrangThaiVeOffline))
                                    {
                                        MessageBox.Show("Đã kết thúc phiên thuê của khách hàng " + cbMaKhach.Text +
                                        " với thời gian thuê là " + thoiGianThue.Hours + "h:" + thoiGianThue.Minutes +
                                        "p, tổng tiền thuê là: " + tongTien + "đ", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        LoadDataGridView();
                                        resetValue();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (dgvThueMay.Rows.Count == 0)
            {
                MessageBox.Show("Không có phiếu thuê nào để in", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaPhien.Text == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 phiên thuê", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtThanhTien.Text.Trim().Equals("0"))
            {
                MessageBox.Show("Phiên thuê chưa kết thúc, không thể in", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook; //Trong 1 chương trình Excel có nhiều Workbook
            COMExcel.Worksheet exSheet; //Trong 1 Workbook có nhiều Worksheet
            COMExcel.Range exRange;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = exBook.Worksheets[1];
            exRange = exSheet.Cells[1][1];
            exRange.Range["D1:G3"].Font.Size = 24; // cỡ chữ
            exRange.Range["D1:G3"].Font.Name = "Calibri"; //kiểu chữ
            exRange.Range["D1:G3"].Font.Bold = true; //bôi đậm 
            exRange.Range["D1:G3"].MergeCells = true; // merge các cột lại 
            exRange.Range["D1:G3"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter; // căn giữa hàng ngang
            exRange.Range["D1:G3"].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter; //căn giữa hàng dọc
            exRange.Range["D1:G3"].Value = "QUÁN NET ANH BA"; //Text hiển thị

            //Độ rộng cột
            exRange.Range["D1:D1"].ColumnWidth = 13;
            exRange.Range["F1:F1"].ColumnWidth = 13;
            exRange.Range["E1:E1"].ColumnWidth = 10;
            exRange.Range["G1:G1"].ColumnWidth = 11.67;
            exRange.Range["H1:H1"].ColumnWidth = 10;

            //Độ rộng hàng
            exRange.Range["D10:G10"].RowHeight = 9;
            exRange.Range["D12:G12"].RowHeight = 9;
            exRange.Range["D14:G14"].RowHeight = 9;
            exRange.Range["D16:G16"].RowHeight = 9;
            exRange.Range["D18:G18"].RowHeight = 9;
            exRange.Range["D20:G20"].RowHeight = 9;
            exRange.Range["D22:G22"].RowHeight = 9;
            exRange.Range["D24:G24"].RowHeight = 9;
            exRange.Range["D27:G27"].RowHeight = 9;

            exRange.Range["E4:E4"].Font.Size = 11;
            exRange.Range["E4:E4"].Font.Name = "Calibri";
            exRange.Range["E4:E4"].Font.Bold = true;
            exRange.Range["E4:E4"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["E4:E4"].Value = "Điện thoại:";

            exRange.Range["F4:G4"].Font.Size = 11;
            exRange.Range["F4:G4"].Font.Name = "Calibri";
            exRange.Range["F4:G4"].MergeCells = true;
            exRange.Range["F4:G4"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["F4:G4"].Value = "(08)69642809";

            exRange.Range["D5:D5"].Font.Size = 11;
            exRange.Range["D5:D5"].Font.Name = "Calibri";
            exRange.Range["D5:D5"].Font.Bold = true;
            exRange.Range["D5:D5"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range["D5:D5"].Value = "Địa chỉ:";

            exRange.Range["E5:G5"].Font.Size = 11;
            exRange.Range["E5:G5"].Font.Name = "Calibri";
            exRange.Range["E5:G5"].MergeCells = true;
            exRange.Range["E5:G5"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["E5:G5"].Value = "225 P.Thạch Bàn, Q.Long Biên, Hà Nội";

            exRange.Range["D7:G7"].RowHeight = 30;
            exRange.Range["D7:G7"].Font.Size = 16;
            exRange.Range["D7:G7"].Font.Name = "Calibri";
            exRange.Range["D7:G7"].Font.Bold = true;
            exRange.Range["D7:G7"].MergeCells = true;
            exRange.Range["D7:G7"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D7:G7"].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D7:G7"].Value = "HÓA ĐƠN THUÊ MÁY";

            exRange.Range["D8:G8"].RowHeight = 21;
            exRange.Range["D8:G8"].Font.Size = 13;
            exRange.Range["D8:G8"].Font.Name = "Calibri";
            exRange.Range["D8:G8"].MergeCells = true;
            exRange.Range["D8:G8"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D8:G8"].VerticalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D8:G8"].Value = "Mã phiên: " + txtMaPhien.Text;

            exRange.Range["D9:G9"].Font.Size = 12;
            exRange.Range["D9:G9"].Font.Name = "Calibri";
            exRange.Range["D9:G9"].MergeCells = true;
            exRange.Range["D9:G9"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D9:G9"].Value = "Ngày thuê: " + maskNgayThue.Text;

            exRange.Range["D11:G11"].Font.Size = 12;
            exRange.Range["D11:G11"].Font.Name = "Calibri";
            exRange.Range["D11:G11"].MergeCells = true;
            exRange.Range["D11:G11"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D11:G11"].Value = "Khách hàng: " + cbMaKhach.Text;

            string layTenNhanVien = "SELECT TenNV FROM NhanVien WHERE MaNV = N'" + txtNVThucHien.Text + "'";
            DataTable tblNhanVien = Functions.GetDataToTable(layTenNhanVien);
            string tenNhanVien = "";
            if (tblNhanVien.Rows.Count == 1)
            {
                tenNhanVien = tblNhanVien.Rows[0][0].ToString();
            }
            exRange.Range["D13:G13"].Font.Size = 12;
            exRange.Range["D13:G13"].Font.Name = "Calibri";
            exRange.Range["D13:G13"].MergeCells = true;
            exRange.Range["D13:G13"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D13:G13"].Value = "Nhân viên thực hiện: " + tenNhanVien;

            exRange.Range["D15:G15"].Font.Size = 12;
            exRange.Range["D15:G15"].Font.Name = "Calibri";
            exRange.Range["D15:G15"].MergeCells = true;
            exRange.Range["D15:G15"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D15:G15"].Value = "Máy thuê: " + cbMaMay.Text;

            exRange.Range["D17:G17"].Font.Size = 12;
            exRange.Range["D17:G17"].Font.Name = "Calibri";
            exRange.Range["D17:G17"].MergeCells = true;
            exRange.Range["D17:G17"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;

            string layPhongChoiCommand = "SELECT p.TenPhong, p.LoaiPhong, d.DonGiaThueGio FROM MayTinh mt INNER JOIN " +
                "Phong p ON mt.MaPhong = p.MaPhong INNER JOIN DonGia d ON p.MaPhong = d.MaPhong " +
                "WHERE MaMay = N'" + getItemInComboBox(cbMaMay) + "'";
            DataTable dt = Functions.GetDataToTable(layPhongChoiCommand);
            if (dt.Rows.Count == 1)
            {
                if (dt.Rows[0][1].ToString() == string.Empty)
                {
                    exRange.Range["D17:G17"].Value = "Phòng chơi: " + dt.Rows[0][0].ToString();
                }
                else
                {
                    exRange.Range["D17:G17"].Value = "Loại phòng chơi: " + dt.Rows[0][1].ToString();
                }
            }

            exRange.Range["D19:G19"].Font.Size = 12;
            exRange.Range["D19:G19"].Font.Name = "Calibri";
            exRange.Range["D19:G19"].MergeCells = true;
            exRange.Range["D19:G19"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D19:G19"].Value = "Đơn giá thuê giờ: " + dt.Rows[0][2].ToString() + "đ";

            exRange.Range["D21:E21"].Font.Size = 12;
            exRange.Range["D21:E21"].Font.Name = "Calibri";
            exRange.Range["D21:E21"].MergeCells = true;
            exRange.Range["D21:E21"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D21:E21"].Value = "Giờ vào: " + txtGioVao.Text;

            exRange.Range["F21:G21"].Font.Size = 12;
            exRange.Range["F21:G21"].Font.Name = "Calibri";
            exRange.Range["F21:G21"].MergeCells = true;
            exRange.Range["F21:G21"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["F21:G21"].Value = "Giờ ra: " + txtGioRa.Text;

            TimeSpan tongThoiGian = TimeSpan.Parse(txtGioRa.Text) - TimeSpan.Parse(txtGioVao.Text);
            exRange.Range["D23:G23"].Font.Size = 12;
            exRange.Range["D23:G23"].Font.Name = "Calibri";
            exRange.Range["D23:G23"].Font.Bold = true;
            exRange.Range["D23:G23"].MergeCells = true;
            exRange.Range["D23:G23"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D23:G23"].Value = "Tổng thời gian thuê: " +
                tongThoiGian.Hours + " tiếng " + tongThoiGian.Minutes + " phút";

            exRange.Range["D25:G25"].Font.Size = 12;
            exRange.Range["D25:G25"].Font.Name = "Calibri";
            exRange.Range["D25:G25"].Font.Bold = true;
            exRange.Range["D25:G25"].MergeCells = true;
            exRange.Range["D25:G25"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D25:G25"].Value = "Tổng tiền thuê: " + txtThanhTien.Text + "đ";

            exRange.Range["D26:G26"].Font.Size = 12;
            exRange.Range["D26:G26"].Font.Name = "Calibri";
            exRange.Range["D26:G26"].Font.Bold = true;
            exRange.Range["D26:G26"].MergeCells = true;
            exRange.Range["D26:G26"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["D26:G26"].Value = "Bằng chữ: " + Functions.ChuyenSoSangChu(txtThanhTien.Text);

            exRange.Range["D28:G28"].Font.Size = 12;
            exRange.Range["D28:G28"].Font.Name = "Calibri";
            exRange.Range["D28:G28"].Font.Italic = true;
            exRange.Range["D28:G28"].MergeCells = true;
            exRange.Range["D28:G28"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D28:G28"].Value = "Cảm ơn và hẹn gặp lại";

            exSheet.Name = "Phiếu thuê máy " + txtMaPhien.Text;
            exApp.Visible = true;
        }
    }
}
