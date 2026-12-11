namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmMayTrong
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
            this.dgvMayTrong = new System.Windows.Forms.DataGridView();
            this.lblChonPhong = new System.Windows.Forms.Label();
            this.cbChonPhong = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMayTrong)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMayTrong
            // 
            this.dgvMayTrong.AllowUserToAddRows = false;
            this.dgvMayTrong.AllowUserToDeleteRows = false;
            this.dgvMayTrong.AllowUserToResizeColumns = false;
            this.dgvMayTrong.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMayTrong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMayTrong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMayTrong.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMayTrong.Location = new System.Drawing.Point(12, 74);
            this.dgvMayTrong.Name = "dgvMayTrong";
            this.dgvMayTrong.ReadOnly = true;
            this.dgvMayTrong.RowHeadersWidth = 51;
            this.dgvMayTrong.RowTemplate.Height = 24;
            this.dgvMayTrong.Size = new System.Drawing.Size(1106, 577);
            this.dgvMayTrong.TabIndex = 114;
            // 
            // lblChonPhong
            // 
            this.lblChonPhong.AutoSize = true;
            this.lblChonPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChonPhong.Location = new System.Drawing.Point(45, 10);
            this.lblChonPhong.Name = "lblChonPhong";
            this.lblChonPhong.Size = new System.Drawing.Size(220, 32);
            this.lblChonPhong.TabIndex = 115;
            this.lblChonPhong.Text = "Hãy chọn phòng";
            // 
            // cbChonPhong
            // 
            this.cbChonPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChonPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChonPhong.FormattingEnabled = true;
            this.cbChonPhong.Location = new System.Drawing.Point(281, 7);
            this.cbChonPhong.Name = "cbChonPhong";
            this.cbChonPhong.Size = new System.Drawing.Size(255, 34);
            this.cbChonPhong.TabIndex = 116;
            this.cbChonPhong.SelectedIndexChanged += new System.EventHandler(this.cbChonPhong_SelectedValueChanged);
            // 
            // frmMayTrong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.cbChonPhong);
            this.Controls.Add(this.lblChonPhong);
            this.Controls.Add(this.dgvMayTrong);
            this.Name = "frmMayTrong";
            this.Text = "frmMayTrong";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMayTrong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMayTrong;
        private System.Windows.Forms.Label lblChonPhong;
        private System.Windows.Forms.ComboBox cbChonPhong;
    }
}