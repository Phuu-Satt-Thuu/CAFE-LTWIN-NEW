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
            this.components = new System.ComponentModel.Container();
            this.cbBoxChucVu = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTitleChucVuNV = new System.Windows.Forms.Label();
            this.txtEditSDT = new System.Windows.Forms.TextBox();
            this.lblTitleSDTNV = new System.Windows.Forms.Label();
            this.txtEditDiaChi = new System.Windows.Forms.TextBox();
            this.lblTitleEmailNV = new System.Windows.Forms.Label();
            this.txtEditName = new System.Windows.Forms.TextBox();
            this.lblTitleNameNV = new System.Windows.Forms.Label();
            this.txtEditSTK = new System.Windows.Forms.TextBox();
            this.lblTitleSTK = new System.Windows.Forms.Label();
            this.cbBoxEditNganHang = new System.Windows.Forms.ComboBox();
            this.txtEditTenTKNV = new System.Windows.Forms.TextBox();
            this.lblTitleTenTKNV = new System.Windows.Forms.Label();
            this.lblTitleNganHang = new System.Windows.Forms.Label();
            this.txtEditMKNV = new System.Windows.Forms.TextBox();
            this.lblTitleMKNV = new System.Windows.Forms.Label();
            this.txtEditLuong = new System.Windows.Forms.TextBox();
            this.txtTitleLuong = new System.Windows.Forms.Label();
            this.lblTitleBirth = new System.Windows.Forms.Label();
            this.txtEditEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblFrmEditNhanVien = new System.Windows.Forms.Label();
            this.dateTimeEditBirth = new System.Windows.Forms.DateTimePicker();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // cbBoxChucVu
            // 
            this.cbBoxChucVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBoxChucVu.FormattingEnabled = true;
            this.cbBoxChucVu.Items.AddRange(new object[] {
            "Quản lý",
            "Nhân viên"});
            this.cbBoxChucVu.Location = new System.Drawing.Point(455, 267);
            this.cbBoxChucVu.Name = "cbBoxChucVu";
            this.cbBoxChucVu.Size = new System.Drawing.Size(273, 33);
            this.cbBoxChucVu.TabIndex = 36;
            this.cbBoxChucVu.SelectedIndexChanged += new System.EventHandler(this.cbBoxChucVu_SelectedIndexChanged);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.DarkRed;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(656, 559);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(72, 62);
            this.btnLuu.TabIndex = 34;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Location = new System.Drawing.Point(573, 559);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(69, 62);
            this.btnHuy.TabIndex = 33;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTitleChucVuNV
            // 
            this.lblTitleChucVuNV.AutoSize = true;
            this.lblTitleChucVuNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleChucVuNV.Location = new System.Drawing.Point(450, 239);
            this.lblTitleChucVuNV.Name = "lblTitleChucVuNV";
            this.lblTitleChucVuNV.Size = new System.Drawing.Size(92, 25);
            this.lblTitleChucVuNV.TabIndex = 28;
            this.lblTitleChucVuNV.Text = "Chức vụ";
            this.lblTitleChucVuNV.Click += new System.EventHandler(this.lblTitleChucVuNV_Click);
            // 
            // txtEditSDT
            // 
            this.txtEditSDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditSDT.Location = new System.Drawing.Point(65, 272);
            this.txtEditSDT.Name = "txtEditSDT";
            this.txtEditSDT.Size = new System.Drawing.Size(283, 30);
            this.txtEditSDT.TabIndex = 27;
            this.txtEditSDT.TextChanged += new System.EventHandler(this.txtEditSDT_TextChanged);
            // 
            // lblTitleSDTNV
            // 
            this.lblTitleSDTNV.AutoSize = true;
            this.lblTitleSDTNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSDTNV.Location = new System.Drawing.Point(58, 244);
            this.lblTitleSDTNV.Name = "lblTitleSDTNV";
            this.lblTitleSDTNV.Size = new System.Drawing.Size(109, 25);
            this.lblTitleSDTNV.TabIndex = 26;
            this.lblTitleSDTNV.Text = "Điện thoại";
            this.lblTitleSDTNV.Click += new System.EventHandler(this.lblTitleSDTNV_Click);
            // 
            // txtEditDiaChi
            // 
            this.txtEditDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditDiaChi.Location = new System.Drawing.Point(63, 195);
            this.txtEditDiaChi.Name = "txtEditDiaChi";
            this.txtEditDiaChi.Size = new System.Drawing.Size(285, 30);
            this.txtEditDiaChi.TabIndex = 25;
            this.txtEditDiaChi.TextChanged += new System.EventHandler(this.txtEditDiaChi_TextChanged);
            // 
            // lblTitleEmailNV
            // 
            this.lblTitleEmailNV.AutoSize = true;
            this.lblTitleEmailNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleEmailNV.Location = new System.Drawing.Point(62, 167);
            this.lblTitleEmailNV.Name = "lblTitleEmailNV";
            this.lblTitleEmailNV.Size = new System.Drawing.Size(78, 25);
            this.lblTitleEmailNV.TabIndex = 24;
            this.lblTitleEmailNV.Text = "Địa chỉ";
            this.lblTitleEmailNV.Click += new System.EventHandler(this.lblTitleEmailNV_Click);
            // 
            // txtEditName
            // 
            this.txtEditName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditName.Location = new System.Drawing.Point(63, 127);
            this.txtEditName.Name = "txtEditName";
            this.txtEditName.Size = new System.Drawing.Size(285, 30);
            this.txtEditName.TabIndex = 23;
            this.txtEditName.TextChanged += new System.EventHandler(this.txtEditName_TextChanged);
            // 
            // lblTitleNameNV
            // 
            this.lblTitleNameNV.AutoSize = true;
            this.lblTitleNameNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleNameNV.Location = new System.Drawing.Point(58, 99);
            this.lblTitleNameNV.Name = "lblTitleNameNV";
            this.lblTitleNameNV.Size = new System.Drawing.Size(150, 25);
            this.lblTitleNameNV.TabIndex = 22;
            this.lblTitleNameNV.Text = "Tên nhân viên";
            this.lblTitleNameNV.Click += new System.EventHandler(this.lblTitleNameNV_Click);
            // 
            // txtEditSTK
            // 
            this.txtEditSTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditSTK.Location = new System.Drawing.Point(455, 489);
            this.txtEditSTK.Name = "txtEditSTK";
            this.txtEditSTK.Size = new System.Drawing.Size(273, 30);
            this.txtEditSTK.TabIndex = 97;
            this.txtEditSTK.TextChanged += new System.EventHandler(this.txtEditSTK_TextChanged);
            // 
            // lblTitleSTK
            // 
            this.lblTitleSTK.AutoSize = true;
            this.lblTitleSTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSTK.Location = new System.Drawing.Point(450, 461);
            this.lblTitleSTK.Name = "lblTitleSTK";
            this.lblTitleSTK.Size = new System.Drawing.Size(133, 25);
            this.lblTitleSTK.TabIndex = 96;
            this.lblTitleSTK.Text = "Số tài khoản";
            this.lblTitleSTK.Click += new System.EventHandler(this.lblTitleSTK_Click);
            // 
            // cbBoxEditNganHang
            // 
            this.cbBoxEditNganHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBoxEditNganHang.FormattingEnabled = true;
            this.cbBoxEditNganHang.Items.AddRange(new object[] {
            "Quản lý",
            "Nhân viên"});
            this.cbBoxEditNganHang.Location = new System.Drawing.Point(455, 415);
            this.cbBoxEditNganHang.Name = "cbBoxEditNganHang";
            this.cbBoxEditNganHang.Size = new System.Drawing.Size(273, 33);
            this.cbBoxEditNganHang.TabIndex = 95;
            this.cbBoxEditNganHang.SelectedIndexChanged += new System.EventHandler(this.cbBoxEditNganHang_SelectedIndexChanged);
            // 
            // txtEditTenTKNV
            // 
            this.txtEditTenTKNV.BackColor = System.Drawing.Color.Gainsboro;
            this.txtEditTenTKNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditTenTKNV.Location = new System.Drawing.Point(455, 127);
            this.txtEditTenTKNV.Name = "txtEditTenTKNV";
            this.txtEditTenTKNV.ReadOnly = true;
            this.txtEditTenTKNV.Size = new System.Drawing.Size(273, 30);
            this.txtEditTenTKNV.TabIndex = 94;
            this.txtEditTenTKNV.TextChanged += new System.EventHandler(this.txtEditTenTKNV_TextChanged);
            // 
            // lblTitleTenTKNV
            // 
            this.lblTitleTenTKNV.AutoSize = true;
            this.lblTitleTenTKNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleTenTKNV.Location = new System.Drawing.Point(450, 99);
            this.lblTitleTenTKNV.Name = "lblTitleTenTKNV";
            this.lblTitleTenTKNV.Size = new System.Drawing.Size(144, 25);
            this.lblTitleTenTKNV.TabIndex = 93;
            this.lblTitleTenTKNV.Text = "Tên tài khoản";
            this.lblTitleTenTKNV.Click += new System.EventHandler(this.lblTitleTenTKNV_Click);
            // 
            // lblTitleNganHang
            // 
            this.lblTitleNganHang.AutoSize = true;
            this.lblTitleNganHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleNganHang.Location = new System.Drawing.Point(450, 387);
            this.lblTitleNganHang.Name = "lblTitleNganHang";
            this.lblTitleNganHang.Size = new System.Drawing.Size(117, 25);
            this.lblTitleNganHang.TabIndex = 92;
            this.lblTitleNganHang.Text = "Ngân hàng";
            this.lblTitleNganHang.Click += new System.EventHandler(this.lblTitleNganHang_Click);
            // 
            // txtEditMKNV
            // 
            this.txtEditMKNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditMKNV.Location = new System.Drawing.Point(455, 199);
            this.txtEditMKNV.Name = "txtEditMKNV";
            this.txtEditMKNV.PasswordChar = '*';
            this.txtEditMKNV.Size = new System.Drawing.Size(273, 30);
            this.txtEditMKNV.TabIndex = 91;
            this.txtEditMKNV.TextChanged += new System.EventHandler(this.txtEditMKNV_TextChanged);
            // 
            // lblTitleMKNV
            // 
            this.lblTitleMKNV.AutoSize = true;
            this.lblTitleMKNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleMKNV.Location = new System.Drawing.Point(450, 171);
            this.lblTitleMKNV.Name = "lblTitleMKNV";
            this.lblTitleMKNV.Size = new System.Drawing.Size(101, 25);
            this.lblTitleMKNV.TabIndex = 90;
            this.lblTitleMKNV.Text = "Mật khẩu";
            this.lblTitleMKNV.Click += new System.EventHandler(this.lblTitleMKNV_Click);
            // 
            // txtEditLuong
            // 
            this.txtEditLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditLuong.Location = new System.Drawing.Point(455, 344);
            this.txtEditLuong.Name = "txtEditLuong";
            this.txtEditLuong.Size = new System.Drawing.Size(273, 30);
            this.txtEditLuong.TabIndex = 89;
            this.txtEditLuong.TextChanged += new System.EventHandler(this.txtEditLuong_TextChanged);
            // 
            // txtTitleLuong
            // 
            this.txtTitleLuong.AutoSize = true;
            this.txtTitleLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitleLuong.Location = new System.Drawing.Point(450, 316);
            this.txtTitleLuong.Name = "txtTitleLuong";
            this.txtTitleLuong.Size = new System.Drawing.Size(155, 25);
            this.txtTitleLuong.TabIndex = 88;
            this.txtTitleLuong.Text = "Lương theo giờ";
            this.txtTitleLuong.Click += new System.EventHandler(this.txtTitleLuong_Click);
            // 
            // lblTitleBirth
            // 
            this.lblTitleBirth.AutoSize = true;
            this.lblTitleBirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleBirth.Location = new System.Drawing.Point(62, 389);
            this.lblTitleBirth.Name = "lblTitleBirth";
            this.lblTitleBirth.Size = new System.Drawing.Size(108, 25);
            this.lblTitleBirth.TabIndex = 84;
            this.lblTitleBirth.Text = "Ngày sinh";
            this.lblTitleBirth.Click += new System.EventHandler(this.lblTitleBirth_Click);
            // 
            // txtEditEmail
            // 
            this.txtEditEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditEmail.Location = new System.Drawing.Point(66, 343);
            this.txtEditEmail.Name = "txtEditEmail";
            this.txtEditEmail.Size = new System.Drawing.Size(282, 30);
            this.txtEditEmail.TabIndex = 83;
            this.txtEditEmail.TextChanged += new System.EventHandler(this.txtEditEmail_TextChanged);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(62, 315);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(65, 25);
            this.lblEmail.TabIndex = 82;
            this.lblEmail.Text = "Email";
            this.lblEmail.Click += new System.EventHandler(this.lblEmail_Click);
            // 
            // lblFrmEditNhanVien
            // 
            this.lblFrmEditNhanVien.AutoSize = true;
            this.lblFrmEditNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrmEditNhanVien.Location = new System.Drawing.Point(57, 33);
            this.lblFrmEditNhanVien.Name = "lblFrmEditNhanVien";
            this.lblFrmEditNhanVien.Size = new System.Drawing.Size(336, 32);
            this.lblFrmEditNhanVien.TabIndex = 69;
            this.lblFrmEditNhanVien.Text = "Sửa thông tin nhân viên";
            this.lblFrmEditNhanVien.Click += new System.EventHandler(this.lblFrmEditNhanVien_Click);
            // 
            // dateTimeEditBirth
            // 
            this.dateTimeEditBirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeEditBirth.Location = new System.Drawing.Point(66, 417);
            this.dateTimeEditBirth.Name = "dateTimeEditBirth";
            this.dateTimeEditBirth.Size = new System.Drawing.Size(328, 30);
            this.dateTimeEditBirth.TabIndex = 98;
            this.dateTimeEditBirth.ValueChanged += new System.EventHandler(this.dateTimeEditBirth_ValueChanged);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(734, 206);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(18, 17);
            this.chkShowPassword.TabIndex = 99;
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmEditNV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(797, 663);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.dateTimeEditBirth);
            this.Controls.Add(this.txtEditSTK);
            this.Controls.Add(this.lblTitleSTK);
            this.Controls.Add(this.cbBoxEditNganHang);
            this.Controls.Add(this.txtEditTenTKNV);
            this.Controls.Add(this.lblTitleTenTKNV);
            this.Controls.Add(this.lblTitleNganHang);
            this.Controls.Add(this.txtEditMKNV);
            this.Controls.Add(this.lblTitleMKNV);
            this.Controls.Add(this.txtEditLuong);
            this.Controls.Add(this.txtTitleLuong);
            this.Controls.Add(this.lblTitleBirth);
            this.Controls.Add(this.txtEditEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblFrmEditNhanVien);
            this.Controls.Add(this.cbBoxChucVu);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTitleChucVuNV);
            this.Controls.Add(this.txtEditSDT);
            this.Controls.Add(this.lblTitleSDTNV);
            this.Controls.Add(this.txtEditDiaChi);
            this.Controls.Add(this.lblTitleEmailNV);
            this.Controls.Add(this.txtEditName);
            this.Controls.Add(this.lblTitleNameNV);
            this.Name = "frmEditNV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmEditNV";
            this.Load += new System.EventHandler(this.frmEditNV_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cbBoxChucVu;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblTitleChucVuNV;
        private System.Windows.Forms.TextBox txtEditSDT;
        private System.Windows.Forms.Label lblTitleSDTNV;
        private System.Windows.Forms.TextBox txtEditDiaChi;
        private System.Windows.Forms.Label lblTitleEmailNV;
        private System.Windows.Forms.TextBox txtEditName;
        private System.Windows.Forms.Label lblTitleNameNV;
        private System.Windows.Forms.TextBox txtEditSTK;
        private System.Windows.Forms.Label lblTitleSTK;
        private System.Windows.Forms.ComboBox cbBoxEditNganHang;
        private System.Windows.Forms.TextBox txtEditTenTKNV;
        private System.Windows.Forms.Label lblTitleTenTKNV;
        private System.Windows.Forms.Label lblTitleNganHang;
        private System.Windows.Forms.TextBox txtEditMKNV;
        private System.Windows.Forms.Label lblTitleMKNV;
        private System.Windows.Forms.TextBox txtEditLuong;
        private System.Windows.Forms.Label txtTitleLuong;
        private System.Windows.Forms.Label lblTitleBirth;
        private System.Windows.Forms.TextBox txtEditEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblFrmEditNhanVien;
        private System.Windows.Forms.DateTimePicker dateTimeEditBirth;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}