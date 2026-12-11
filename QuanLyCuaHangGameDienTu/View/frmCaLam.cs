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
    public partial class frmCaLam : Form
    {
        Form currentFormChild;
        public frmCaLam()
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
        private void cbChonPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            0 là thông tin ca làm
            1 là chi tiết ca làm
             */
            switch (cbChonTT.SelectedIndex)
            {
                case 0: OpenFormChild(new frmTTCaLam()); break;
                case 1: OpenFormChild(new frmChiTietCaLam()); break;
            }
        }

        private void frmCaLam_Load(object sender, EventArgs e)
        {

        }
    }
}
