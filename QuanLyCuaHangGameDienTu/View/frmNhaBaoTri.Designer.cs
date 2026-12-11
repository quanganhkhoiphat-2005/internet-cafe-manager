namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmNhaBaoTri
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
            this.maskSDT = new System.Windows.Forms.MaskedTextBox();
            this.lblSoDT = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dgvNhaBaoTri = new System.Windows.Forms.DataGridView();
            this.txtTenNhaBT = new System.Windows.Forms.TextBox();
            this.txtMaNhaBT = new System.Windows.Forms.TextBox();
            this.lblTenNhaBT = new System.Windows.Forms.Label();
            this.lblMaNhaBT = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhaBaoTri)).BeginInit();
            this.SuspendLayout();
            // 
            // maskSDT
            // 
            this.maskSDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskSDT.Location = new System.Drawing.Point(838, 94);
            this.maskSDT.Mask = "(999) 000-0000";
            this.maskSDT.Name = "maskSDT";
            this.maskSDT.Size = new System.Drawing.Size(227, 30);
            this.maskSDT.TabIndex = 147;
            // 
            // lblSoDT
            // 
            this.lblSoDT.AutoSize = true;
            this.lblSoDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoDT.Location = new System.Drawing.Point(662, 94);
            this.lblSoDT.Name = "lblSoDT";
            this.lblSoDT.Size = new System.Drawing.Size(154, 29);
            this.lblSoDT.TabIndex = 144;
            this.lblSoDT.Text = "Số điện thoại";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiaChi.Location = new System.Drawing.Point(838, 19);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(227, 30);
            this.txtDiaChi.TabIndex = 142;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiaChi.Location = new System.Drawing.Point(662, 19);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(86, 29);
            this.lblDiaChi.TabIndex = 141;
            this.lblDiaChi.Text = "Địa chỉ";
            // 
            // btnBoQua
            // 
            this.btnBoQua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnBoQua.Enabled = false;
            this.btnBoQua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoQua.Image = global::QuanLyCuaHangGameDienTu.Properties.Resources.HUY;
            this.btnBoQua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBoQua.Location = new System.Drawing.Point(691, 593);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Size = new System.Drawing.Size(135, 70);
            this.btnBoQua.TabIndex = 139;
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
            this.btnLuu.Location = new System.Drawing.Point(891, 593);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLuu.Size = new System.Drawing.Size(135, 70);
            this.btnLuu.TabIndex = 138;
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
            this.btnXoa.Location = new System.Drawing.Point(491, 593);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnXoa.Size = new System.Drawing.Size(135, 70);
            this.btnXoa.TabIndex = 137;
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
            this.btnSua.Location = new System.Drawing.Point(291, 593);
            this.btnSua.Name = "btnSua";
            this.btnSua.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSua.Size = new System.Drawing.Size(135, 70);
            this.btnSua.TabIndex = 136;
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
            this.btnThem.Location = new System.Drawing.Point(91, 593);
            this.btnThem.Name = "btnThem";
            this.btnThem.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThem.Size = new System.Drawing.Size(135, 70);
            this.btnThem.TabIndex = 135;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dgvNhaBaoTri
            // 
            this.dgvNhaBaoTri.AllowUserToAddRows = false;
            this.dgvNhaBaoTri.AllowUserToDeleteRows = false;
            this.dgvNhaBaoTri.AllowUserToResizeColumns = false;
            this.dgvNhaBaoTri.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNhaBaoTri.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNhaBaoTri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNhaBaoTri.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNhaBaoTri.Location = new System.Drawing.Point(12, 172);
            this.dgvNhaBaoTri.Name = "dgvNhaBaoTri";
            this.dgvNhaBaoTri.ReadOnly = true;
            this.dgvNhaBaoTri.RowHeadersWidth = 51;
            this.dgvNhaBaoTri.RowTemplate.Height = 24;
            this.dgvNhaBaoTri.Size = new System.Drawing.Size(1106, 402);
            this.dgvNhaBaoTri.TabIndex = 134;
            this.dgvNhaBaoTri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhaBaoTri_CellClick);
            // 
            // txtTenNhaBT
            // 
            this.txtTenNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNhaBT.Location = new System.Drawing.Point(238, 93);
            this.txtTenNhaBT.Name = "txtTenNhaBT";
            this.txtTenNhaBT.Size = new System.Drawing.Size(211, 30);
            this.txtTenNhaBT.TabIndex = 133;
            // 
            // txtMaNhaBT
            // 
            this.txtMaNhaBT.Enabled = false;
            this.txtMaNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNhaBT.Location = new System.Drawing.Point(238, 21);
            this.txtMaNhaBT.Name = "txtMaNhaBT";
            this.txtMaNhaBT.Size = new System.Drawing.Size(211, 30);
            this.txtMaNhaBT.TabIndex = 132;
            // 
            // lblTenNhaBT
            // 
            this.lblTenNhaBT.AutoSize = true;
            this.lblTenNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenNhaBT.Location = new System.Drawing.Point(49, 93);
            this.lblTenNhaBT.Name = "lblTenNhaBT";
            this.lblTenNhaBT.Size = new System.Drawing.Size(174, 29);
            this.lblTenNhaBT.TabIndex = 131;
            this.lblTenNhaBT.Text = "Tên nhà bảo trì";
            // 
            // lblMaNhaBT
            // 
            this.lblMaNhaBT.AutoSize = true;
            this.lblMaNhaBT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaNhaBT.Location = new System.Drawing.Point(49, 21);
            this.lblMaNhaBT.Name = "lblMaNhaBT";
            this.lblMaNhaBT.Size = new System.Drawing.Size(164, 29);
            this.lblMaNhaBT.TabIndex = 130;
            this.lblMaNhaBT.Text = "Mã nhà bảo trì";
            // 
            // frmNhaBaoTri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.maskSDT);
            this.Controls.Add(this.lblSoDT);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.lblDiaChi);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvNhaBaoTri);
            this.Controls.Add(this.txtTenNhaBT);
            this.Controls.Add(this.txtMaNhaBT);
            this.Controls.Add(this.lblTenNhaBT);
            this.Controls.Add(this.lblMaNhaBT);
            this.Name = "frmNhaBaoTri";
            this.Text = "frmNhaBaoTri";
            this.Load += new System.EventHandler(this.frmNhaBaoTri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhaBaoTri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MaskedTextBox maskSDT;
        private System.Windows.Forms.Label lblSoDT;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvNhaBaoTri;
        private System.Windows.Forms.TextBox txtTenNhaBT;
        private System.Windows.Forms.TextBox txtMaNhaBT;
        private System.Windows.Forms.Label lblTenNhaBT;
        private System.Windows.Forms.Label lblMaNhaBT;
    }
}