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
    public partial class frmMain : Form
    {
        private string maNV;
        private Form currentFormChild;
        private int quanly = 0;
        private Color ogirinalColor;
        private Timer colorTimer = new Timer();
        private Label clickedLabel;
        /*
         QL May tinh la 1
         QL Thue may la 2
         QL Phong choi la 3
         QL Nhan vien la 4
         QL Bao tri la 5
         Bao cao la 6
         */
        public frmMain(String userName, String maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
            //Phân quyền người dùng, nhân viên chỉ được truy cập quản lý thuê máy
            if(userName.Equals("admin") == false)
            {
                lblQuanLyMayTinh.Enabled = false;
                lblQuanLyPhongChoi.Enabled = false;
                lblQuanLyNhanVien.Enabled = false;
                lblQuanLyBaoTri.Enabled = false;
                lblBaoCao.Enabled = false;
            }
        }
        private void OpenFormChild(Form childForm)
        {
            if(currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            BodyPanel.Controls.Add(childForm);
            BodyPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void ChuyenMauLabel()
        {
            ogirinalColor = clickedLabel.ForeColor; //gán original color là màu chữ của label đc click

            clickedLabel.ForeColor = Color.Green; //chuyển màu chữ label sang màu xanh 

            colorTimer.Interval = 100; // Đặt khoảng thời gian đếm ngược cho Timer là 100ms
            //Tạo sự kiện Tick, nó sẽ gọi phương thức ChuyenLaiMauGoc sau khi Timer đếm ngược xong
            colorTimer.Tick += new System.EventHandler(ChuyenLaiMauGoc);
            colorTimer.Start();//Bắt đầu đếm ngược
        }
        private void ChuyenLaiMauGoc(object sender, EventArgs e)
        {
            clickedLabel.ForeColor = ogirinalColor; //chuyển về màu ban đầu của Label

            colorTimer.Stop();//Dừng Timer để nó ko kích hoạt Tick lần nữa
            colorTimer.Tick -= new System.EventHandler(ChuyenLaiMauGoc); //Hủy sự kiện Tick
        }
        #region Các sự kiện chuyển trang khi click vào Label quản lý
        private void lblQuanLyMayTinh_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblQuanLyMayTinh;
            ChuyenMauLabel();
            lblQuanLyXXX.Visible = true;
            lblQuanLyXXX.Text = "QUẢN LÝ MÁY TÍNH";
            rdbXXX1.Visible = true;
            rdbXXX1.Text = "Máy tính";
            rdbXXX2.Visible = true;
            rdbXXX2.Text = "Tình trạng";
            rdbXXX3.Visible = true;
            rdbXXX3.Text = "Thiết bị máy tính";
            quanly = 1; //Quản lý máy tính
            rdbXXX1.Checked = true;
        }
        private void lblQuanLyThueMay_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblQuanLyThueMay;
            ChuyenMauLabel();
            lblQuanLyXXX.Visible = true;
            lblQuanLyXXX.Text = "QUẢN LÝ THUÊ MÁY";
            rdbXXX1.Visible = true;
            rdbXXX1.Text = "Thuê máy";
            rdbXXX2.Visible = true;
            rdbXXX2.Text = "Máy trống";
            rdbXXX3.Visible = true;
            rdbXXX3.Text = "Khách hàng";
            quanly = 2; //Quản lý thuê máy
            rdbXXX1.Checked = true;
        }
        private void lblQuanLyPhongChoi_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblQuanLyPhongChoi;
            ChuyenMauLabel();
            lblQuanLyXXX.Visible = true;
            lblQuanLyXXX.Text = "QUẢN LÝ PHÒNG CHƠI";
            quanly = 3; //Quản lý phòng chơi
            OpenFormChild(new frmPhongChoi());
        }
        private void lblQuanLyNhanVien_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblQuanLyNhanVien;
            ChuyenMauLabel();
            lblQuanLyXXX.Visible = true;
            lblQuanLyXXX.Text = "QUẢN LÝ NHÂN VIÊN";
            rdbXXX1.Visible = true;
            rdbXXX1.Text = "Nhân viên";
            rdbXXX2.Visible = true;
            rdbXXX2.Text = "Ca làm";
            rdbXXX3.Visible = true;
            rdbXXX3.Text = "Tài khoản nhân viên";
            quanly = 4; //Quản lý nhân viên
            rdbXXX1.Checked = true;
        }
        private void lblQuanLyBaoTri_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblQuanLyBaoTri;
            ChuyenMauLabel();
            lblQuanLyXXX.Visible = true;
            lblQuanLyXXX.Text = "QUẢN LÝ BẢO TRÌ";
            rdbXXX1.Visible = true;
            rdbXXX1.Text = "Bảo trì";
            rdbXXX2.Visible = true;
            rdbXXX2.Text = "Nhà bảo trì";
            rdbXXX3.Visible = true;
            rdbXXX3.Text = "Nguyên nhân";
            rdbXXX4.Visible = true;
            rdbXXX4.Text = "Giải pháp";
            quanly = 5; //Quản lý bảo 
            rdbXXX1.Checked = true;
        }
        private void lblBaoCao_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblBaoCao;
            ChuyenMauLabel();
            lblQuanLyXXX.Visible = true;
            lblQuanLyXXX.Text = "BÁO CÁO DOANH THU VÀ CHI PHÍ";
            quanly = 6; //Quản lý phòng chơi
            OpenFormChild(new frmBaoCao());
        }
        #endregion

        #region Các sự kiện mở form con khi chọn Check Box
        private void rdbXXX1_CheckedChanged(object sender, EventArgs e)
        {
            /*
             rbdXXX1 dùng cho:
            + Máy tính trong QL Máy tính

            + Danh sách thuê máy trong QL Thuê máy
            + Danh sách nhân viên trong QL Nhân viên
            + Danh sách bảo trì trong QL bảo trì

             */
            if (rdbXXX1.Checked)
            {
                if(quanly == 1)
                {
                    OpenFormChild(new frmMayTinh());
                }
                if(quanly == 2)
                {
                    OpenFormChild(new frmThueMay(maNV));
                }
                if(quanly == 4)
                {
                    OpenFormChild(new frmNhanVien());
                }
                if(quanly == 5)
                {
                    OpenFormChild(new frmBaoTri());
                }
            }
            else
            {
                if(currentFormChild != null)
                {
                    currentFormChild.Close();
                }
            }
        }
        private void rdbXXX2_CheckedChanged(object sender, EventArgs e)
        {
            /*
             rbdXXX2 dùng cho:
            + Tình trạng trong QL Máy tính

            + Danh sách máy trống trong QL Thuê máy
            + Danh sách ca làm trong QL Nhân viên
            + Danh sách nhà bảo trì trong QL bảo trì

             */
            if (rdbXXX2.Checked)
            {
                if(quanly == 1)
                {
                    OpenFormChild(new frmTinhTrang());
                }
                if(quanly == 2)
                {
                    OpenFormChild(new frmMayTrong());
                }
                if(quanly == 4)
                {
                    OpenFormChild(new frmCaLam());
                }
                if(quanly == 5)
                {
                    OpenFormChild(new frmNhaBaoTri());
                }
            }
            else
            {
                if (currentFormChild != null)
                {
                    currentFormChild.Close();
                }
            }
        }
        private void rdbXXX3_CheckedChanged(object sender, EventArgs e)
        {
            /*
             rbdXXX3 dùng cho:
            + Thiết bị máy tính trong QL Máy tính
            + Khách hàng trong quản lý thuê máy

            + Tài khoản nhân viên trong QL Nhân viên
            + Nguyên nhân trong QL bảo trì

             */
            if (rdbXXX3.Checked)
            {
                if (quanly == 1)
                {
                    OpenFormChild(new frmThietBiMayTinh());
                }
                if(quanly == 2)
                {
                    OpenFormChild(new frmKhachHang());
                }
                if(quanly == 4)
                {
                    OpenFormChild(new frmTaiKhoanNV());
                }
                if(quanly == 5)
                {
                    OpenFormChild(new frmNguyenNhan());
                }
            }
            else
            {
                if(currentFormChild != null)
                {
                    currentFormChild.Close();
                }
            }
        }
        private void rdbXXX4_CheckedChanged(object sender, EventArgs e)
        {
            /*
             rbdXXX4 dùng cho:
            



            + Giải pháp trong QL bảo trì
             */
            if (rdbXXX4.Checked)
            {
                if (quanly == 5)
                {
                    OpenFormChild(new frmGiaiPhap());
                }
            }
            else
            {
                if (currentFormChild != null)
                {
                    currentFormChild.Close();
                }
            }
        }
        #endregion
        private void reset()
        {
            lblHeThong.Visible = false;
            lblQuanLyXXX.Text = "";
            lblQuanLyXXX.Visible = false;

            rdbXXX1.Checked = false;
            rdbXXX1.Visible = false;

            rdbXXX2.Checked = false;
            rdbXXX2.Visible = false;

            rdbXXX3.Checked = false;
            rdbXXX3.Visible = false;

            rdbXXX4.Checked = false;
            rdbXXX4.Visible = false;

            if(currentFormChild != null)
            {
                currentFormChild.Close();
            }
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            DatabaseConnection.Connect();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DatabaseConnection.CloseConnection();
        }

        private void lblTrangChu_Click(object sender, EventArgs e)
        {
            reset();
            clickedLabel = lblTrangChu;
            ChuyenMauLabel();
            lblHeThong.Visible = true;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            DatabaseConnection.CloseConnection();
            Close();
        }

        private void pictureBox8_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void pictureBox8_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblQuanLyMayTinh_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblQuanLyMayTinh_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblQuanLyThueMay_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblQuanLyThueMay_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblQuanLyPhongChoi_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblQuanLyPhongChoi_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblQuanLyNhanVien_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblQuanLyNhanVien_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblQuanLyBaoTri_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblQuanLyBaoTri_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblBaoCao_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblBaoCao_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblTrangChu_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblTrangChu_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }
    }
}
