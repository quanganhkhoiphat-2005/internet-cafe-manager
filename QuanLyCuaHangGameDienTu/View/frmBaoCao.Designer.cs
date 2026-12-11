namespace QuanLyCuaHangGameDienTu.View
{

    partial class frmBaoCao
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
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.maskNgayKetThuc = new System.Windows.Forms.MaskedTextBox();
            this.lblNgayKetThuc = new System.Windows.Forms.Label();
            this.maskNgayBatDau = new System.Windows.Forms.MaskedTextBox();
            this.lblNgayBatDau = new System.Windows.Forms.Label();
            this.lblBaoCaoDoanhThu = new System.Windows.Forms.Label();
            this.lblBaoCaoChiPhi = new System.Windows.Forms.Label();
            this.dgvChiPhi = new System.Windows.Forms.DataGridView();
            this.tblLayoutSoGio = new System.Windows.Forms.TableLayoutPanel();
            this.lblSoGio2 = new System.Windows.Forms.Label();
            this.lblSoGio1 = new System.Windows.Forms.Label();
            this.tblLayoutPhongChoi = new System.Windows.Forms.TableLayoutPanel();
            this.lblPhongChoi2 = new System.Windows.Forms.Label();
            this.lblPhongChoi1 = new System.Windows.Forms.Label();
            this.tblLayoutChiPhi = new System.Windows.Forms.TableLayoutPanel();
            this.lblChiPhi2 = new System.Windows.Forms.Label();
            this.lblChiPhi1 = new System.Windows.Forms.Label();
            this.tblLayoutDoanhThu = new System.Windows.Forms.TableLayoutPanel();
            this.lblDoanhThu2 = new System.Windows.Forms.Label();
            this.lblDoanhThu1 = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnXuatBaoCao = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiPhi)).BeginInit();
            this.tblLayoutSoGio.SuspendLayout();
            this.tblLayoutPhongChoi.SuspendLayout();
            this.tblLayoutChiPhi.SuspendLayout();
            this.tblLayoutDoanhThu.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AllowUserToResizeColumns = false;
            this.dgvDoanhThu.AllowUserToResizeRows = false;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Location = new System.Drawing.Point(31, 202);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersWidth = 51;
            this.dgvDoanhThu.RowTemplate.Height = 24;
            this.dgvDoanhThu.Size = new System.Drawing.Size(694, 220);
            this.dgvDoanhThu.TabIndex = 4;
            // 
            // maskNgayKetThuc
            // 
            this.maskNgayKetThuc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskNgayKetThuc.Location = new System.Drawing.Point(850, 345);
            this.maskNgayKetThuc.Mask = "00/00/0000";
            this.maskNgayKetThuc.Name = "maskNgayKetThuc";
            this.maskNgayKetThuc.Size = new System.Drawing.Size(244, 30);
            this.maskNgayKetThuc.TabIndex = 9;
            this.maskNgayKetThuc.ValidatingType = typeof(System.DateTime);
            // 
            // lblNgayKetThuc
            // 
            this.lblNgayKetThuc.AutoSize = true;
            this.lblNgayKetThuc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayKetThuc.Location = new System.Drawing.Point(774, 348);
            this.lblNgayKetThuc.Name = "lblNgayKetThuc";
            this.lblNgayKetThuc.Size = new System.Drawing.Size(47, 28);
            this.lblNgayKetThuc.TabIndex = 8;
            this.lblNgayKetThuc.Text = "Đến";
            // 
            // maskNgayBatDau
            // 
            this.maskNgayBatDau.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskNgayBatDau.Location = new System.Drawing.Point(850, 283);
            this.maskNgayBatDau.Mask = "00/00/0000";
            this.maskNgayBatDau.Name = "maskNgayBatDau";
            this.maskNgayBatDau.Size = new System.Drawing.Size(244, 30);
            this.maskNgayBatDau.TabIndex = 7;
            this.maskNgayBatDau.ValidatingType = typeof(System.DateTime);
            // 
            // lblNgayBatDau
            // 
            this.lblNgayBatDau.AutoSize = true;
            this.lblNgayBatDau.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayBatDau.Location = new System.Drawing.Point(774, 285);
            this.lblNgayBatDau.Name = "lblNgayBatDau";
            this.lblNgayBatDau.Size = new System.Drawing.Size(34, 28);
            this.lblNgayBatDau.TabIndex = 6;
            this.lblNgayBatDau.Text = "Từ";
            // 
            // lblBaoCaoDoanhThu
            // 
            this.lblBaoCaoDoanhThu.AutoSize = true;
            this.lblBaoCaoDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoCaoDoanhThu.Location = new System.Drawing.Point(28, 170);
            this.lblBaoCaoDoanhThu.Name = "lblBaoCaoDoanhThu";
            this.lblBaoCaoDoanhThu.Size = new System.Drawing.Size(156, 23);
            this.lblBaoCaoDoanhThu.TabIndex = 10;
            this.lblBaoCaoDoanhThu.Text = "Báo cáo doanh thu";
            // 
            // lblBaoCaoChiPhi
            // 
            this.lblBaoCaoChiPhi.AutoSize = true;
            this.lblBaoCaoChiPhi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaoCaoChiPhi.Location = new System.Drawing.Point(28, 444);
            this.lblBaoCaoChiPhi.Name = "lblBaoCaoChiPhi";
            this.lblBaoCaoChiPhi.Size = new System.Drawing.Size(127, 23);
            this.lblBaoCaoChiPhi.TabIndex = 12;
            this.lblBaoCaoChiPhi.Text = "Báo cáo chi phí";
            // 
            // dgvChiPhi
            // 
            this.dgvChiPhi.AllowUserToAddRows = false;
            this.dgvChiPhi.AllowUserToDeleteRows = false;
            this.dgvChiPhi.AllowUserToResizeColumns = false;
            this.dgvChiPhi.AllowUserToResizeRows = false;
            this.dgvChiPhi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiPhi.Location = new System.Drawing.Point(31, 476);
            this.dgvChiPhi.Name = "dgvChiPhi";
            this.dgvChiPhi.ReadOnly = true;
            this.dgvChiPhi.RowHeadersWidth = 51;
            this.dgvChiPhi.RowTemplate.Height = 24;
            this.dgvChiPhi.Size = new System.Drawing.Size(694, 190);
            this.dgvChiPhi.TabIndex = 11;
            // 
            // tblLayoutSoGio
            // 
            this.tblLayoutSoGio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(147)))), ((int)(((byte)(251)))));
            this.tblLayoutSoGio.ColumnCount = 1;
            this.tblLayoutSoGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutSoGio.Controls.Add(this.lblSoGio2, 0, 1);
            this.tblLayoutSoGio.Controls.Add(this.lblSoGio1, 0, 0);
            this.tblLayoutSoGio.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.tblLayoutSoGio.Location = new System.Drawing.Point(621, 8);
            this.tblLayoutSoGio.Name = "tblLayoutSoGio";
            this.tblLayoutSoGio.RowCount = 2;
            this.tblLayoutSoGio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutSoGio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tblLayoutSoGio.Size = new System.Drawing.Size(220, 121);
            this.tblLayoutSoGio.TabIndex = 14;
            // 
            // lblSoGio2
            // 
            this.lblSoGio2.AutoSize = true;
            this.lblSoGio2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoGio2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoGio2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblSoGio2.Location = new System.Drawing.Point(3, 69);
            this.lblSoGio2.Name = "lblSoGio2";
            this.lblSoGio2.Size = new System.Drawing.Size(214, 52);
            this.lblSoGio2.TabIndex = 2;
            this.lblSoGio2.Text = "Tổng Giờ sử dụng";
            this.lblSoGio2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblSoGio1
            // 
            this.lblSoGio1.AutoSize = true;
            this.lblSoGio1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoGio1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoGio1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblSoGio1.Location = new System.Drawing.Point(0, 0);
            this.lblSoGio1.Margin = new System.Windows.Forms.Padding(0);
            this.lblSoGio1.Name = "lblSoGio1";
            this.lblSoGio1.Padding = new System.Windows.Forms.Padding(15, 10, 10, 0);
            this.lblSoGio1.Size = new System.Drawing.Size(220, 69);
            this.lblSoGio1.TabIndex = 2;
            this.lblSoGio1.Text = "1,234";
            this.lblSoGio1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // tblLayoutPhongChoi
            // 
            this.tblLayoutPhongChoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(126)))), ((int)(((byte)(234)))));
            this.tblLayoutPhongChoi.ColumnCount = 1;
            this.tblLayoutPhongChoi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutPhongChoi.Controls.Add(this.lblPhongChoi2, 0, 1);
            this.tblLayoutPhongChoi.Controls.Add(this.lblPhongChoi1, 0, 0);
            this.tblLayoutPhongChoi.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.tblLayoutPhongChoi.Location = new System.Drawing.Point(903, 8);
            this.tblLayoutPhongChoi.Name = "tblLayoutPhongChoi";
            this.tblLayoutPhongChoi.RowCount = 2;
            this.tblLayoutPhongChoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutPhongChoi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tblLayoutPhongChoi.Size = new System.Drawing.Size(220, 121);
            this.tblLayoutPhongChoi.TabIndex = 15;
            // 
            // lblPhongChoi2
            // 
            this.lblPhongChoi2.AutoSize = true;
            this.lblPhongChoi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPhongChoi2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhongChoi2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPhongChoi2.Location = new System.Drawing.Point(3, 69);
            this.lblPhongChoi2.Name = "lblPhongChoi2";
            this.lblPhongChoi2.Size = new System.Drawing.Size(214, 52);
            this.lblPhongChoi2.TabIndex = 2;
            this.lblPhongChoi2.Text = "Phòng Chơi được sử dụng nhiều nhất";
            this.lblPhongChoi2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblPhongChoi1
            // 
            this.lblPhongChoi1.AutoSize = true;
            this.lblPhongChoi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPhongChoi1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhongChoi1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPhongChoi1.Location = new System.Drawing.Point(0, 0);
            this.lblPhongChoi1.Margin = new System.Windows.Forms.Padding(0);
            this.lblPhongChoi1.Name = "lblPhongChoi1";
            this.lblPhongChoi1.Padding = new System.Windows.Forms.Padding(15, 10, 10, 0);
            this.lblPhongChoi1.Size = new System.Drawing.Size(220, 69);
            this.lblPhongChoi1.TabIndex = 2;
            this.lblPhongChoi1.Text = "Phòng";
            this.lblPhongChoi1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // tblLayoutChiPhi
            // 
            this.tblLayoutChiPhi.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.tblLayoutChiPhi.ColumnCount = 1;
            this.tblLayoutChiPhi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutChiPhi.Controls.Add(this.lblChiPhi2, 0, 1);
            this.tblLayoutChiPhi.Controls.Add(this.lblChiPhi1, 0, 0);
            this.tblLayoutChiPhi.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.tblLayoutChiPhi.Location = new System.Drawing.Point(326, 8);
            this.tblLayoutChiPhi.Name = "tblLayoutChiPhi";
            this.tblLayoutChiPhi.RowCount = 2;
            this.tblLayoutChiPhi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutChiPhi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tblLayoutChiPhi.Size = new System.Drawing.Size(240, 121);
            this.tblLayoutChiPhi.TabIndex = 15;
            // 
            // lblChiPhi2
            // 
            this.lblChiPhi2.AutoSize = true;
            this.lblChiPhi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiPhi2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiPhi2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblChiPhi2.Location = new System.Drawing.Point(3, 69);
            this.lblChiPhi2.Name = "lblChiPhi2";
            this.lblChiPhi2.Size = new System.Drawing.Size(234, 52);
            this.lblChiPhi2.TabIndex = 2;
            this.lblChiPhi2.Text = "Tổng Chi phí";
            this.lblChiPhi2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblChiPhi1
            // 
            this.lblChiPhi1.AutoSize = true;
            this.lblChiPhi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChiPhi1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiPhi1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblChiPhi1.Location = new System.Drawing.Point(0, 0);
            this.lblChiPhi1.Margin = new System.Windows.Forms.Padding(0);
            this.lblChiPhi1.Name = "lblChiPhi1";
            this.lblChiPhi1.Padding = new System.Windows.Forms.Padding(15, 10, 10, 0);
            this.lblChiPhi1.Size = new System.Drawing.Size(240, 69);
            this.lblChiPhi1.TabIndex = 2;
            this.lblChiPhi1.Text = "800,000đ";
            this.lblChiPhi1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // tblLayoutDoanhThu
            // 
            this.tblLayoutDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(172)))), ((int)(((byte)(154)))));
            this.tblLayoutDoanhThu.ColumnCount = 1;
            this.tblLayoutDoanhThu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutDoanhThu.Controls.Add(this.lblDoanhThu2, 0, 1);
            this.tblLayoutDoanhThu.Controls.Add(this.lblDoanhThu1, 0, 0);
            this.tblLayoutDoanhThu.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.tblLayoutDoanhThu.Location = new System.Drawing.Point(31, 8);
            this.tblLayoutDoanhThu.Name = "tblLayoutDoanhThu";
            this.tblLayoutDoanhThu.RowCount = 2;
            this.tblLayoutDoanhThu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLayoutDoanhThu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tblLayoutDoanhThu.Size = new System.Drawing.Size(240, 121);
            this.tblLayoutDoanhThu.TabIndex = 16;
            // 
            // lblDoanhThu2
            // 
            this.lblDoanhThu2.AutoSize = true;
            this.lblDoanhThu2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDoanhThu2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThu2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDoanhThu2.Location = new System.Drawing.Point(3, 69);
            this.lblDoanhThu2.Name = "lblDoanhThu2";
            this.lblDoanhThu2.Size = new System.Drawing.Size(234, 52);
            this.lblDoanhThu2.TabIndex = 2;
            this.lblDoanhThu2.Text = "Tổng Doanh Thu";
            this.lblDoanhThu2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblDoanhThu1
            // 
            this.lblDoanhThu1.AutoSize = true;
            this.lblDoanhThu1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDoanhThu1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThu1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDoanhThu1.Location = new System.Drawing.Point(0, 0);
            this.lblDoanhThu1.Margin = new System.Windows.Forms.Padding(0);
            this.lblDoanhThu1.Name = "lblDoanhThu1";
            this.lblDoanhThu1.Padding = new System.Windows.Forms.Padding(15, 10, 10, 0);
            this.lblDoanhThu1.Size = new System.Drawing.Size(240, 69);
            this.lblDoanhThu1.TabIndex = 2;
            this.lblDoanhThu1.Text = "12,450,000.0₫";
            this.lblDoanhThu1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhan.Location = new System.Drawing.Point(877, 439);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(168, 59);
            this.btnXacNhan.TabIndex = 17;
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // btnXuatBaoCao
            // 
            this.btnXuatBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(250)))));
            this.btnXuatBaoCao.Enabled = false;
            this.btnXuatBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatBaoCao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatBaoCao.Location = new System.Drawing.Point(877, 540);
            this.btnXuatBaoCao.Name = "btnXuatBaoCao";
            this.btnXuatBaoCao.Size = new System.Drawing.Size(168, 59);
            this.btnXuatBaoCao.TabIndex = 18;
            this.btnXuatBaoCao.Text = "Xuất báo cáo";
            this.btnXuatBaoCao.UseVisualStyleBackColor = false;
            this.btnXuatBaoCao.Click += new System.EventHandler(this.btnXuatBaoCao_Click);
            // 
            // frmBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1157, 685);
            this.Controls.Add(this.btnXuatBaoCao);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.tblLayoutDoanhThu);
            this.Controls.Add(this.tblLayoutChiPhi);
            this.Controls.Add(this.tblLayoutPhongChoi);
            this.Controls.Add(this.tblLayoutSoGio);
            this.Controls.Add(this.lblBaoCaoChiPhi);
            this.Controls.Add(this.dgvChiPhi);
            this.Controls.Add(this.lblBaoCaoDoanhThu);
            this.Controls.Add(this.maskNgayKetThuc);
            this.Controls.Add(this.lblNgayKetThuc);
            this.Controls.Add(this.maskNgayBatDau);
            this.Controls.Add(this.lblNgayBatDau);
            this.Controls.Add(this.dgvDoanhThu);
            this.Name = "frmBaoCao";
            this.Text = "frmBaoCao";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiPhi)).EndInit();
            this.tblLayoutSoGio.ResumeLayout(false);
            this.tblLayoutSoGio.PerformLayout();
            this.tblLayoutPhongChoi.ResumeLayout(false);
            this.tblLayoutPhongChoi.PerformLayout();
            this.tblLayoutChiPhi.ResumeLayout(false);
            this.tblLayoutChiPhi.PerformLayout();
            this.tblLayoutDoanhThu.ResumeLayout(false);
            this.tblLayoutDoanhThu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.MaskedTextBox maskNgayKetThuc;
        private System.Windows.Forms.Label lblNgayKetThuc;
        private System.Windows.Forms.MaskedTextBox maskNgayBatDau;
        private System.Windows.Forms.Label lblNgayBatDau;
        private System.Windows.Forms.Label lblBaoCaoDoanhThu;
        private System.Windows.Forms.Label lblBaoCaoChiPhi;
        private System.Windows.Forms.DataGridView dgvChiPhi;
        private System.Windows.Forms.TableLayoutPanel tblLayoutSoGio;
        private System.Windows.Forms.Label lblSoGio1;
        private System.Windows.Forms.Label lblSoGio2;
        private System.Windows.Forms.TableLayoutPanel tblLayoutPhongChoi;
        private System.Windows.Forms.Label lblPhongChoi2;
        private System.Windows.Forms.Label lblPhongChoi1;
        private System.Windows.Forms.TableLayoutPanel tblLayoutChiPhi;
        private System.Windows.Forms.Label lblChiPhi2;
        private System.Windows.Forms.Label lblChiPhi1;
        private System.Windows.Forms.TableLayoutPanel tblLayoutDoanhThu;
        private System.Windows.Forms.Label lblDoanhThu2;
        private System.Windows.Forms.Label lblDoanhThu1;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnXuatBaoCao;
    }
}