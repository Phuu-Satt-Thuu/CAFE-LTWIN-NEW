namespace QuanLyCafeNew
{
    partial class frmAddNV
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
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTitleChucVuNV = new System.Windows.Forms.Label();
            this.txtAddSDT = new System.Windows.Forms.TextBox();
            this.lblTitleSDTNV = new System.Windows.Forms.Label();
            this.txtAddEmail = new System.Windows.Forms.TextBox();
            this.lblTitleEmailNV = new System.Windows.Forms.Label();
            this.txtAddName = new System.Windows.Forms.TextBox();
            this.lblTitleNameNV = new System.Windows.Forms.Label();
            this.lblFrmAddNhanVien = new System.Windows.Forms.Label();
            this.cbBoxChucVu = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(283, 351);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(52, 43);
            this.btnLuu.TabIndex = 46;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(217, 351);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(52, 43);
            this.btnHuy.TabIndex = 45;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTitleChucVuNV
            // 
            this.lblTitleChucVuNV.AutoSize = true;
            this.lblTitleChucVuNV.Location = new System.Drawing.Point(25, 269);
            this.lblTitleChucVuNV.Name = "lblTitleChucVuNV";
            this.lblTitleChucVuNV.Size = new System.Drawing.Size(54, 16);
            this.lblTitleChucVuNV.TabIndex = 39;
            this.lblTitleChucVuNV.Text = "Chức vụ";
            // 
            // txtAddSDT
            // 
            this.txtAddSDT.Location = new System.Drawing.Point(28, 223);
            this.txtAddSDT.Name = "txtAddSDT";
            this.txtAddSDT.Size = new System.Drawing.Size(307, 22);
            this.txtAddSDT.TabIndex = 38;
            // 
            // lblTitleSDTNV
            // 
            this.lblTitleSDTNV.AutoSize = true;
            this.lblTitleSDTNV.Location = new System.Drawing.Point(25, 204);
            this.lblTitleSDTNV.Name = "lblTitleSDTNV";
            this.lblTitleSDTNV.Size = new System.Drawing.Size(66, 16);
            this.lblTitleSDTNV.TabIndex = 37;
            this.lblTitleSDTNV.Text = "Điện thoại";
            // 
            // txtAddEmail
            // 
            this.txtAddEmail.Location = new System.Drawing.Point(28, 157);
            this.txtAddEmail.Name = "txtAddEmail";
            this.txtAddEmail.Size = new System.Drawing.Size(307, 22);
            this.txtAddEmail.TabIndex = 36;
            // 
            // lblTitleEmailNV
            // 
            this.lblTitleEmailNV.AutoSize = true;
            this.lblTitleEmailNV.Location = new System.Drawing.Point(25, 138);
            this.lblTitleEmailNV.Name = "lblTitleEmailNV";
            this.lblTitleEmailNV.Size = new System.Drawing.Size(47, 16);
            this.lblTitleEmailNV.TabIndex = 35;
            this.lblTitleEmailNV.Text = "Địa chỉ";
            // 
            // txtAddName
            // 
            this.txtAddName.Location = new System.Drawing.Point(28, 99);
            this.txtAddName.Name = "txtAddName";
            this.txtAddName.Size = new System.Drawing.Size(307, 22);
            this.txtAddName.TabIndex = 34;
            // 
            // lblTitleNameNV
            // 
            this.lblTitleNameNV.AutoSize = true;
            this.lblTitleNameNV.Location = new System.Drawing.Point(25, 80);
            this.lblTitleNameNV.Name = "lblTitleNameNV";
            this.lblTitleNameNV.Size = new System.Drawing.Size(31, 16);
            this.lblTitleNameNV.TabIndex = 33;
            this.lblTitleNameNV.Text = "Tên";
            // 
            // lblFrmAddNhanVien
            // 
            this.lblFrmAddNhanVien.AutoSize = true;
            this.lblFrmAddNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrmAddNhanVien.Location = new System.Drawing.Point(23, 26);
            this.lblFrmAddNhanVien.Name = "lblFrmAddNhanVien";
            this.lblFrmAddNhanVien.Size = new System.Drawing.Size(167, 25);
            this.lblFrmAddNhanVien.TabIndex = 32;
            this.lblFrmAddNhanVien.Text = "Thêm nhân viên";
            // 
            // cbBoxChucVu
            // 
            this.cbBoxChucVu.FormattingEnabled = true;
            this.cbBoxChucVu.Items.AddRange(new object[] {
            "Quản lý",
            "Nhân viên"});
            this.cbBoxChucVu.Location = new System.Drawing.Point(28, 288);
            this.cbBoxChucVu.Name = "cbBoxChucVu";
            this.cbBoxChucVu.Size = new System.Drawing.Size(307, 24);
            this.cbBoxChucVu.TabIndex = 47;
            // 
            // frmAddNV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 425);
            this.Controls.Add(this.cbBoxChucVu);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTitleChucVuNV);
            this.Controls.Add(this.txtAddSDT);
            this.Controls.Add(this.lblTitleSDTNV);
            this.Controls.Add(this.txtAddEmail);
            this.Controls.Add(this.lblTitleEmailNV);
            this.Controls.Add(this.txtAddName);
            this.Controls.Add(this.lblTitleNameNV);
            this.Controls.Add(this.lblFrmAddNhanVien);
            this.Name = "frmAddNV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddNV";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblTitleChucVuNV;
        private System.Windows.Forms.TextBox txtAddSDT;
        private System.Windows.Forms.Label lblTitleSDTNV;
        private System.Windows.Forms.TextBox txtAddEmail;
        private System.Windows.Forms.Label lblTitleEmailNV;
        private System.Windows.Forms.TextBox txtAddName;
        private System.Windows.Forms.Label lblTitleNameNV;
        private System.Windows.Forms.Label lblFrmAddNhanVien;
        private System.Windows.Forms.ComboBox cbBoxChucVu;
    }
}