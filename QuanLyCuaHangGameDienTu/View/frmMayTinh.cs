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
    public partial class frmMayTinh : Form
    {
        int thaotac = 0;
        public frmMayTinh()
        {
            InitializeComponent();
        }
        private void frmMayTinh_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
            LoadDataGridView();
            LoadComboBox();
        }
        private void LoadDataGridView()
        {
            string selectCommand = "SELECT MaMay, TenMay, MaPhong, MaOCung, MaDungLuong, MaChip, MaRam, " +
                "MaTocDo, MaMH, MaChuot, MaBanPhim, MaODia, MaLoa, MaTinhTrang, GhiChu FROM MayTinh";
            dgvMayTinh.DataSource = Functions.GetDataToTable(selectCommand);
            dgvMayTinh.Columns[0].HeaderText = "Mã máy";
            dgvMayTinh.Columns[1].HeaderText = "Tên máy";
            dgvMayTinh.Columns[2].HeaderText = "Mã phòng";
            dgvMayTinh.Columns[3].HeaderText = "Mã ổ cứng";
            dgvMayTinh.Columns[4].HeaderText = "Mã dung lượng";
            dgvMayTinh.Columns[5].HeaderText = "Mã chip";
            dgvMayTinh.Columns[6].HeaderText = "Mã ram";
            dgvMayTinh.Columns[7].HeaderText = "Mã tốc độ";
            dgvMayTinh.Columns[8].HeaderText = "Mã màn hình";
            dgvMayTinh.Columns[9].HeaderText = "Mã chuột";
            dgvMayTinh.Columns[10].HeaderText = "Mã bàn phím";
            dgvMayTinh.Columns[11].HeaderText = "Mã ổ đĩa";
            dgvMayTinh.Columns[12].HeaderText = "Mã loa";
            dgvMayTinh.Columns[13].HeaderText = "Mã tình trạng";
            dgvMayTinh.Columns[14].HeaderText = "Ghi chú";
            dgvMayTinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   
        }
        private void dgvMayTinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaMay.Text = dgvMayTinh.CurrentRow.Cells[0].Value.ToString();
            txtTenMay.Text = dgvMayTinh.CurrentRow.Cells[1].Value.ToString();
            setItemInComboBox(cbPhong, dgvMayTinh.CurrentRow.Cells[2].Value.ToString());
            setItemInComboBox(cbOCung, dgvMayTinh.CurrentRow.Cells[3].Value.ToString());
            setItemInComboBox(cbDungLuong, dgvMayTinh.CurrentRow.Cells[4].Value.ToString());
            setItemInComboBox(cbChip, dgvMayTinh.CurrentRow.Cells[5].Value.ToString());
            setItemInComboBox(cbRam, dgvMayTinh.CurrentRow.Cells[6].Value.ToString());
            setItemInComboBox(cbTocDo, dgvMayTinh.CurrentRow.Cells[7].Value.ToString());
            setItemInComboBox(cbManHinh, dgvMayTinh.CurrentRow.Cells[8].Value.ToString());
            setItemInComboBox(cbChuot, dgvMayTinh.CurrentRow.Cells[9].Value.ToString());
            setItemInComboBox(cbBanPhim, dgvMayTinh.CurrentRow.Cells[10].Value.ToString());
            setItemInComboBox(cbODia, dgvMayTinh.CurrentRow.Cells[11].Value.ToString());
            setItemInComboBox(cbLoa, dgvMayTinh.CurrentRow.Cells[12].Value.ToString());
            if(thaotac == 0)
            {
                setItemInComboBox(cbTinhTrang, dgvMayTinh.CurrentRow.Cells[13].Value.ToString());
                string maTinhTrang = getItemInComboBox(cbTinhTrang);
                if (maTinhTrang.Equals("TT02") == false){
                    /*
                         TT01: "Đang trống"
                         TT02: "Đang hoạt động"
                    */
                    /*
                        Nếu máy đang ở trạng thái KHÁC "Đang hoạt động" thì cho sửa
                        Không cho phép sửa trạng thái của máy thành "Đang hoạt động", chỉ có thể thông qua Thuê máy
                        Chỉ những máy đang ở trạng thái "Đang trống" mới được thực hiện cho Thuê máy
                        Khi máy kết thúc phiên Thuê, tự động chuyển về trạng thái "Đang trống"
                        "Đang trống" ----> Bất kì trạng thái nào ngoài "Đang hoạt động"
                        Bất kì trạng thái nào ngoài "Đang hoạt động" ---> "Đang trống
                     */
                    cbTinhTrang.Enabled = true;
                }
                else
                {
                    cbTinhTrang.Enabled = false;
                }
            }
                
            txtGhiChu.Text = dgvMayTinh.CurrentRow.Cells[14].Value.ToString();
        }
        private void setItemInComboBox(ComboBox comboBox, string value) 
            //Thiết lập item đc chọn trong ô thành Value nếu tìm thấy
        {
            //Ép kiểu về DataTable 
            DataTable item = (DataTable)comboBox.DataSource;
            for(int i = 0; i < item.Rows.Count; i++)
            {
                string id = item.Rows[i][0].ToString(); //Lấy mã (thường là cột 0)
                //MessageBox.Show(id);
                if(id == value)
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
            Functions.FillCombo("SELECT MaPhong, TenPhong FROM Phong", cbPhong, "MaPhong", "TenPhong");
            Functions.FillCombo("SELECT MaOCung, TenOCung FROM OCung", cbOCung, "MaOCung", "TenOCung");
            Functions.FillCombo("SELECT MaDungLuong, TenDungLuong FROM DungLuong", cbDungLuong, "MaDungLuong", "TenDungLuong");
            Functions.FillCombo("SELECT MaChip, TenChip FROM Chip", cbChip, "MaChip", "TenChip");
            Functions.FillCombo("SELECT MaRam, TenRam FROM Ram", cbRam, "MaRam", "TenRam");
            Functions.FillCombo("SELECT MaTocDo, TenTocDo FROM TocDo", cbTocDo, "MaTocDo", "TenTocDo");
            Functions.FillCombo("SELECT MaMH, TenMH FROM ManHinh", cbManHinh, "MaMH", "TenMH");
            Functions.FillCombo("SELECT MaChuot, TenChuot FROM Chuot", cbChuot, "MaChuot", "TenChuot");
            Functions.FillCombo("SELECT MaBanPhim, TenBanPhim FROM BanPhim", cbBanPhim, "MaBanPhim", "TenBanPhim");
            Functions.FillCombo("SELECT MaODia, TenODia FROM ODia", cbODia, "MaODia", "TenODia");
            Functions.FillCombo("SELECT MaLoa, TenLoa FROM Loa", cbLoa, "MaLoa", "TenLoa");
            Functions.FillCombo("SELECT MaTinhTrang, TenTinhTrang FROM TinhTrang", cbTinhTrang, "MaTinhTrang", "TenTinhTrang");
        }
        private void resetValue()
        {
            txtMaMay.Text = string.Empty;
            txtTenMay.Text = string.Empty;
            txtGhiChu.Text = string.Empty; 
        }
        private void cbManHinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maManHinh;
            if (cbManHinh.SelectedIndex != -1)
            {
                maManHinh = cbManHinh.SelectedValue.ToString();
                //MessageBox.Show(maManHinh);
                //Lấy mã màn hình đang chọn trên ComboBox từ cơ sở dữ liệu
                DataTable dt = Functions.GetDataToTable("SELECT * FROM ManHinh WHERE MaMH = N'" + maManHinh + "'");
                string coMH;
                //Nếu tìm thấy bản ghi
                if(dt.Rows.Count == 1)
                {
                    coMH = dt.Rows[0][2].ToString(); //Lấy cỡ màn hình của bản ghi đó (cột 3)
                    //Lấy cỡ màn hình theo mã cỡ màn hình của màn hình đã lấy 
                    DataTable dt1 = Functions.GetDataToTable("SELECT * FROM CoManHinh WHERE MaCoMH = N'" + coMH + "'");
                    //Nếu tìm thấy bản ghi
                    if (dt1.Rows.Count == 1)
                    {
                        txtCoMH.Text = dt1.Rows[0][1].ToString();
                    }
                    else
                    {
                        txtCoMH.Text = "";
                    }
                }
            }
        }
        private void cbTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {
            string trangThaiHienTai = dgvMayTinh.CurrentRow.Cells[13].Value.ToString();
            //Nếu trạng thái hiện tại ko phải là Đang hoạt động thì mới thông báo
            if(trangThaiHienTai.Equals("TT02") == false)
            {
                if (cbTinhTrang.SelectedIndex != -1)
                {
                    //Nếu chuyển tình trạng thành đang hoạt động
                    if (getItemInComboBox(cbTinhTrang).Equals("TT02"))
                    {
                        MessageBox.Show("Bạn không thể chuyển tình trạng thành Đang hoạt động", "",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        setItemInComboBox(cbTinhTrang, trangThaiHienTai);
                    }
                }
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaMay.Enabled = true;
            setItemInComboBox(cbTinhTrang, "TT01"); //Mặc định là Đang trống
            cbTinhTrang.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;
            thaotac = 1;
        }
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            resetValue();
            txtMaMay.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            thaotac = 0;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maMay;
            if (txtMaMay.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập mã máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Functions.CheckKey("SELECT * FROM MayTinh WHERE MaMay = N'" + txtMaMay.Text.Trim() + "'") != null)
            {
                MessageBox.Show("Mã máy tính đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtTenMay.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập tên máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            maMay = "N'" + txtMaMay.Text.Trim() + "'";
            string tenMay = "N'" + txtTenMay.Text.Trim() + "'";
            if(cbPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy thêm thông tin phòng chơi trước khi thêm máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maPhong = "N'" + getItemInComboBox(cbPhong) + "'";
            if(cbTinhTrang.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy thêm thông tin tình trạng trước khi thêm máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maTinhTrang = "N'" + getItemInComboBox(cbTinhTrang) + "'";
            string maOCung;
            #region kiểm tra combobox
            if(cbOCung.SelectedIndex != -1)
            {
                maOCung = "N'" + getItemInComboBox(cbOCung) + "'";
            }
            else
            {
                maOCung = "";
            }
            string maDungLuong;
            if(cbDungLuong.SelectedIndex != -1)
            {
                maDungLuong = "N'" + getItemInComboBox(cbDungLuong) + "'";
            }
            else
            {
                maDungLuong = "";
            }
            string maChip;
            if(cbChip.SelectedIndex != -1)
            {
                maChip = "N'" + getItemInComboBox(cbChip) + "'";
            }
            else
            {
                maChip = "";
            }
            string maRam;
            if(cbRam.SelectedIndex != -1)
            {
                maRam = "N'" + getItemInComboBox(cbRam) + "'";
            }
            else
            {
                maRam = "";
            }
            string maTocDo;
            if(cbTocDo.SelectedIndex != -1)
            {
                maTocDo = "N'" + getItemInComboBox(cbTocDo) + "'";
            }
            else
            {
                maTocDo = "";
            }
            string maManHinh;
            if(cbManHinh.SelectedIndex != -1)
            {
                maManHinh = "N'" + getItemInComboBox(cbManHinh) + "'";
            }
            else
            {
                maManHinh = "";
            }
            string maChuot;
            if( cbChuot.SelectedIndex != -1)
            {
                maChuot = "N'" + getItemInComboBox(cbChuot) + "'";
            }
            else
            {
                maChuot = "";
            }
            string maBanPhim;
            if(cbBanPhim.SelectedIndex != -1)
            {
                maBanPhim = "N'" + getItemInComboBox(cbBanPhim) + "'";
            }
            else
            {
                maBanPhim = "";
            }
            string maODia;
            if(cbODia.SelectedIndex != -1)
            {
                maODia = "N'" + getItemInComboBox(cbODia) + "'";
            }
            else
            {
                maODia = "";
            }
            string maLoa;
            if(cbLoa.SelectedIndex != -1)
            {
                maLoa = "N'" + getItemInComboBox(cbLoa) + "'";
            }
            else
            {
                maLoa = "";
            }
            #endregion  //
            string ghiChu = "N'" + txtGhiChu.Text + "'";
            /*MessageBox.Show(maMay + " " + tenMay + " " + maPhong + " " + maOCung + " " + maDungLuong +
            " " + maChip + " " + maRam + " " + maTocDo + " " + maManHinh + " " + maChuot + " " + maBanPhim +
            " " + maODia + " " + maLoa + " " + maTinhTrang + " " + ghiChu);*/
            string insertCommand = "INSERT INTO MayTinh VALUES (" + maMay + ", " + tenMay + ", " + maManHinh + 
                ", " + maChuot + ", " + maBanPhim + ", " + maODia + ", " + maLoa + ", " + maChip + 
                ", " + maRam + ", " + maDungLuong + ", " + maOCung + ", " + maPhong + ", " + maTinhTrang + 
                ", " + ghiChu + ", " + maTocDo + ")";
            string tangSoMayTrongPhongCommand = "";
            DataTable tblphong = Functions.GetDataToTable("SELECT SoMay FROM Phong WHERE MaPhong = " + maPhong);
            if(tblphong.Rows.Count == 1)
            {
                int soMay; // Lấy số máy hiện tại của phòng được chọn
                if(Int32.TryParse(tblphong.Rows[0][0].ToString(), out soMay))
                {
                    //MessageBox.Show(soMay + "");
                    soMay++; // Tăng số máy phòng đó lên 1
                    tangSoMayTrongPhongCommand = "UPDATE Phong SET SoMay = " + soMay + 
                                                 " WHERE MaPhong = " + maPhong;
                    if (Functions.RunSql(insertCommand))
                    {
                        if (Functions.RunSql(tangSoMayTrongPhongCommand)) 
                        {
                            MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataGridView();
                            resetValue();
                        }
                    }
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMayTinh.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if(txtMaMay.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenMay.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Bạn chưa nhập tên máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string maMay = "N'" + txtMaMay.Text.Trim() + "'";
            string tenMay = "N'" + txtTenMay.Text.Trim() + "'";
            if (cbPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy thêm phòng chơi trước khi sửa máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maPhongMoi = "N'" + getItemInComboBox(cbPhong) + "'";
            if (cbTinhTrang.SelectedIndex == -1)
            {
                MessageBox.Show("Hãy thêm tình trạng trước khi sửa máy tính", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maTinhTrang = "N'" + getItemInComboBox(cbTinhTrang) + "'";
            string maOCung;
            #region kiểm tra combobox 
            if (cbOCung.SelectedIndex != -1)
            {
                maOCung = "N'" + getItemInComboBox(cbOCung) + "'";
            }
            else
            {
                maOCung = "";
            }
            string maDungLuong;
            if (cbDungLuong.SelectedIndex != -1)
            {
                maDungLuong = "N'" + getItemInComboBox(cbDungLuong) + "'";
            }
            else
            {
                maDungLuong = "";
            }
            string maChip;
            if (cbChip.SelectedIndex != -1)
            {
                maChip = "N'" + getItemInComboBox(cbChip) + "'";
            }
            else
            {
                maChip = "";
            }
            string maRam;
            if (cbRam.SelectedIndex != -1)
            {
                maRam = "N'" + getItemInComboBox(cbRam) + "'";
            }
            else
            {
                maRam = "";
            }
            string maTocDo;
            if (cbTocDo.SelectedIndex != -1)
            {
                maTocDo = "N'" + getItemInComboBox(cbTocDo) + "'";
            }
            else
            {
                maTocDo = "";
            }
            string maManHinh;
            if (cbManHinh.SelectedIndex != -1)
            {
                maManHinh = "N'" + getItemInComboBox(cbManHinh) + "'";
            }
            else
            {
                maManHinh = "";
            }
            string maChuot;
            if (cbChuot.SelectedIndex != -1)
            {
                maChuot = "N'" + getItemInComboBox(cbChuot) + "'";
            }
            else
            {
                maChuot = "";
            }
            string maBanPhim;
            if (cbBanPhim.SelectedIndex != -1)
            {
                maBanPhim = "N'" + getItemInComboBox(cbBanPhim) + "'";
            }
            else
            {
                maBanPhim = "";
            }
            string maODia;
            if (cbODia.SelectedIndex != -1)
            {
                maODia = "N'" + getItemInComboBox(cbODia) + "'";
            }
            else
            {
                maODia = "";
            }
            string maLoa;
            if (cbLoa.SelectedIndex != -1)
            {
                maLoa = "N'" + getItemInComboBox(cbLoa) + "'";
            }
            else
            {
                maLoa = "";
            }
            #endregion
            string ghiChu = "N'" + txtGhiChu.Text + "'";
            string updateCommand = "UPDATE MayTinh SET TenMay = " + tenMay + ", MaMH = " + maManHinh + ", " +
            "MaChuot = " + maChuot + ", MaBanPhim = " + maBanPhim + ", MaODia = " + maODia + ", " +
            "MaLoa = " + maLoa + ", MaChip = " + maChip + ", MaRam = " + maRam + ", " +
            "MaDungLuong = " + maDungLuong + ", MaOCung = " + maOCung + ", MaPhong = " + maPhongMoi + ", " +
            "MaTinhTrang = " + maTinhTrang + ", GhiChu = " + ghiChu + ", MaTocDo = " + maTocDo + 
            "WHERE MaMay = " + maMay;
            string maPhongCu = "N'" + dgvMayTinh.CurrentRow.Cells[2].Value.ToString() + "'";
            //MessageBox.Show("Ma phong cu: " + maPhongCu + "; Ma phong moi: " + maPhong);
            string giamSoMayPhongCuCommand = "";
            string tangSoMayPhongMoiCommand = "";
            //Nếu mã phòng mới khác mã phòng cũ thì mới thực hiện giảm số máy phòng cũ, tăng số máy phòng mới
            if(maPhongCu.Equals(maPhongMoi) == false)
            {
                DataTable tblPhongCu = Functions.GetDataToTable("SELECT SoMay FROM Phong WHERE MaPhong = " + maPhongCu);
                DataTable tblPhongMoi = Functions.GetDataToTable("SELECT SoMay FROM Phong WHERE MaPhong = " + maPhongMoi);
                if(tblPhongCu.Rows.Count == 1 && tblPhongMoi.Rows.Count == 1)
                {
                    int soMayPhongCu, soMayPhongMoi;
                    if (Int32.TryParse(tblPhongCu.Rows[0][0].ToString(), out soMayPhongCu) &&
                        Int32.TryParse(tblPhongMoi.Rows[0][0].ToString(), out soMayPhongMoi)){
                        //MessageBox.Show("So may phong cu: " + soMayPhongCu + "; So may phong moi: " + soMayPhongMoi);
                        soMayPhongCu--; //giảm số máy phòng cũ
                        soMayPhongMoi++; //tăng số máy phòng mới
                        giamSoMayPhongCuCommand = "UPDATE Phong SET SoMay = " + soMayPhongCu + "WHERE MaPhong = " + maPhongCu;
                        tangSoMayPhongMoiCommand = "UPDATE Phong SET SoMay = " + soMayPhongMoi + "WHERE MaPhong = " + maPhongMoi;
                        if (Functions.RunSql(updateCommand))
                        {
                            if(Functions.RunSql(giamSoMayPhongCuCommand) && Functions.RunSql(tangSoMayPhongMoiCommand))
                            {
                                MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadDataGridView();
                                resetValue();
                            }
                        }
                    }
                }
            }
            //Nếu ko đổi phòng thì chỉ cập nhật các thông tin khác
            else
            {
                if (Functions.RunSql(updateCommand))
                {
                    MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataGridView();
                    resetValue();
                }
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMayTinh.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu nào để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaMay.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Hãy chọn 1 hàng để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string deleteCommand = "DELETE FROM MayTinh WHERE MaMay = N'" + txtMaMay.Text + "'";
            string giamSoMayTrongPhongCommand = "";
            string maPhong = "N'" + dgvMayTinh.CurrentRow.Cells[2].Value.ToString() + "'";
            DataTable tblPhong = Functions.GetDataToTable("SELECT SoMay FROM Phong WHERE MaPhong = " + maPhong);
            if(tblPhong.Rows.Count == 1)
            {
                int soMay;
                if (Int32.TryParse(tblPhong.Rows[0][0].ToString(), out soMay))
                {
                    soMay--;
                    giamSoMayTrongPhongCommand = "UPDATE Phong SET SoMay = " + soMay + "WHERE MaPhong = " + maPhong;
                    if (Functions.RunDelSql(deleteCommand))
                    {
                        if (Functions.RunSql(giamSoMayTrongPhongCommand))
                        {
                            MessageBox.Show("Xóa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataGridView();
                            resetValue();
                        }
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmTimKiemMayTinh frmTimKiemMayTinh = new frmTimKiemMayTinh();
            frmTimKiemMayTinh.ShowDialog();
        }
    }
}
