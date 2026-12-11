using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace QuanLyCuaHangGameDienTu.View
{
    public partial class frmManHinh : Form
    {
        public frmManHinh()
        {
            InitializeComponent();
            loadcbdata();
            loaddata();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            clear();
            dgvManHinh.Enabled = false;
            txtMaManHinh.ReadOnly = false;
            btnBoQua.Enabled = true;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
        }

        private void loadcbdata()
        {
            String sql = "select macomh from comanhinh";
            try
            {
                DataTable dt = Functions.GetDataToTable(sql);

                foreach (DataRow row in dt.Rows)
                {

                    cbMaCoMH.Items.Add(row["macomh"]);
                }
                cbMaCoMH.SelectedIndex = 0;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void loaddata()
        {
            try
            {
                //String test = cbMaCoMH.SelectedItem.ToString();

                //String sql = String.Format("select * from manhinh where macomh = '{0}'", test);
                String sql = String.Format("select * from manhinh");

                DataTable dt = Functions.GetDataToTable(sql);
                dgvManHinh.DataSource = dt;
                dgvManHinh.Columns[0].HeaderText = "Mã màn hình";
                dgvManHinh.Columns[1].HeaderText = "Tên màn hình";
                dgvManHinh.Columns[2].HeaderText = "Mã cỡ màn hình";
                dgvManHinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                //Console.WriteLine(test);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
                MessageBox.Show(e.Message);
            }
        }
        private void dgvManHinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clear();
            txtMaManHinh.Text = dgvManHinh.CurrentRow.Cells[0].Value.ToString();
            txtTenManHinh.Text = dgvManHinh.CurrentRow.Cells[1].Value.ToString();
            cbMaCoMH.Text = dgvManHinh.CurrentRow.Cells[2].Value.ToString();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaManHinh.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để sửa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sql = "update manhinh set tenMH = N'" + txtTenManHinh.Text.Trim() + "'" +
                ", macomh = N'" + cbMaCoMH.SelectedItem.ToString() + "'" +
                "where maMH = N'" + txtMaManHinh.Text + "'";

            try
            {
                if (Functions.RunSql(sql))
                {
                    MessageBox.Show("Sửa thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (txtMaManHinh.Text == "")
            {
                MessageBox.Show("Chưa chọn dữ liệu để xóa", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            String mamhbixoa = dgvManHinh.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Bạn có muốn xóa màn hình " + mamhbixoa + " không?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM manhinh WHERE maMH = " + "'" + mamhbixoa + "'";
                try
                {
                    if (Functions.RunDelSql(sql))
                    {
                        MessageBox.Show("Xóa thành công " + mamhbixoa + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loaddata();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            clear();
            dgvManHinh.Enabled = true;
            txtMaManHinh.ReadOnly = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnBoQua.Enabled = false;
            btnLuu.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaManHinh.Text == "" || txtTenManHinh.Text == "")
            {
                MessageBox.Show("Chưa nhập đủ dữ liệu", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string sql = "insert into manhinh values (N'" +
                        txtMaManHinh.Text.Trim() + "', N'" + txtTenManHinh.Text.Trim() +
                        "'" + ", N'" + cbMaCoMH.SelectedItem.ToString() + "')";
                try
                {
                    if (Functions.RunSql(sql))
                    {
                        MessageBox.Show("Thêm thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loaddata();
                    }
                    else
                    {
                        MessageBox.Show("Trùng mã màn hình", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                clear();
            }
        }
        private void clear()
        {
            txtMaManHinh.Clear();
            txtTenManHinh.Clear();
        }
        private void cbMaCoMH_SelectedIndexChanged(object sender, EventArgs e)
        {
            //loaddata();
        }

    }
}
