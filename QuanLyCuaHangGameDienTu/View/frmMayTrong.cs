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
    public partial class frmMayTrong : Form
    {
        DataTable dt = Functions.GetDataToTable("select * from phong");
        public frmMayTrong()
        {
            InitializeComponent();
            loadcbChonPhong();
            loaddataphong();
        }


        private void loadcbChonPhong()
        {
            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    cbChonPhong.Items.Add(row["maphong"]);
                }
                cbChonPhong.SelectedIndex = 0;
                cbChonPhong.DisplayMember = "tenphong";
                cbChonPhong.ValueMember = "MaMay";
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        private void loaddataphong()
        {
            String test = cbChonPhong.SelectedItem.ToString();
            String sql = String.Format("SELECT mt.* FROM MayTinh mt where mt.matinhtrang = 'tt01' and maphong = '{0}'", test);
            DataTable dt2 = Functions.GetDataToTable(sql);
            dgvMayTrong.DataSource = dt2;

            dgvMayTrong.Columns[0].HeaderText = "Mã máy";
            dgvMayTrong.Columns[1].HeaderText = "Tên máy";
            dgvMayTrong.Columns[2].HeaderText = "Mã màn hình";
            dgvMayTrong.Columns[3].HeaderText = "Mã chuột";
            dgvMayTrong.Columns[4].HeaderText = "Mã bàn phím";
            dgvMayTrong.Columns[5].HeaderText = "Mã ổ đĩa";
            dgvMayTrong.Columns[6].HeaderText = "Mã loa";
            dgvMayTrong.Columns[7].HeaderText = "Mã chip";
            dgvMayTrong.Columns[8].HeaderText = "Mã RAM";
            dgvMayTrong.Columns[9].HeaderText = "Mã dung lượng";
            dgvMayTrong.Columns[10].HeaderText = "Mã ổ cứng";
            dgvMayTrong.Columns[11].HeaderText = "Mã phòng";
            dgvMayTrong.Columns[12].HeaderText = "Mã tình trạng";
            dgvMayTrong.Columns[13].HeaderText = "Ghi chú";
            dgvMayTrong.Columns[14].HeaderText = "Mã tốc độ quét màn hình";
            dgvMayTrong.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void cbChonPhong_SelectedValueChanged(object sender, EventArgs e)
        {
            loaddataphong();
        }

    }
}
