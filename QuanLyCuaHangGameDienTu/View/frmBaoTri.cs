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
    public partial class frmBaoTri : Form
    {
        Form currentFormChild;
        public frmBaoTri()
        {
            InitializeComponent();
            cbChonTT.SelectedIndex = 0;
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
        private void cbChonTT_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
             0 là thông tin bảo trì
             1 là chi tiết bảo trì
             */
            switch (cbChonTT.SelectedIndex)
            {
                case 0: OpenFormChild(new frmTTBaoTri()); break;
                case 1: OpenFormChild(new frmChiTietBaoTri()); break;
            }
        }
    }
}
