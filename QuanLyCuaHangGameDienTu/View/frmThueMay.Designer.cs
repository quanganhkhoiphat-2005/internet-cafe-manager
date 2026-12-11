namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmThueMay
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvThueMay = new System.Windows.Forms.DataGridView();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtMaPhien = new System.Windows.Forms.TextBox();
            this.lblMaKhach = new System.Windows.Forms.Label();
            this.lblMaMay = new System.Windows.Forms.Label();
            this.lblMaPhien = new System.Windows.Forms.Label();
            this.txtGioVao = new System.Windows.Forms.TextBox();
            this.lblGioVao = new System.Windows.Forms.Label();
            this.txtNVThucHien = new System.Windows.Forms.TextBox();
            this.txtGioRa = new System.Windows.Forms.TextBox();
            this.lblThanhTien = new System.Windows.Forms.Label();
            this.lblNVThucHien = new System.Windows.Forms.Label();
            this.lblGioRa = new System.Windows.Forms.Label();
            this.txtThanhTien = new System.Windows.Forms.TextBox();
            this.btnTraMay = new System.Windows.Forms.Button();
            this.cbMaMay = new System.Windows.Forms.ComboBox();
            this.cbMaKhach = new System.Windows.Forms.ComboBox();
            this.lblNgayThue = new System.Windows.Forms.Label();
            this.maskNgayThue = new System.Windows.Forms.MaskedTextBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.ckbNgayHomNay = new System.Windows.Forms.CheckBox();
            this.ckbDangThue = new System.Windows.Forms.CheckBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThueMay)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvThueMay
            // 
            this.dgvThueMay.AllowUserToAddRows = false;
            this.dgvThueMay.AllowUserToDeleteRows = false;
            this.dgvThueMay.AllowUserToResizeColumns = false;
            this.dgvThueMay.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvThueMay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvThueMay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvThueMay.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvThueMay.Location = new System.Drawing.Point(12, 298);
            this.dgvThueMay.Name = "dgvThueMay";
            this.dgvThueMay.ReadOnly = true;
            this.dgvThueMay.RowHeadersWidth = 51;
            this.dgvThueMay.RowTemplate.Height = 24;
            this.dgvThueMay.Size = new System.Drawing.Size(1106, 276);
            this.dgvThueMay.TabIndex = 113;
            this.dgvThueMay.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThueMay_CellClick);
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGhiChu.Location = new System.Drawing.Point(58, 243);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(94, 29);
            this.lblGhiChu.TabIndex = 111;
            this.lblGhiChu.Text = "Ghi chú";
            // 
            // txtMaPhien
            // 
            this.txtMaPhien.Enabled = false;
            this.txtMaPhien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaPhien.Location = new System.Drawing.Point(256, 27);
            this.txtMaPhien.Name = "txtMaPhien";
            this.txtMaPhien.Size = new System.Drawing.Size(205, 30);
            this.txtMaPhien.TabIndex = 97;
            // 
            // lblMaKhach
            // 
            this.lblMaKhach.AutoSize = true;
            this.lblMaKhach.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaKhach.Location = new System.Drawing.Point(58, 127);
            this.lblMaKhach.Name = "lblMaKhach";
            this.lblMaKhach.Size = new System.Drawing.Size(174, 29);
            this.lblMaKhach.TabIndex = 84;
            this.lblMaKhach.Text = "Mã khách hàng";
            // 
            // lblMaMay
            // 
            this.lblMaMay.AutoSize = true;
            this.lblMaMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaMay.Location = new System.Drawing.Point(58, 77);
            this.lblMaMay.Name = "lblMaMay";
            this.lblMaMay.Size = new System.Drawing.Size(96, 29);
            this.lblMaMay.TabIndex = 83;
            this.lblMaMay.Text = "Mã máy";
            // 
            // lblMaPhien
            // 
            this.lblMaPhien.AutoSize = true;
            this.lblMaPhien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaPhien.Location = new System.Drawing.Point(58, 27);
            this.lblMaPhien.Name = "lblMaPhien";
            this.lblMaPhien.Size = new System.Drawing.Size(112, 29);
            this.lblMaPhien.TabIndex = 82;
            this.lblMaPhien.Text = "Mã phiên";
            // 
            // txtGioVao
            // 
            this.txtGioVao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGioVao.Location = new System.Drawing.Point(256, 182);
            this.txtGioVao.Name = "txtGioVao";
            this.txtGioVao.ReadOnly = true;
            this.txtGioVao.Size = new System.Drawing.Size(205, 30);
            this.txtGioVao.TabIndex = 123;
            // 
            // lblGioVao
            // 
            this.lblGioVao.AutoSize = true;
            this.lblGioVao.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGioVao.Location = new System.Drawing.Point(58, 182);
            this.lblGioVao.Name = "lblGioVao";
            this.lblGioVao.Size = new System.Drawing.Size(95, 29);
            this.lblGioVao.TabIndex = 122;
            this.lblGioVao.Text = "Giờ vào";
            // 
            // txtNVThucHien
            // 
            this.txtNVThucHien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNVThucHien.Location = new System.Drawing.Point(826, 130);
            this.txtNVThucHien.Name = "txtNVThucHien";
            this.txtNVThucHien.ReadOnly = true;
            this.txtNVThucHien.Size = new System.Drawing.Size(198, 30);
            this.txtNVThucHien.TabIndex = 128;
            // 
            // txtGioRa
            // 
            this.txtGioRa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGioRa.Location = new System.Drawing.Point(826, 26);
            this.txtGioRa.Name = "txtGioRa";
            this.txtGioRa.ReadOnly = true;
            this.txtGioRa.Size = new System.Drawing.Size(198, 30);
            this.txtGioRa.TabIndex = 127;
            // 
            // lblThanhTien
            // 
            this.lblThanhTien.AutoSize = true;
            this.lblThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThanhTien.Location = new System.Drawing.Point(584, 180);
            this.lblThanhTien.Name = "lblThanhTien";
            this.lblThanhTien.Size = new System.Drawing.Size(126, 29);
            this.lblThanhTien.TabIndex = 126;
            this.lblThanhTien.Text = "Thành tiền";
            // 
            // lblNVThucHien
            // 
            this.lblNVThucHien.AutoSize = true;
            this.lblNVThucHien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNVThucHien.Location = new System.Drawing.Point(584, 130);
            this.lblNVThucHien.Name = "lblNVThucHien";
            this.lblNVThucHien.Size = new System.Drawing.Size(222, 29);
            this.lblNVThucHien.TabIndex = 125;
            this.lblNVThucHien.Text = "Nhân viên thực hiện";
            // 
            // lblGioRa
            // 
            this.lblGioRa.AutoSize = true;
            this.lblGioRa.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGioRa.Location = new System.Drawing.Point(584, 26);
            this.lblGioRa.Name = "lblGioRa";
            this.lblGioRa.Size = new System.Drawing.Size(78, 29);
            this.lblGioRa.TabIndex = 124;
            this.lblGioRa.Text = "Giờ ra";
            // 
            // txtThanhTien
            // 
            this.txtThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThanhTien.Location = new System.Drawing.Point(826, 182);
            this.txtThanhTien.Name = "txtThanhTien";
            this.txtThanhTien.ReadOnly = true;
            this.txtThanhTien.Size = new System.Drawing.Size(198, 30);
            this.txtThanhTien.TabIndex = 132;
            // 
            // btnTraMay
            // 
            this.btnTraMay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnTraMay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraMay.Location = new System.Drawing.Point(844, 599);
            this.btnTraMay.Name = "btnTraMay";
            this.btnTraMay.Size = new System.Drawing.Size(109, 70);
            this.btnTraMay.TabIndex = 174;
            this.btnTraMay.Text = "Trả máy";
            this.btnTraMay.UseVisualStyleBackColor = false;
            this.btnTraMay.Click += new System.EventHandler(this.btnTraMay_Click);
            // 
            // cbMaMay
            // 
            this.cbMaMay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMaMay.Enabled = false;
            this.cbMaMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaMay.FormattingEnabled = true;
            this.cbMaMay.Location = new System.Drawing.Point(256, 77);
            this.cbMaMay.Name = "cbMaMay";
            this.cbMaMay.Size = new System.Drawing.Size(205, 33);
            this.cbMaMay.TabIndex = 175;
            // 
            // cbMaKhach
            // 
            this.cbMaKhach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMaKhach.Enabled = false;
            this.cbMaKhach.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaKhach.FormattingEnabled = true;
            this.cbMaKhach.Location = new System.Drawing.Point(256, 128);
            this.cbMaKhach.Name = "cbMaKhach";
            this.cbMaKhach.Size = new System.Drawing.Size(205, 33);
            this.cbMaKhach.TabIndex = 176;
            // 
            // lblNgayThue
            // 
            this.lblNgayThue.AutoSize = true;
            this.lblNgayThue.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayThue.Location = new System.Drawing.Point(584, 77);
            this.lblNgayThue.Name = "lblNgayThue";
            this.lblNgayThue.Size = new System.Drawing.Size(121, 29);
            this.lblNgayThue.TabIndex = 177;
            this.lblNgayThue.Text = "Ngày thuê";
            // 
            // maskNgayThue
            // 
            this.maskNgayThue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskNgayThue.Location = new System.Drawing.Point(826, 80);
            this.maskNgayThue.Mask = "00/00/0000";
            this.maskNgayThue.Name = "maskNgayThue";
            this.maskNgayThue.ReadOnly = true;
            this.maskNgayThue.Size = new System.Drawing.Size(198, 30);
            this.maskNgayThue.TabIndex = 178;
            this.maskNgayThue.ValidatingType = typeof(System.DateTime);
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGhiChu.Location = new System.Drawing.Point(256, 242);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(449, 30);
            this.txtGhiChu.TabIndex = 179;
            // 
            // ckbNgayHomNay
            // 
            this.ckbNgayHomNay.AutoSize = true;
            this.ckbNgayHomNay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbNgayHomNay.Location = new System.Drawing.Point(784, 245);
            this.ckbNgayHomNay.Name = "ckbNgayHomNay";
            this.ckbNgayHomNay.Size = new System.Drawing.Size(160, 29);
            this.ckbNgayHomNay.TabIndex = 180;
            this.ckbNgayHomNay.Text = "Ngày hôm nay";
            this.ckbNgayHomNay.UseVisualStyleBackColor = true;
            this.ckbNgayHomNay.CheckedChanged += new System.EventHandler(this.ckbNgayHomNay_CheckedChanged);
            // 
            // ckbDangThue
            // 
            this.ckbDangThue.AutoSize = true;
            this.ckbDangThue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckbDangThue.Location = new System.Drawing.Point(994, 244);
            this.ckbDangThue.Name = "ckbDangThue";
            this.ckbDangThue.Size = new System.Drawing.Size(124, 29);
            this.ckbDangThue.TabIndex = 181;
            this.ckbDangThue.Text = "Đang thuê";
            this.ckbDangThue.UseVisualStyleBackColor = true;
            this.ckbDangThue.CheckedChanged += new System.EventHandler(this.ckbDangThue_CheckedChanged);
            // 
            // btnLoad
            // 
            this.btnLoad.Enabled = false;
            this.btnLoad.Location = new System.Drawing.Point(481, 187);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(49, 23);
            this.btnLoad.TabIndex = 182;
            this.btnLoad.Text = "load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.inphieu;
            this.btnIn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIn.Location = new System.Drawing.Point(1011, 599);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(109, 70);
            this.btnIn.TabIndex = 183;
            this.btnIn.Text = "In phiếu";
            this.btnIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnBoQua
            // 
            this.btnBoQua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnBoQua.Enabled = false;
            this.btnBoQua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoQua.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.HUY;
            this.btnBoQua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBoQua.Location = new System.Drawing.Point(510, 599);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Size = new System.Drawing.Size(109, 70);
            this.btnBoQua.TabIndex = 173;
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.UseVisualStyleBackColor = false;
            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnLuu.Enabled = false;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.LUU;
            this.btnLuu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLuu.Location = new System.Drawing.Point(677, 599);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnLuu.Size = new System.Drawing.Size(109, 70);
            this.btnLuu.TabIndex = 172;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.DELETE;
            this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoa.Location = new System.Drawing.Point(343, 599);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnXoa.Size = new System.Drawing.Size(109, 70);
            this.btnXoa.TabIndex = 171;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.icons8_fix_32;
            this.btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSua.Location = new System.Drawing.Point(176, 599);
            this.btnSua.Name = "btnSua";
            this.btnSua.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSua.Size = new System.Drawing.Size(109, 70);
            this.btnSua.TabIndex = 170;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.THEM;
            this.btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThem.Location = new System.Drawing.Point(9, 599);
            this.btnThem.Name = "btnThem";
            this.btnThem.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnThem.Size = new System.Drawing.Size(109, 70);
            this.btnThem.TabIndex = 169;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // frmThueMay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.ckbDangThue);
            this.Controls.Add(this.ckbNgayHomNay);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.maskNgayThue);
            this.Controls.Add(this.lblNgayThue);
            this.Controls.Add(this.cbMaKhach);
            this.Controls.Add(this.cbMaMay);
            this.Controls.Add(this.btnTraMay);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txtThanhTien);
            this.Controls.Add(this.txtNVThucHien);
            this.Controls.Add(this.txtGioRa);
            this.Controls.Add(this.lblThanhTien);
            this.Controls.Add(this.lblNVThucHien);
            this.Controls.Add(this.lblGioRa);
            this.Controls.Add(this.txtGioVao);
            this.Controls.Add(this.lblGioVao);
            this.Controls.Add(this.dgvThueMay);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.txtMaPhien);
            this.Controls.Add(this.lblMaKhach);
            this.Controls.Add(this.lblMaMay);
            this.Controls.Add(this.lblMaPhien);
            this.Name = "frmThueMay";
            this.Text = "frmThueMay";
            this.Load += new System.EventHandler(this.frmThueMay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThueMay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvThueMay;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtMaPhien;
        private System.Windows.Forms.Label lblMaKhach;
        private System.Windows.Forms.Label lblMaMay;
        private System.Windows.Forms.Label lblMaPhien;
        private System.Windows.Forms.TextBox txtGioVao;
        private System.Windows.Forms.Label lblGioVao;
        private System.Windows.Forms.TextBox txtNVThucHien;
        private System.Windows.Forms.TextBox txtGioRa;
        private System.Windows.Forms.Label lblThanhTien;
        private System.Windows.Forms.Label lblNVThucHien;
        private System.Windows.Forms.Label lblGioRa;
        private System.Windows.Forms.TextBox txtThanhTien;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnTraMay;
        private System.Windows.Forms.ComboBox cbMaMay;
        private System.Windows.Forms.ComboBox cbMaKhach;
        private System.Windows.Forms.Label lblNgayThue;
        private System.Windows.Forms.MaskedTextBox maskNgayThue;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.CheckBox ckbNgayHomNay;
        private System.Windows.Forms.CheckBox ckbDangThue;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnIn;
    }
}