namespace QuanLyCuaHangGameDienTu.View
{
    partial class frmThietBiMayTinh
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
            this.cbChonThietBi = new System.Windows.Forms.ComboBox();
            this.lblChonThietBi = new System.Windows.Forms.Label();
            this.BodyPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // cbChonThietBi
            // 
            this.cbChonThietBi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChonThietBi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChonThietBi.FormattingEnabled = true;
            this.cbChonThietBi.Items.AddRange(new object[] {
            "Ram",
            "Chip",
            "Dung lượng",
            "Ổ cứng",
            "Tốc độ",
            "Màn hình",
            "Cỡ màn hình",
            "Chuột",
            "Bàn phím",
            "Ổ đĩa",
            "Loa"});
            this.cbChonThietBi.Location = new System.Drawing.Point(405, 7);
            this.cbChonThietBi.Name = "cbChonThietBi";
            this.cbChonThietBi.Size = new System.Drawing.Size(208, 37);
            this.cbChonThietBi.TabIndex = 0;
            this.cbChonThietBi.SelectedIndexChanged += new System.EventHandler(this.cbChonThietBi_SelectedIndexChanged);
            // 
            // lblChonThietBi
            // 
            this.lblChonThietBi.AutoSize = true;
            this.lblChonThietBi.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChonThietBi.Location = new System.Drawing.Point(45, 10);
            this.lblChonThietBi.Name = "lblChonThietBi";
            this.lblChonThietBi.Size = new System.Drawing.Size(339, 32);
            this.lblChonThietBi.TabIndex = 1;
            this.lblChonThietBi.Text = "Hãy chọn thiết bị máy tính";
            // 
            // BodyPanel
            // 
            this.BodyPanel.Location = new System.Drawing.Point(1, 61);
            this.BodyPanel.Name = "BodyPanel";
            this.BodyPanel.Size = new System.Drawing.Size(1136, 625);
            this.BodyPanel.TabIndex = 2;
            // 
            // frmThietBiMayTinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(238)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1139, 685);
            this.Controls.Add(this.BodyPanel);
            this.Controls.Add(this.lblChonThietBi);
            this.Controls.Add(this.cbChonThietBi);
            this.Name = "frmThietBiMayTinh";
            this.Text = "frmThietBiMayTinh";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbChonThietBi;
        private System.Windows.Forms.Label lblChonThietBi;
        private System.Windows.Forms.Panel BodyPanel;
    }
}