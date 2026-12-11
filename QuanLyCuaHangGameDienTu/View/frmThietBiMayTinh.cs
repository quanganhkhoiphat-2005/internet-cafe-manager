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
    public partial class frmThietBiMayTinh : Form
    {
        Form currentFormChild;
        public frmThietBiMayTinh()
        {
            InitializeComponent();
        }
        private void OpenFormChild(Form childForm)
        {
            if (currentFormChild != null)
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

        private void cbChonThietBi_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* 
            0: Ram
            1: Chip
            2: Dung lượng
            3: Ổ cứng
            4: Tốc độ
            5: Màn hình
            6: Cỡ màn hình
            7: Chuột
            8: Bàn phím
            9: Ổ đĩa
            10: Loa             
             */
            switch (cbChonThietBi.SelectedIndex)
            {
                case 0: OpenFormChild(new frmRam()); break;
                case 1: OpenFormChild(new frmChip()); break;
                case 2: OpenFormChild(new frmDungLuong()); break;
                case 3: OpenFormChild(new frmOCung()); break;
                case 4: OpenFormChild(new frmTocDo()); break;
                case 5: OpenFormChild(new frmManHinh()); break;
                case 6: OpenFormChild(new frmCoMH()); break;
                case 7: OpenFormChild(new frmChuot()); break;
                case 8: OpenFormChild(new frmBanPhim()); break;
                case 9: OpenFormChild(new frmODia()); break;
                case 10: OpenFormChild(new frmLoa()); break;
            }
        }
    }
}
