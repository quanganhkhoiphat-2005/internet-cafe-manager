namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmCaLam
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
            this.cbChonTT = new System.Windows.Forms.ComboBox();
            this.lblChonThongTin = new System.Windows.Forms.Label();
            this.BodyPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // cbChonTT
            // 
            this.cbChonTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChonTT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChonTT.FormattingEnabled = true;
            this.cbChonTT.Items.AddRange(new object[] {
            "Thông tin ca làm",
            "Chi tiết ca làm"});
            this.cbChonTT.Location = new System.Drawing.Point(304, 7);
            this.cbChonTT.Name = "cbChonTT";
            this.cbChonTT.Size = new System.Drawing.Size(255, 34);
            this.cbChonTT.TabIndex = 118;
            this.cbChonTT.SelectedIndexChanged += new System.EventHandler(this.cbChonPhong_SelectedIndexChanged);
            // 
            // lblChonThongTin
            // 
            this.lblChonThongTin.AutoSize = true;
            this.lblChonThongTin.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChonThongTin.Location = new System.Drawing.Point(45, 10);
            this.lblChonThongTin.Name = "lblChonThongTin";
            this.lblChonThongTin.Size = new System.Drawing.Size(250, 32);
            this.lblChonThongTin.TabIndex = 117;
            this.lblChonThongTin.Text = "Hãy chọn thông tin";
            // 
            // BodyPanel
            // 
            this.BodyPanel.Location = new System.Drawing.Point(3, 60);
            this.BodyPanel.Name = "BodyPanel";
            this.BodyPanel.Size = new System.Drawing.Size(1136, 625);
            this.BodyPanel.TabIndex = 119;
            // 
            // frmCaLam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.BodyPanel);
            this.Controls.Add(this.cbChonTT);
            this.Controls.Add(this.lblChonThongTin);
            this.Name = "frmCaLam";
            this.Text = "frmCaLam";
            this.Load += new System.EventHandler(this.frmCaLam_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbChonTT;
        private System.Windows.Forms.Label lblChonThongTin;
        private System.Windows.Forms.Panel BodyPanel;
    }
}