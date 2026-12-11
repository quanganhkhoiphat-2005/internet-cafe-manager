namespace QuanLyCuaHangGameDienTu
{
    partial class frmTimKiemMayTinh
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
            this.btnDong = new System.Windows.Forms.Button();
            this.btnHuyTimKiem = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvMayTinh = new System.Windows.Forms.DataGridView();
            this.cbTinhTrang = new System.Windows.Forms.ComboBox();
            this.cbLoa = new System.Windows.Forms.ComboBox();
            this.cbODia = new System.Windows.Forms.ComboBox();
            this.cbBanPhim = new System.Windows.Forms.ComboBox();
            this.cbChuot = new System.Windows.Forms.ComboBox();
            this.cbManHinh = new System.Windows.Forms.ComboBox();
            this.cbTocDo = new System.Windows.Forms.ComboBox();
            this.cbRam = new System.Windows.Forms.ComboBox();
            this.cbChip = new System.Windows.Forms.ComboBox();
            this.cbDungLuong = new System.Windows.Forms.ComboBox();
            this.cbOCung = new System.Windows.Forms.ComboBox();
            this.cbPhong = new System.Windows.Forms.ComboBox();
            this.txtTenMay = new System.Windows.Forms.TextBox();
            this.txtMaMay = new System.Windows.Forms.TextBox();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            this.lblLoa = new System.Windows.Forms.Label();
            this.lblODia = new System.Windows.Forms.Label();
            this.lblBanPhim = new System.Windows.Forms.Label();
            this.lblChuot = new System.Windows.Forms.Label();
            this.lblCoMH = new System.Windows.Forms.Label();
            this.lblManHinh = new System.Windows.Forms.Label();
            this.lblTocDo = new System.Windows.Forms.Label();
            this.lblRam = new System.Windows.Forms.Label();
            this.lblChip = new System.Windows.Forms.Label();
            this.lblDungLuong = new System.Windows.Forms.Label();
            this.lblOCung = new System.Windows.Forms.Label();
            this.lblPhong = new System.Windows.Forms.Label();
            this.lblTenMay = new System.Windows.Forms.Label();
            this.lblMaMay = new System.Windows.Forms.Label();
            this.cbCoManHinh = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMayTinh)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDong.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.dong;
            this.btnDong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDong.Location = new System.Drawing.Point(847, 595);
            this.btnDong.Name = "btnDong";
            this.btnDong.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnDong.Size = new System.Drawing.Size(194, 70);
            this.btnDong.TabIndex = 118;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // btnHuyTimKiem
            // 
            this.btnHuyTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnHuyTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyTimKiem.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.cancel;
            this.btnHuyTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyTimKiem.Location = new System.Drawing.Point(494, 595);
            this.btnHuyTimKiem.Name = "btnHuyTimKiem";
            this.btnHuyTimKiem.Size = new System.Drawing.Size(194, 70);
            this.btnHuyTimKiem.TabIndex = 116;
            this.btnHuyTimKiem.Text = "Hủy tìm kiếm";
            this.btnHuyTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnHuyTimKiem.UseVisualStyleBackColor = false;
            this.btnHuyTimKiem.Click += new System.EventHandler(this.btnHuyTimKiem_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.TIMKIEM;
            this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiem.Location = new System.Drawing.Point(137, 595);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(194, 70);
            this.btnTimKiem.TabIndex = 115;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dgvMayTinh
            // 
            this.dgvMayTinh.AllowUserToAddRows = false;
            this.dgvMayTinh.AllowUserToDeleteRows = false;
            this.dgvMayTinh.AllowUserToResizeColumns = false;
            this.dgvMayTinh.AllowUserToResizeRows = false;
            this.dgvMayTinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMayTinh.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMayTinh.Location = new System.Drawing.Point(16, 282);
            this.dgvMayTinh.Name = "dgvMayTinh";
            this.dgvMayTinh.ReadOnly = true;
            this.dgvMayTinh.RowHeadersWidth = 51;
            this.dgvMayTinh.RowTemplate.Height = 24;
            this.dgvMayTinh.Size = new System.Drawing.Size(1106, 292);
            this.dgvMayTinh.TabIndex = 113;
            // 
            // cbTinhTrang
            // 
            this.cbTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTinhTrang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTinhTrang.FormattingEnabled = true;
            this.cbTinhTrang.Location = new System.Drawing.Point(898, 221);
            this.cbTinhTrang.Name = "cbTinhTrang";
            this.cbTinhTrang.Size = new System.Drawing.Size(165, 28);
            this.cbTinhTrang.TabIndex = 110;
            this.cbTinhTrang.SelectedValueChanged += new System.EventHandler(this.cbTinhTrang_SelectedValueChanged);
            // 
            // cbLoa
            // 
            this.cbLoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLoa.FormattingEnabled = true;
            this.cbLoa.Location = new System.Drawing.Point(898, 171);
            this.cbLoa.Name = "cbLoa";
            this.cbLoa.Size = new System.Drawing.Size(165, 28);
            this.cbLoa.TabIndex = 109;
            this.cbLoa.SelectedValueChanged += new System.EventHandler(this.cbLoa_SelectedValueChanged);
            // 
            // cbODia
            // 
            this.cbODia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbODia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbODia.FormattingEnabled = true;
            this.cbODia.Location = new System.Drawing.Point(898, 121);
            this.cbODia.Name = "cbODia";
            this.cbODia.Size = new System.Drawing.Size(165, 28);
            this.cbODia.TabIndex = 108;
            this.cbODia.SelectedValueChanged += new System.EventHandler(this.cbODia_SelectedValueChanged);
            // 
            // cbBanPhim
            // 
            this.cbBanPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBanPhim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBanPhim.FormattingEnabled = true;
            this.cbBanPhim.Location = new System.Drawing.Point(898, 71);
            this.cbBanPhim.Name = "cbBanPhim";
            this.cbBanPhim.Size = new System.Drawing.Size(165, 28);
            this.cbBanPhim.TabIndex = 107;
            this.cbBanPhim.SelectedValueChanged += new System.EventHandler(this.cbBanPhim_SelectedValueChanged);
            // 
            // cbChuot
            // 
            this.cbChuot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChuot.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChuot.FormattingEnabled = true;
            this.cbChuot.Location = new System.Drawing.Point(898, 21);
            this.cbChuot.Name = "cbChuot";
            this.cbChuot.Size = new System.Drawing.Size(165, 28);
            this.cbChuot.TabIndex = 106;
            this.cbChuot.SelectedValueChanged += new System.EventHandler(this.cbChuot_SelectedValueChanged);
            // 
            // cbManHinh
            // 
            this.cbManHinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbManHinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbManHinh.FormattingEnabled = true;
            this.cbManHinh.Location = new System.Drawing.Point(562, 171);
            this.cbManHinh.Name = "cbManHinh";
            this.cbManHinh.Size = new System.Drawing.Size(165, 28);
            this.cbManHinh.TabIndex = 105;
            this.cbManHinh.SelectedValueChanged += new System.EventHandler(this.cbManHinh_SelectedValueChanged);
            // 
            // cbTocDo
            // 
            this.cbTocDo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTocDo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTocDo.FormattingEnabled = true;
            this.cbTocDo.Location = new System.Drawing.Point(562, 121);
            this.cbTocDo.Name = "cbTocDo";
            this.cbTocDo.Size = new System.Drawing.Size(165, 28);
            this.cbTocDo.TabIndex = 104;
            this.cbTocDo.SelectedValueChanged += new System.EventHandler(this.cbTocDo_SelectedValueChanged);
            // 
            // cbRam
            // 
            this.cbRam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbRam.FormattingEnabled = true;
            this.cbRam.Location = new System.Drawing.Point(562, 71);
            this.cbRam.Name = "cbRam";
            this.cbRam.Size = new System.Drawing.Size(165, 28);
            this.cbRam.TabIndex = 103;
            this.cbRam.SelectedValueChanged += new System.EventHandler(this.cbRam_SelectedValueChanged);
            // 
            // cbChip
            // 
            this.cbChip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChip.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChip.FormattingEnabled = true;
            this.cbChip.Location = new System.Drawing.Point(562, 21);
            this.cbChip.Name = "cbChip";
            this.cbChip.Size = new System.Drawing.Size(165, 28);
            this.cbChip.TabIndex = 102;
            this.cbChip.SelectedValueChanged += new System.EventHandler(this.cbChip_SelectedValueChanged);
            // 
            // cbDungLuong
            // 
            this.cbDungLuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDungLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDungLuong.FormattingEnabled = true;
            this.cbDungLuong.Location = new System.Drawing.Point(188, 221);
            this.cbDungLuong.Name = "cbDungLuong";
            this.cbDungLuong.Size = new System.Drawing.Size(165, 28);
            this.cbDungLuong.TabIndex = 101;
            this.cbDungLuong.SelectedValueChanged += new System.EventHandler(this.cbDungLuong_SelectedValueChanged);
            // 
            // cbOCung
            // 
            this.cbOCung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOCung.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOCung.FormattingEnabled = true;
            this.cbOCung.Location = new System.Drawing.Point(188, 171);
            this.cbOCung.Name = "cbOCung";
            this.cbOCung.Size = new System.Drawing.Size(165, 28);
            this.cbOCung.TabIndex = 100;
            this.cbOCung.SelectedValueChanged += new System.EventHandler(this.cbOCung_SelectedValueChanged);
            // 
            // cbPhong
            // 
            this.cbPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPhong.FormattingEnabled = true;
            this.cbPhong.Location = new System.Drawing.Point(188, 121);
            this.cbPhong.Name = "cbPhong";
            this.cbPhong.Size = new System.Drawing.Size(165, 28);
            this.cbPhong.TabIndex = 99;
            this.cbPhong.SelectedValueChanged += new System.EventHandler(this.cbPhong_SelectedValueChanged);
            // 
            // txtTenMay
            // 
            this.txtTenMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenMay.Location = new System.Drawing.Point(188, 71);
            this.txtTenMay.Name = "txtTenMay";
            this.txtTenMay.Size = new System.Drawing.Size(165, 27);
            this.txtTenMay.TabIndex = 98;
            // 
            // txtMaMay
            // 
            this.txtMaMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaMay.Location = new System.Drawing.Point(188, 21);
            this.txtMaMay.Name = "txtMaMay";
            this.txtMaMay.Size = new System.Drawing.Size(165, 27);
            this.txtMaMay.TabIndex = 97;
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.AutoSize = true;
            this.lblTinhTrang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTinhTrang.Location = new System.Drawing.Point(770, 221);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(100, 25);
            this.lblTinhTrang.TabIndex = 96;
            this.lblTinhTrang.Text = "Tình trạng";
            // 
            // lblLoa
            // 
            this.lblLoa.AutoSize = true;
            this.lblLoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoa.Location = new System.Drawing.Point(770, 171);
            this.lblLoa.Name = "lblLoa";
            this.lblLoa.Size = new System.Drawing.Size(45, 25);
            this.lblLoa.TabIndex = 95;
            this.lblLoa.Text = "Loa";
            // 
            // lblODia
            // 
            this.lblODia.AutoSize = true;
            this.lblODia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblODia.Location = new System.Drawing.Point(770, 121);
            this.lblODia.Name = "lblODia";
            this.lblODia.Size = new System.Drawing.Size(59, 25);
            this.lblODia.TabIndex = 94;
            this.lblODia.Text = "Ổ đĩa";
            // 
            // lblBanPhim
            // 
            this.lblBanPhim.AutoSize = true;
            this.lblBanPhim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBanPhim.Location = new System.Drawing.Point(770, 71);
            this.lblBanPhim.Name = "lblBanPhim";
            this.lblBanPhim.Size = new System.Drawing.Size(94, 25);
            this.lblBanPhim.TabIndex = 93;
            this.lblBanPhim.Text = "Bàn phím";
            // 
            // lblChuot
            // 
            this.lblChuot.AutoSize = true;
            this.lblChuot.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChuot.Location = new System.Drawing.Point(770, 21);
            this.lblChuot.Name = "lblChuot";
            this.lblChuot.Size = new System.Drawing.Size(65, 25);
            this.lblChuot.TabIndex = 92;
            this.lblChuot.Text = "Chuột";
            // 
            // lblCoMH
            // 
            this.lblCoMH.AutoSize = true;
            this.lblCoMH.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCoMH.Location = new System.Drawing.Point(413, 221);
            this.lblCoMH.Name = "lblCoMH";
            this.lblCoMH.Size = new System.Drawing.Size(123, 25);
            this.lblCoMH.TabIndex = 91;
            this.lblCoMH.Text = "Cỡ màn hình";
            // 
            // lblManHinh
            // 
            this.lblManHinh.AutoSize = true;
            this.lblManHinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManHinh.Location = new System.Drawing.Point(413, 171);
            this.lblManHinh.Name = "lblManHinh";
            this.lblManHinh.Size = new System.Drawing.Size(93, 25);
            this.lblManHinh.TabIndex = 90;
            this.lblManHinh.Text = "Màn hình";
            // 
            // lblTocDo
            // 
            this.lblTocDo.AutoSize = true;
            this.lblTocDo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTocDo.Location = new System.Drawing.Point(413, 121);
            this.lblTocDo.Name = "lblTocDo";
            this.lblTocDo.Size = new System.Drawing.Size(73, 25);
            this.lblTocDo.TabIndex = 89;
            this.lblTocDo.Text = "Tốc độ";
            // 
            // lblRam
            // 
            this.lblRam.AutoSize = true;
            this.lblRam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRam.Location = new System.Drawing.Point(413, 71);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(52, 25);
            this.lblRam.TabIndex = 88;
            this.lblRam.Text = "Ram";
            // 
            // lblChip
            // 
            this.lblChip.AutoSize = true;
            this.lblChip.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChip.Location = new System.Drawing.Point(413, 21);
            this.lblChip.Name = "lblChip";
            this.lblChip.Size = new System.Drawing.Size(53, 25);
            this.lblChip.TabIndex = 87;
            this.lblChip.Text = "Chip";
            // 
            // lblDungLuong
            // 
            this.lblDungLuong.AutoSize = true;
            this.lblDungLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDungLuong.Location = new System.Drawing.Point(56, 221);
            this.lblDungLuong.Name = "lblDungLuong";
            this.lblDungLuong.Size = new System.Drawing.Size(112, 25);
            this.lblDungLuong.TabIndex = 86;
            this.lblDungLuong.Text = "Dung lượng";
            // 
            // lblOCung
            // 
            this.lblOCung.AutoSize = true;
            this.lblOCung.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOCung.Location = new System.Drawing.Point(56, 171);
            this.lblOCung.Name = "lblOCung";
            this.lblOCung.Size = new System.Drawing.Size(76, 25);
            this.lblOCung.TabIndex = 85;
            this.lblOCung.Text = "Ổ cứng";
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhong.Location = new System.Drawing.Point(56, 121);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(69, 25);
            this.lblPhong.TabIndex = 84;
            this.lblPhong.Text = "Phòng";
            // 
            // lblTenMay
            // 
            this.lblTenMay.AutoSize = true;
            this.lblTenMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenMay.Location = new System.Drawing.Point(56, 71);
            this.lblTenMay.Name = "lblTenMay";
            this.lblTenMay.Size = new System.Drawing.Size(89, 25);
            this.lblTenMay.TabIndex = 83;
            this.lblTenMay.Text = "Tên máy";
            // 
            // lblMaMay
            // 
            this.lblMaMay.AutoSize = true;
            this.lblMaMay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaMay.Location = new System.Drawing.Point(56, 21);
            this.lblMaMay.Name = "lblMaMay";
            this.lblMaMay.Size = new System.Drawing.Size(82, 25);
            this.lblMaMay.TabIndex = 82;
            this.lblMaMay.Text = "Mã máy";
            // 
            // cbCoManHinh
            // 
            this.cbCoManHinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCoManHinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCoManHinh.FormattingEnabled = true;
            this.cbCoManHinh.Location = new System.Drawing.Point(562, 222);
            this.cbCoManHinh.Name = "cbCoManHinh";
            this.cbCoManHinh.Size = new System.Drawing.Size(165, 28);
            this.cbCoManHinh.TabIndex = 119;
            this.cbCoManHinh.SelectedValueChanged += new System.EventHandler(this.cbCoManHinh_SelectedValueChanged);
            // 
            // frmTimKiemMayTinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.cbCoManHinh);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnHuyTimKiem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.dgvMayTinh);
            this.Controls.Add(this.cbTinhTrang);
            this.Controls.Add(this.cbLoa);
            this.Controls.Add(this.cbODia);
            this.Controls.Add(this.cbBanPhim);
            this.Controls.Add(this.cbChuot);
            this.Controls.Add(this.cbManHinh);
            this.Controls.Add(this.cbTocDo);
            this.Controls.Add(this.cbRam);
            this.Controls.Add(this.cbChip);
            this.Controls.Add(this.cbDungLuong);
            this.Controls.Add(this.cbOCung);
            this.Controls.Add(this.cbPhong);
            this.Controls.Add(this.txtTenMay);
            this.Controls.Add(this.txtMaMay);
            this.Controls.Add(this.lblTinhTrang);
            this.Controls.Add(this.lblLoa);
            this.Controls.Add(this.lblODia);
            this.Controls.Add(this.lblBanPhim);
            this.Controls.Add(this.lblChuot);
            this.Controls.Add(this.lblCoMH);
            this.Controls.Add(this.lblManHinh);
            this.Controls.Add(this.lblTocDo);
            this.Controls.Add(this.lblRam);
            this.Controls.Add(this.lblChip);
            this.Controls.Add(this.lblDungLuong);
            this.Controls.Add(this.lblOCung);
            this.Controls.Add(this.lblPhong);
            this.Controls.Add(this.lblTenMay);
            this.Controls.Add(this.lblMaMay);
            this.Name = "frmTimKiemMayTinh";
            this.Text = "frmTimKiemMayTinh";
            this.Load += new System.EventHandler(this.frmTimKiemMayTinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMayTinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnHuyTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvMayTinh;
        private System.Windows.Forms.ComboBox cbTinhTrang;
        private System.Windows.Forms.ComboBox cbLoa;
        private System.Windows.Forms.ComboBox cbODia;
        private System.Windows.Forms.ComboBox cbBanPhim;
        private System.Windows.Forms.ComboBox cbChuot;
        private System.Windows.Forms.ComboBox cbManHinh;
        private System.Windows.Forms.ComboBox cbTocDo;
        private System.Windows.Forms.ComboBox cbRam;
        private System.Windows.Forms.ComboBox cbChip;
        private System.Windows.Forms.ComboBox cbDungLuong;
        private System.Windows.Forms.ComboBox cbOCung;
        private System.Windows.Forms.ComboBox cbPhong;
        private System.Windows.Forms.TextBox txtTenMay;
        private System.Windows.Forms.TextBox txtMaMay;
        private System.Windows.Forms.Label lblTinhTrang;
        private System.Windows.Forms.Label lblLoa;
        private System.Windows.Forms.Label lblODia;
        private System.Windows.Forms.Label lblBanPhim;
        private System.Windows.Forms.Label lblChuot;
        private System.Windows.Forms.Label lblCoMH;
        private System.Windows.Forms.Label lblManHinh;
        private System.Windows.Forms.Label lblTocDo;
        private System.Windows.Forms.Label lblRam;
        private System.Windows.Forms.Label lblChip;
        private System.Windows.Forms.Label lblDungLuong;
        private System.Windows.Forms.Label lblOCung;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.Label lblTenMay;
        private System.Windows.Forms.Label lblMaMay;
        private System.Windows.Forms.ComboBox cbCoManHinh;
    }
}