namespace QuanLyCafeNew
{
    partial class frmEditNV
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
            this.cbBoxTrangThai = new System.Windows.Forms.ComboBox();
            this.cbBoxChucVu = new System.Windows.Forms.ComboBox();
            this.lblTitleTrangThaiNV = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.dateTimeEndNV = new System.Windows.Forms.DateTimePicker();
            this.dateTimeStartNV = new System.Windows.Forms.DateTimePicker();
            this.lblTitleEndNV = new System.Windows.Forms.Label();
            this.lblTitleStartNV = new System.Windows.Forms.Label();
            this.lblTitleChucVuNV = new System.Windows.Forms.Label();
            this.txtEditSDT = new System.Windows.Forms.TextBox();
            this.lblTitleSDTNV = new System.Windows.Forms.Label();
            this.txtEditDiaChi = new System.Windows.Forms.TextBox();
            this.lblTitleEmailNV = new System.Windows.Forms.Label();
            this.txtEditName = new System.Windows.Forms.TextBox();
            this.lblTitleNameNV = new System.Windows.Forms.Label();
            this.lblFrmEditNhanVien = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cbBoxTrangThai
            // 
            this.cbBoxTrangThai.FormattingEnabled = true;
            this.cbBoxTrangThai.Items.AddRange(new object[] {
            "Đang làm",
            "Nghỉ phép",
            "Nghỉ làm"});
            this.cbBoxTrangThai.Location = new System.Drawing.Point(214, 293);
            this.cbBoxTrangThai.Name = "cbBoxTrangThai";
            this.cbBoxTrangThai.Size = new System.Drawing.Size(121, 24);
            this.cbBoxTrangThai.TabIndex = 37;
            // 
            // cbBoxChucVu
            // 
            this.cbBoxChucVu.FormattingEnabled = true;
            this.cbBoxChucVu.Items.AddRange(new object[] {
            "Quản lý",
            "Nhân viên"});
            this.cbBoxChucVu.Location = new System.Drawing.Point(28, 293);
            this.cbBoxChucVu.Name = "cbBoxChucVu";
            this.cbBoxChucVu.Size = new System.Drawing.Size(117, 24);
            this.cbBoxChucVu.TabIndex = 36;
            // 
            // lblTitleTrangThaiNV
            // 
            this.lblTitleTrangThaiNV.AutoSize = true;
            this.lblTitleTrangThaiNV.Location = new System.Drawing.Point(214, 274);
            this.lblTitleTrangThaiNV.Name = "lblTitleTrangThaiNV";
            this.lblTitleTrangThaiNV.Size = new System.Drawing.Size(67, 16);
            this.lblTitleTrangThaiNV.TabIndex = 35;
            this.lblTitleTrangThaiNV.Text = "Trạng thái";
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(283, 397);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(52, 43);
            this.btnLuu.TabIndex = 34;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(217, 397);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(52, 43);
            this.btnHuy.TabIndex = 33;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // dateTimeEndNV
            // 
            this.dateTimeEndNV.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimeEndNV.Location = new System.Drawing.Point(217, 359);
            this.dateTimeEndNV.Name = "dateTimeEndNV";
            this.dateTimeEndNV.Size = new System.Drawing.Size(118, 22);
            this.dateTimeEndNV.TabIndex = 32;
            // 
            // dateTimeStartNV
            // 
            this.dateTimeStartNV.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimeStartNV.Location = new System.Drawing.Point(26, 359);
            this.dateTimeStartNV.Name = "dateTimeStartNV";
            this.dateTimeStartNV.Size = new System.Drawing.Size(119, 22);
            this.dateTimeStartNV.TabIndex = 31;
            this.dateTimeStartNV.Value = new System.DateTime(2025, 11, 6, 18, 56, 0, 0);
            // 
            // lblTitleEndNV
            // 
            this.lblTitleEndNV.AutoSize = true;
            this.lblTitleEndNV.Location = new System.Drawing.Point(214, 340);
            this.lblTitleEndNV.Name = "lblTitleEndNV";
            this.lblTitleEndNV.Size = new System.Drawing.Size(76, 16);
            this.lblTitleEndNV.TabIndex = 30;
            this.lblTitleEndNV.Text = "Giờ kết thúc";
            // 
            // lblTitleStartNV
            // 
            this.lblTitleStartNV.AutoSize = true;
            this.lblTitleStartNV.Location = new System.Drawing.Point(25, 340);
            this.lblTitleStartNV.Name = "lblTitleStartNV";
            this.lblTitleStartNV.Size = new System.Drawing.Size(76, 16);
            this.lblTitleStartNV.TabIndex = 29;
            this.lblTitleStartNV.Text = "Giờ bắt đầu";
            // 
            // lblTitleChucVuNV
            // 
            this.lblTitleChucVuNV.AutoSize = true;
            this.lblTitleChucVuNV.Location = new System.Drawing.Point(25, 274);
            this.lblTitleChucVuNV.Name = "lblTitleChucVuNV";
            this.lblTitleChucVuNV.Size = new System.Drawing.Size(54, 16);
            this.lblTitleChucVuNV.TabIndex = 28;
            this.lblTitleChucVuNV.Text = "Chức vụ";
            // 
            // txtEditSDT
            // 
            this.txtEditSDT.Location = new System.Drawing.Point(28, 228);
            this.txtEditSDT.Name = "txtEditSDT";
            this.txtEditSDT.Size = new System.Drawing.Size(307, 22);
            this.txtEditSDT.TabIndex = 27;
            // 
            // lblTitleSDTNV
            // 
            this.lblTitleSDTNV.AutoSize = true;
            this.lblTitleSDTNV.Location = new System.Drawing.Point(25, 209);
            this.lblTitleSDTNV.Name = "lblTitleSDTNV";
            this.lblTitleSDTNV.Size = new System.Drawing.Size(66, 16);
            this.lblTitleSDTNV.TabIndex = 26;
            this.lblTitleSDTNV.Text = "Điện thoại";
            // 
            // txtEditDiaChi
            // 
            this.txtEditDiaChi.Location = new System.Drawing.Point(28, 162);
            this.txtEditDiaChi.Name = "txtEditDiaChi";
            this.txtEditDiaChi.Size = new System.Drawing.Size(307, 22);
            this.txtEditDiaChi.TabIndex = 25;
            // 
            // lblTitleEmailNV
            // 
            this.lblTitleEmailNV.AutoSize = true;
            this.lblTitleEmailNV.Location = new System.Drawing.Point(25, 143);
            this.lblTitleEmailNV.Name = "lblTitleEmailNV";
            this.lblTitleEmailNV.Size = new System.Drawing.Size(47, 16);
            this.lblTitleEmailNV.TabIndex = 24;
            this.lblTitleEmailNV.Text = "Địa chỉ";
            // 
            // txtEditName
            // 
            this.txtEditName.Location = new System.Drawing.Point(28, 104);
            this.txtEditName.Name = "txtEditName";
            this.txtEditName.Size = new System.Drawing.Size(307, 22);
            this.txtEditName.TabIndex = 23;
            // 
            // lblTitleNameNV
            // 
            this.lblTitleNameNV.AutoSize = true;
            this.lblTitleNameNV.Location = new System.Drawing.Point(25, 85);
            this.lblTitleNameNV.Name = "lblTitleNameNV";
            this.lblTitleNameNV.Size = new System.Drawing.Size(31, 16);
            this.lblTitleNameNV.TabIndex = 22;
            this.lblTitleNameNV.Text = "Tên";
            // 
            // lblFrmEditNhanVien
            // 
            this.lblFrmEditNhanVien.AutoSize = true;
            this.lblFrmEditNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrmEditNhanVien.Location = new System.Drawing.Point(23, 31);
            this.lblFrmEditNhanVien.Name = "lblFrmEditNhanVien";
            this.lblFrmEditNhanVien.Size = new System.Drawing.Size(203, 25);
            this.lblFrmEditNhanVien.TabIndex = 21;
            this.lblFrmEditNhanVien.Text = "Thông tin nhân viên";
            // 
            // frmEditNV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 470);
            this.Controls.Add(this.cbBoxTrangThai);
            this.Controls.Add(this.cbBoxChucVu);
            this.Controls.Add(this.lblTitleTrangThaiNV);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.dateTimeEndNV);
            this.Controls.Add(this.dateTimeStartNV);
            this.Controls.Add(this.lblTitleEndNV);
            this.Controls.Add(this.lblTitleStartNV);
            this.Controls.Add(this.lblTitleChucVuNV);
            this.Controls.Add(this.txtEditSDT);
            this.Controls.Add(this.lblTitleSDTNV);
            this.Controls.Add(this.txtEditDiaChi);
            this.Controls.Add(this.lblTitleEmailNV);
            this.Controls.Add(this.txtEditName);
            this.Controls.Add(this.lblTitleNameNV);
            this.Controls.Add(this.lblFrmEditNhanVien);
            this.Name = "frmEditNV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmEditNV";
            this.Load += new System.EventHandler(this.frmEditNV_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbBoxTrangThai;
        private System.Windows.Forms.ComboBox cbBoxChucVu;
        private System.Windows.Forms.Label lblTitleTrangThaiNV;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.DateTimePicker dateTimeEndNV;
        private System.Windows.Forms.DateTimePicker dateTimeStartNV;
        private System.Windows.Forms.Label lblTitleEndNV;
        private System.Windows.Forms.Label lblTitleStartNV;
        private System.Windows.Forms.Label lblTitleChucVuNV;
        private System.Windows.Forms.TextBox txtEditSDT;
        private System.Windows.Forms.Label lblTitleSDTNV;
        private System.Windows.Forms.TextBox txtEditDiaChi;
        private System.Windows.Forms.Label lblTitleEmailNV;
        private System.Windows.Forms.TextBox txtEditName;
        private System.Windows.Forms.Label lblTitleNameNV;
        private System.Windows.Forms.Label lblFrmEditNhanVien;
    }
}