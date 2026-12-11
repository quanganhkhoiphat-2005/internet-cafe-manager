namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmTimKiemBaoTri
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
            this.txtTongChiPhi = new System.Windows.Forms.TextBox();
            this.cbMaGiaiPhap = new System.Windows.Forms.ComboBox();
            this.cbMaNhaBT = new System.Windows.Forms.ComboBox();
            this.cbMaNguyenNhan = new System.Windows.Forms.ComboBox();
            this.maskNgayBT = new System.Windows.Forms.MaskedTextBox();
            this.lblTongChiPhi = new System.Windows.Forms.Label();
            this.lblNgayBT = new System.Windows.Forms.Label();
            this.lblMaGiaiPhap = new System.Windows.Forms.Label();
            this.lblMaNguyenNhan = new System.Windows.Forms.Label();
            this.dgvBaoTri = new System.Windows.Forms.DataGridView();
            this.txtMaBaoTri = new System.Windows.Forms.TextBox();
            this.lblMaNhaBT = new System.Windows.Forms.Label();
            this.lblMaBaoTri = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnHuyTimKiem = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoTri)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTongChiPhi
            // 
            this.txtTongChiPhi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongChiPhi.Location = new System.Drawing.Point(989, 117);
            this.txtTongChiPhi.Name = "txtTongChiPhi";
            this.txtTongChiPhi.Size = new System.Drawing.Size(136, 27);
            this.txtTongChiPhi.TabIndex = 228;
            // 
            // cbMaGiaiPhap
            // 
            this.cbMaGiaiPhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaGiaiPhap.FormattingEnabled = true;
            this.cbMaGiaiPhap.Location = new System.Drawing.Point(178, 119);
            this.cbMaGiaiPhap.Name = "cbMaGiaiPhap";
            this.cbMaGiaiPhap.Size = new System.Drawing.Size(136, 28);
            this.cbMaGiaiPhap.TabIndex = 227;
            // 
            // cbMaNhaBT
            // 
            this.cbMaNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaNhaBT.FormattingEnabled = true;
            this.cbMaNhaBT.Location = new System.Drawing.Point(560, 35);
            this.cbMaNhaBT.Name = "cbMaNhaBT";
            this.cbMaNhaBT.Size = new System.Drawing.Size(136, 28);
            this.cbMaNhaBT.TabIndex = 226;
            // 
            // cbMaNguyenNhan
            // 
            this.cbMaNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMaNguyenNhan.FormattingEnabled = true;
            this.cbMaNguyenNhan.Location = new System.Drawing.Point(989, 33);
            this.cbMaNguyenNhan.Name = "cbMaNguyenNhan";
            this.cbMaNguyenNhan.Size = new System.Drawing.Size(136, 28);
            this.cbMaNguyenNhan.TabIndex = 225;
            // 
            // maskNgayBT
            // 
            this.maskNgayBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskNgayBT.Location = new System.Drawing.Point(560, 119);
            this.maskNgayBT.Mask = "00/00/0000";
            this.maskNgayBT.Name = "maskNgayBT";
            this.maskNgayBT.Size = new System.Drawing.Size(136, 27);
            this.maskNgayBT.TabIndex = 224;
            this.maskNgayBT.ValidatingType = typeof(System.DateTime);
            // 
            // lblTongChiPhi
            // 
            this.lblTongChiPhi.AutoSize = true;
            this.lblTongChiPhi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongChiPhi.Location = new System.Drawing.Point(784, 112);
            this.lblTongChiPhi.Name = "lblTongChiPhi";
            this.lblTongChiPhi.Size = new System.Drawing.Size(146, 29);
            this.lblTongChiPhi.TabIndex = 223;
            this.lblTongChiPhi.Text = "Tổng chi phí";
            // 
            // lblNgayBT
            // 
            this.lblNgayBT.AutoSize = true;
            this.lblNgayBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayBT.Location = new System.Drawing.Point(382, 115);
            this.lblNgayBT.Name = "lblNgayBT";
            this.lblNgayBT.Size = new System.Drawing.Size(142, 29);
            this.lblNgayBT.TabIndex = 222;
            this.lblNgayBT.Text = "Ngày bảo trì";
            // 
            // lblMaGiaiPhap
            // 
            this.lblMaGiaiPhap.AutoSize = true;
            this.lblMaGiaiPhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaGiaiPhap.Location = new System.Drawing.Point(13, 115);
            this.lblMaGiaiPhap.Name = "lblMaGiaiPhap";
            this.lblMaGiaiPhap.Size = new System.Drawing.Size(151, 29);
            this.lblMaGiaiPhap.TabIndex = 221;
            this.lblMaGiaiPhap.Text = "Mã giải pháp";
            // 
            // lblMaNguyenNhan
            // 
            this.lblMaNguyenNhan.AutoSize = true;
            this.lblMaNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaNguyenNhan.Location = new System.Drawing.Point(784, 32);
            this.lblMaNguyenNhan.Name = "lblMaNguyenNhan";
            this.lblMaNguyenNhan.Size = new System.Drawing.Size(188, 29);
            this.lblMaNguyenNhan.TabIndex = 215;
            this.lblMaNguyenNhan.Text = "Mã nguyên nhân";
            // 
            // dgvBaoTri
            // 
            this.dgvBaoTri.AllowUserToAddRows = false;
            this.dgvBaoTri.AllowUserToDeleteRows = false;
            this.dgvBaoTri.AllowUserToResizeColumns = false;
            this.dgvBaoTri.AllowUserToResizeRows = false;
            this.dgvBaoTri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
            this.dgvBaoTri.Location = new System.Drawing.Point(15, 196);
            this.dgvBaoTri.Name = "dgvBaoTri";
            this.dgvBaoTri.ReadOnly = true;
            this.dgvBaoTri.RowHeadersWidth = 51;
            this.dgvBaoTri.RowTemplate.Height = 24;
            this.dgvBaoTri.Size = new System.Drawing.Size(1110, 301);
            this.dgvBaoTri.TabIndex = 214;
            this.dgvBaoTri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBaoTri_CellClick);
            // 
            // txtMaBaoTri
            // 
            this.txtMaBaoTri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaBaoTri.Location = new System.Drawing.Point(178, 35);
            this.txtMaBaoTri.Name = "txtMaBaoTri";
            this.txtMaBaoTri.Size = new System.Drawing.Size(136, 27);
            this.txtMaBaoTri.TabIndex = 213;
            // 
            // lblMaNhaBT
            // 
            this.lblMaNhaBT.AutoSize = true;
            this.lblMaNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaNhaBT.Location = new System.Drawing.Point(382, 35);
            this.lblMaNhaBT.Name = "lblMaNhaBT";
            this.lblMaNhaBT.Size = new System.Drawing.Size(164, 29);
            this.lblMaNhaBT.TabIndex = 212;
            this.lblMaNhaBT.Text = "Mã nhà bảo trì";
            // 
            // lblMaBaoTri
            // 
            this.lblMaBaoTri.AutoSize = true;
            this.lblMaBaoTri.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaBaoTri.Location = new System.Drawing.Point(13, 35);
            this.lblMaBaoTri.Name = "lblMaBaoTri";
            this.lblMaBaoTri.Size = new System.Drawing.Size(119, 29);
            this.lblMaBaoTri.TabIndex = 211;
            this.lblMaBaoTri.Text = "Mã bảo trì";
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDong.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.dong;
            this.btnDong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDong.Location = new System.Drawing.Point(827, 529);
            this.btnDong.Name = "btnDong";
            this.btnDong.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnDong.Size = new System.Drawing.Size(194, 70);
            this.btnDong.TabIndex = 231;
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
            this.btnHuyTimKiem.Location = new System.Drawing.Point(474, 529);
            this.btnHuyTimKiem.Name = "btnHuyTimKiem";
            this.btnHuyTimKiem.Size = new System.Drawing.Size(194, 70);
            this.btnHuyTimKiem.TabIndex = 230;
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
            this.btnTimKiem.Location = new System.Drawing.Point(117, 529);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(194, 70);
            this.btnTimKiem.TabIndex = 229;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // frmTimKiemBaoTri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 620);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnHuyTimKiem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtTongChiPhi);
            this.Controls.Add(this.cbMaGiaiPhap);
            this.Controls.Add(this.cbMaNhaBT);
            this.Controls.Add(this.cbMaNguyenNhan);
            this.Controls.Add(this.maskNgayBT);
            this.Controls.Add(this.lblTongChiPhi);
            this.Controls.Add(this.lblNgayBT);
            this.Controls.Add(this.lblMaGiaiPhap);
            this.Controls.Add(this.lblMaNguyenNhan);
            this.Controls.Add(this.dgvBaoTri);
            this.Controls.Add(this.txtMaBaoTri);
            this.Controls.Add(this.lblMaNhaBT);
            this.Controls.Add(this.lblMaBaoTri);
            this.Name = "frmTimKiemBaoTri";
            this.Text = "frmTimKiemBaoTri";
            this.Load += new System.EventHandler(this.frmTimKiemBaoTri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoTri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTongChiPhi;
        private System.Windows.Forms.ComboBox cbMaGiaiPhap;
        private System.Windows.Forms.ComboBox cbMaNhaBT;
        private System.Windows.Forms.ComboBox cbMaNguyenNhan;
        private System.Windows.Forms.MaskedTextBox maskNgayBT;
        private System.Windows.Forms.Label lblTongChiPhi;
        private System.Windows.Forms.Label lblNgayBT;
        private System.Windows.Forms.Label lblMaGiaiPhap;
        private System.Windows.Forms.Label lblMaNguyenNhan;
        private System.Windows.Forms.DataGridView dgvBaoTri;
        private System.Windows.Forms.TextBox txtMaBaoTri;
        private System.Windows.Forms.Label lblMaNhaBT;
        private System.Windows.Forms.Label lblMaBaoTri;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnHuyTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
    }
}