namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmNguyenNhan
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
            this.dgvNguyenNhan = new System.Windows.Forms.DataGridView();
            this.txtTenNguyenNhan = new System.Windows.Forms.TextBox();
            this.txtMaNguyenNhan = new System.Windows.Forms.TextBox();
            this.lblTenNguyenNhan = new System.Windows.Forms.Label();
            this.lblMaNguyenNhan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenNhan)).BeginInit();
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
            this.btnBoQua.Location = new System.Drawing.Point(691, 593);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Size = new System.Drawing.Size(135, 70);
            this.btnBoQua.TabIndex = 158;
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
            this.btnLuu.TabIndex = 157;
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
            this.btnXoa.TabIndex = 156;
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
            this.btnSua.TabIndex = 155;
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
            this.btnThem.TabIndex = 154;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dgvNguyenNhan
            // 
            this.dgvNguyenNhan.AllowUserToAddRows = false;
            this.dgvNguyenNhan.AllowUserToDeleteRows = false;
            this.dgvNguyenNhan.AllowUserToResizeColumns = false;
            this.dgvNguyenNhan.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNguyenNhan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNguyenNhan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvNguyenNhan.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNguyenNhan.Location = new System.Drawing.Point(12, 134);
            this.dgvNguyenNhan.Name = "dgvNguyenNhan";
            this.dgvNguyenNhan.ReadOnly = true;
            this.dgvNguyenNhan.RowHeadersWidth = 51;
            this.dgvNguyenNhan.RowTemplate.Height = 24;
            this.dgvNguyenNhan.Size = new System.Drawing.Size(1110, 439);
            this.dgvNguyenNhan.TabIndex = 153;
            this.dgvNguyenNhan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNguyenNhan_CellClick);
            // 
            // txtTenNguyenNhan
            // 
            this.txtTenNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenNguyenNhan.Location = new System.Drawing.Point(869, 56);
            this.txtTenNguyenNhan.Name = "txtTenNguyenNhan";
            this.txtTenNguyenNhan.Size = new System.Drawing.Size(200, 30);
            this.txtTenNguyenNhan.TabIndex = 152;
            // 
            // txtMaNguyenNhan
            // 
            this.txtMaNguyenNhan.Enabled = false;
            this.txtMaNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNguyenNhan.Location = new System.Drawing.Point(357, 56);
            this.txtMaNguyenNhan.Name = "txtMaNguyenNhan";
            this.txtMaNguyenNhan.Size = new System.Drawing.Size(200, 30);
            this.txtMaNguyenNhan.TabIndex = 151;
            // 
            // lblTenNguyenNhan
            // 
            this.lblTenNguyenNhan.AutoSize = true;
            this.lblTenNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenNguyenNhan.Location = new System.Drawing.Point(620, 56);
            this.lblTenNguyenNhan.Name = "lblTenNguyenNhan";
            this.lblTenNguyenNhan.Size = new System.Drawing.Size(235, 32);
            this.lblTenNguyenNhan.TabIndex = 150;
            this.lblTenNguyenNhan.Text = "Tên nguyên nhân";
            // 
            // lblMaNguyenNhan
            // 
            this.lblMaNguyenNhan.AutoSize = true;
            this.lblMaNguyenNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaNguyenNhan.Location = new System.Drawing.Point(108, 56);
            this.lblMaNguyenNhan.Name = "lblMaNguyenNhan";
            this.lblMaNguyenNhan.Size = new System.Drawing.Size(225, 32);
            this.lblMaNguyenNhan.TabIndex = 149;
            this.lblMaNguyenNhan.Text = "Mã nguyên nhân";
            // 
            // frmNguyenNhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.dgvNguyenNhan);
            this.Controls.Add(this.txtTenNguyenNhan);
            this.Controls.Add(this.txtMaNguyenNhan);
            this.Controls.Add(this.lblTenNguyenNhan);
            this.Controls.Add(this.lblMaNguyenNhan);
            this.Name = "frmNguyenNhan";
            this.Text = "frmNguyenNhan";
            this.Load += new System.EventHandler(this.frmNguyenNhan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenNhan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DataGridView dgvNguyenNhan;
        private System.Windows.Forms.TextBox txtTenNguyenNhan;
        private System.Windows.Forms.TextBox txtMaNguyenNhan;
        private System.Windows.Forms.Label lblTenNguyenNhan;
        private System.Windows.Forms.Label lblMaNguyenNhan;
    }
}