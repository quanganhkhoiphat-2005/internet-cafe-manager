namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmTTBaoTri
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
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblMaNguyenNhan = new System.Windows.Forms.Label();
            this.dgvBaoTri = new System.Windows.Forms.DataGridView();
            this.txtMaBaoTri = new System.Windows.Forms.TextBox();
            this.lblMaNhaBT = new System.Windows.Forms.Label();
            this.lblMaBaoTri = new System.Windows.Forms.Label();
            this.maskNgayBT = new System.Windows.Forms.MaskedTextBox();
            this.lblTongChiPhi = new System.Windows.Forms.Label();
            this.lblNgayBT = new System.Windows.Forms.Label();
            this.lblMaGiaiPhap = new System.Windows.Forms.Label();
            this.cbMaNguyenNhan = new System.Windows.Forms.ComboBox();
            this.cbMaNhaBT = new System.Windows.Forms.ComboBox();
            this.cbMaGiaiPhap = new System.Windows.Forms.ComboBox();
            this.txtTongChiPhi = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoTri)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBoQua
            // 
            this.btnBoQua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnBoQua.Enabled = false;
            this.btnBoQua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoQua.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.HUY;
            this.btnBoQua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBoQua.Location = new System.Drawing.Point(596, 530);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Size = new System.Drawing.Size(135, 70);
            this.btnBoQua.TabIndex = 197;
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
            this.btnLuu.Location = new System.Drawing.Point(790, 530);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLuu.Size = new System.Drawing.Size(135, 70);
            this.btnLuu.TabIndex = 196;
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
            this.btnXoa.Location = new System.Drawing.Point(402, 530);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnXoa.Size = new System.Drawing.Size(135, 70);
            this.btnXoa.TabIndex = 195;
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
            this.btnSua.Location = new System.Drawing.Point(208, 530);
            this.btnSua.Name = "btnSua";
            this.btnSua.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSua.Size = new System.Drawing.Size(135, 70);
            this.btnSua.TabIndex = 194;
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
            this.btnThem.Location = new System.Drawing.Point(14, 530);
            this.btnThem.Name = "btnThem";
            this.btnThem.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThem.Size = new System.Drawing.Size(135, 70);
            this.btnThem.TabIndex = 193;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // lblMaNguyenNhan
            // 
            this.lblMaNguyenNhan.AutoSize = true;
            this.lblMaNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaNguyenNhan.Location = new System.Drawing.Point(783, 40);
            this.lblMaNguyenNhan.Name = "lblMaNguyenNhan";
            this.lblMaNguyenNhan.Size = new System.Drawing.Size(188, 29);
            this.lblMaNguyenNhan.TabIndex = 192;
            this.lblMaNguyenNhan.Text = "Mã nguyên nhân";
            // 
            // dgvBaoTri
            // 
            this.dgvBaoTri.AllowUserToAddRows = false;
            this.dgvBaoTri.AllowUserToDeleteRows = false;
            this.dgvBaoTri.AllowUserToResizeColumns = false;
            this.dgvBaoTri.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBaoTri.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBaoTri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBaoTri.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBaoTri.Location = new System.Drawing.Point(14, 204);
            this.dgvBaoTri.Name = "dgvBaoTri";
            this.dgvBaoTri.ReadOnly = true;
            this.dgvBaoTri.RowHeadersWidth = 51;
            this.dgvBaoTri.RowTemplate.Height = 24;
            this.dgvBaoTri.Size = new System.Drawing.Size(1110, 302);
            this.dgvBaoTri.TabIndex = 191;
            this.dgvBaoTri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaoTri_CellClick);
            // 
            // txtMaBaoTri
            // 
            this.txtMaBaoTri.Enabled = false;
            this.txtMaBaoTri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaBaoTri.Location = new System.Drawing.Point(177, 43);
            this.txtMaBaoTri.Name = "txtMaBaoTri";
            this.txtMaBaoTri.Size = new System.Drawing.Size(136, 27);
            this.txtMaBaoTri.TabIndex = 189;
            // 
            // lblMaNhaBT
            // 
            this.lblMaNhaBT.AutoSize = true;
            this.lblMaNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaNhaBT.Location = new System.Drawing.Point(381, 43);
            this.lblMaNhaBT.Name = "lblMaNhaBT";
            this.lblMaNhaBT.Size = new System.Drawing.Size(164, 29);
            this.lblMaNhaBT.TabIndex = 188;
            this.lblMaNhaBT.Text = "Mã nhà bảo trì";
            // 
            // lblMaBaoTri
            // 
            this.lblMaBaoTri.AutoSize = true;
            this.lblMaBaoTri.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaBaoTri.Location = new System.Drawing.Point(12, 43);
            this.lblMaBaoTri.Name = "lblMaBaoTri";
            this.lblMaBaoTri.Size = new System.Drawing.Size(119, 29);
            this.lblMaBaoTri.TabIndex = 187;
            this.lblMaBaoTri.Text = "Mã bảo trì";
            // 
            // maskNgayBT
            // 
            this.maskNgayBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskNgayBT.Location = new System.Drawing.Point(559, 127);
            this.maskNgayBT.Mask = "00/00/0000";
            this.maskNgayBT.Name = "maskNgayBT";
            this.maskNgayBT.Size = new System.Drawing.Size(136, 27);
            this.maskNgayBT.TabIndex = 204;
            this.maskNgayBT.ValidatingType = typeof(System.DateTime);
            // 
            // lblTongChiPhi
            // 
            this.lblTongChiPhi.AutoSize = true;
            this.lblTongChiPhi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongChiPhi.Location = new System.Drawing.Point(783, 120);
            this.lblTongChiPhi.Name = "lblTongChiPhi";
            this.lblTongChiPhi.Size = new System.Drawing.Size(146, 29);
            this.lblTongChiPhi.TabIndex = 203;
            this.lblTongChiPhi.Text = "Tổng chi phí";
            // 
            // lblNgayBT
            // 
            this.lblNgayBT.AutoSize = true;
            this.lblNgayBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayBT.Location = new System.Drawing.Point(381, 123);
            this.lblNgayBT.Name = "lblNgayBT";
            this.lblNgayBT.Size = new System.Drawing.Size(142, 29);
            this.lblNgayBT.TabIndex = 200;
            this.lblNgayBT.Text = "Ngày bảo trì";
            // 
            // lblMaGiaiPhap
            // 
            this.lblMaGiaiPhap.AutoSize = true;
            this.lblMaGiaiPhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaGiaiPhap.Location = new System.Drawing.Point(12, 123);
            this.lblMaGiaiPhap.Name = "lblMaGiaiPhap";
            this.lblMaGiaiPhap.Size = new System.Drawing.Size(151, 29);
            this.lblMaGiaiPhap.TabIndex = 199;
            this.lblMaGiaiPhap.Text = "Mã giải pháp";
            // 
            // cbMaNguyenNhan
            // 
            this.cbMaNguyenNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMaNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaNguyenNhan.FormattingEnabled = true;
            this.cbMaNguyenNhan.Location = new System.Drawing.Point(988, 41);
            this.cbMaNguyenNhan.Name = "cbMaNguyenNhan";
            this.cbMaNguyenNhan.Size = new System.Drawing.Size(136, 28);
            this.cbMaNguyenNhan.TabIndex = 206;
            // 
            // cbMaNhaBT
            // 
            this.cbMaNhaBT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMaNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaNhaBT.FormattingEnabled = true;
            this.cbMaNhaBT.Location = new System.Drawing.Point(559, 43);
            this.cbMaNhaBT.Name = "cbMaNhaBT";
            this.cbMaNhaBT.Size = new System.Drawing.Size(136, 28);
            this.cbMaNhaBT.TabIndex = 207;
            // 
            // cbMaGiaiPhap
            // 
            this.cbMaGiaiPhap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMaGiaiPhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaGiaiPhap.FormattingEnabled = true;
            this.cbMaGiaiPhap.Location = new System.Drawing.Point(177, 127);
            this.cbMaGiaiPhap.Name = "cbMaGiaiPhap";
            this.cbMaGiaiPhap.Size = new System.Drawing.Size(136, 28);
            this.cbMaGiaiPhap.TabIndex = 208;
            // 
            // txtTongChiPhi
            // 
            this.txtTongChiPhi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongChiPhi.Location = new System.Drawing.Point(988, 125);
            this.txtTongChiPhi.Name = "txtTongChiPhi";
            this.txtTongChiPhi.Size = new System.Drawing.Size(136, 27);
            this.txtTongChiPhi.TabIndex = 209;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.TIMKIEM;
            this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiem.Location = new System.Drawing.Point(984, 530);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(135, 70);
            this.btnTimKiem.TabIndex = 210;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // frmTTBaoTri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 620);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtTongChiPhi);
            this.Controls.Add(this.cbMaGiaiPhap);
            this.Controls.Add(this.cbMaNhaBT);
            this.Controls.Add(this.cbMaNguyenNhan);
            this.Controls.Add(this.maskNgayBT);
            this.Controls.Add(this.lblTongChiPhi);
            this.Controls.Add(this.lblNgayBT);
            this.Controls.Add(this.lblMaGiaiPhap);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lblMaNguyenNhan);
            this.Controls.Add(this.dgvBaoTri);
            this.Controls.Add(this.txtMaBaoTri);
            this.Controls.Add(this.lblMaNhaBT);
            this.Controls.Add(this.lblMaBaoTri);
            this.Name = "frmTTBaoTri";
            this.Text = ".";
            this.Load += new System.EventHandler(this.frmTTBaoTri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoTri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblMaNguyenNhan;
        private System.Windows.Forms.DataGridView dgvBaoTri;
        private System.Windows.Forms.TextBox txtMaBaoTri;
        private System.Windows.Forms.Label lblMaNhaBT;
        private System.Windows.Forms.Label lblMaBaoTri;
        private System.Windows.Forms.MaskedTextBox maskNgayBT;
        private System.Windows.Forms.Label lblTongChiPhi;
        private System.Windows.Forms.Label lblNgayBT;
        private System.Windows.Forms.Label lblMaGiaiPhap;
        private System.Windows.Forms.ComboBox cbMaNguyenNhan;
        private System.Windows.Forms.ComboBox cbMaNhaBT;
        private System.Windows.Forms.ComboBox cbMaGiaiPhap;
        private System.Windows.Forms.TextBox txtTongChiPhi;
        private System.Windows.Forms.Button btnTimKiem;
    }
}