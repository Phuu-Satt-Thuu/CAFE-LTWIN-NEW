namespace QuanLyCafeNew
{
    partial class LuaChonDangNhap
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
            this.btnDangNhapQuanLy = new System.Windows.Forms.Button();
            this.btnDangNhapNhanVien = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDangNhapQuanLy
            // 
            this.btnDangNhapQuanLy.BackColor = System.Drawing.Color.Green;
            this.btnDangNhapQuanLy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDangNhapQuanLy.Location = new System.Drawing.Point(299, 201);
            this.btnDangNhapQuanLy.Name = "btnDangNhapQuanLy";
            this.btnDangNhapQuanLy.Size = new System.Drawing.Size(195, 47);
            this.btnDangNhapQuanLy.TabIndex = 0;
            this.btnDangNhapQuanLy.Text = "Đăng nhập quản lý";
            this.btnDangNhapQuanLy.UseVisualStyleBackColor = false;
            this.btnDangNhapQuanLy.Click += new System.EventHandler(this.btnDangNhapQuanLy_Click);
            // 
            // btnDangNhapNhanVien
            // 
            this.btnDangNhapNhanVien.BackColor = System.Drawing.Color.Yellow;
            this.btnDangNhapNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDangNhapNhanVien.Location = new System.Drawing.Point(299, 287);
            this.btnDangNhapNhanVien.Name = "btnDangNhapNhanVien";
            this.btnDangNhapNhanVien.Size = new System.Drawing.Size(195, 47);
            this.btnDangNhapNhanVien.TabIndex = 1;
            this.btnDangNhapNhanVien.Text = "Đăng nhập nhân viên";
            this.btnDangNhapNhanVien.UseVisualStyleBackColor = false;
            this.btnDangNhapNhanVien.Click += new System.EventHandler(this.btnDangNhapNhanVien_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Blue;
            this.btnThoat.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(691, 403);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(97, 35);
            this.btnThoat.TabIndex = 20;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QuanLyCafeNew.Properties.Resources.logocafe;
            this.pictureBox1.Location = new System.Drawing.Point(321, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // LuaChonDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QuanLyCafeNew.Properties.Resources.cafe;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnDangNhapNhanVien);
            this.Controls.Add(this.btnDangNhapQuanLy);
            this.Name = "LuaChonDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LuaChonDangNhap";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDangNhapQuanLy;
        private System.Windows.Forms.Button btnDangNhapNhanVien;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}