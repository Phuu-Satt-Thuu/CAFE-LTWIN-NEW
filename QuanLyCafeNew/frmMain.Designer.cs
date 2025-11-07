namespace QuanLyCafeNew
{
    partial class frmMain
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.mnuMain = new System.Windows.Forms.MenuStrip();
            this.mnuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMaGiamGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBanHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKho = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.pnlMain = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.mnuMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.DarkRed;
            this.splitContainer1.Panel1.Controls.Add(this.mnuMain);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1803, 1053);
            this.splitContainer1.SplitterDistance = 157;
            this.splitContainer1.TabIndex = 3;
            // 
            // mnuMain
            // 
            this.mnuMain.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.mnuMain.AutoSize = false;
            this.mnuMain.BackColor = System.Drawing.Color.DarkRed;
            this.mnuMain.Dock = System.Windows.Forms.DockStyle.None;
            this.mnuMain.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuMain.GripMargin = new System.Windows.Forms.Padding(0);
            this.mnuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNhanVien,
            this.mnuSanPham,
            this.mnuMaGiamGia,
            this.mnuKhachHang,
            this.mnuBanHang,
            this.mnuThongKe,
            this.mnuKho,
            this.mnuTaiKhoan});
            this.mnuMain.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.mnuMain.Location = new System.Drawing.Point(0, 0);
            this.mnuMain.Name = "mnuMain";
            this.mnuMain.Padding = new System.Windows.Forms.Padding(20, 40, 20, 40);
            this.mnuMain.Size = new System.Drawing.Size(1803, 157);
            this.mnuMain.TabIndex = 0;
            this.mnuMain.Text = "menuStrip1";
            // 
            // mnuNhanVien
            // 
            this.mnuNhanVien.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuNhanVien.ForeColor = System.Drawing.Color.White;
            this.mnuNhanVien.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuNhanVien.Name = "mnuNhanVien";
            this.mnuNhanVien.Padding = new System.Windows.Forms.Padding(0);
            this.mnuNhanVien.Size = new System.Drawing.Size(146, 97);
            this.mnuNhanVien.Text = "NHÂN VIÊN";
            this.mnuNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mnuNhanVien.Click += new System.EventHandler(this.mnuNhanVien_Click);
            // 
            // mnuSanPham
            // 
            this.mnuSanPham.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuSanPham.ForeColor = System.Drawing.Color.White;
            this.mnuSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Padding = new System.Windows.Forms.Padding(0);
            this.mnuSanPham.Size = new System.Drawing.Size(141, 97);
            this.mnuSanPham.Text = "SẢN PHẨM";
            this.mnuSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mnuSanPham.Click += new System.EventHandler(this.mnuSanPham_Click);
            // 
            // mnuMaGiamGia
            // 
            this.mnuMaGiamGia.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuMaGiamGia.ForeColor = System.Drawing.Color.White;
            this.mnuMaGiamGia.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuMaGiamGia.Name = "mnuMaGiamGia";
            this.mnuMaGiamGia.Padding = new System.Windows.Forms.Padding(0);
            this.mnuMaGiamGia.Size = new System.Drawing.Size(168, 97);
            this.mnuMaGiamGia.Text = "MÃ GIẢM GIÁ";
            this.mnuMaGiamGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mnuKhachHang
            // 
            this.mnuKhachHang.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuKhachHang.ForeColor = System.Drawing.Color.White;
            this.mnuKhachHang.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Padding = new System.Windows.Forms.Padding(0);
            this.mnuKhachHang.Size = new System.Drawing.Size(173, 97);
            this.mnuKhachHang.Text = "KHÁCH HÀNG";
            this.mnuKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mnuBanHang
            // 
            this.mnuBanHang.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuBanHang.ForeColor = System.Drawing.Color.White;
            this.mnuBanHang.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuBanHang.Name = "mnuBanHang";
            this.mnuBanHang.Padding = new System.Windows.Forms.Padding(0);
            this.mnuBanHang.Size = new System.Drawing.Size(141, 97);
            this.mnuBanHang.Text = "BÁN HÀNG";
            this.mnuBanHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuThongKe.ForeColor = System.Drawing.Color.White;
            this.mnuThongKe.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Padding = new System.Windows.Forms.Padding(0);
            this.mnuThongKe.Size = new System.Drawing.Size(133, 97);
            this.mnuThongKe.Text = "THỐNG KÊ";
            this.mnuThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mnuKho
            // 
            this.mnuKho.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuKho.ForeColor = System.Drawing.Color.White;
            this.mnuKho.Margin = new System.Windows.Forms.Padding(0, 0, 40, 0);
            this.mnuKho.Name = "mnuKho";
            this.mnuKho.Padding = new System.Windows.Forms.Padding(0);
            this.mnuKho.Size = new System.Drawing.Size(173, 97);
            this.mnuKho.Text = "QUẢN LÝ KHO";
            this.mnuKho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mnuTaiKhoan
            // 
            this.mnuTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Padding = new System.Windows.Forms.Padding(0);
            this.mnuTaiKhoan.Size = new System.Drawing.Size(143, 97);
            this.mnuTaiKhoan.Text = "TÀI KHOẢN";
            this.mnuTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.pnlMain);
            this.splitContainer2.Size = new System.Drawing.Size(1803, 892);
            this.splitContainer2.SplitterDistance = 81;
            this.splitContainer2.TabIndex = 0;
            this.splitContainer2.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.splitContainer2_SplitterMoved);
            // 
            // pnlMain
            // 
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1718, 892);
            this.pnlMain.TabIndex = 0;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1803, 1053);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.mnuMain.ResumeLayout(false);
            this.mnuMain.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuSanPham;
        private System.Windows.Forms.ToolStripMenuItem mnuMaGiamGia;
        private System.Windows.Forms.ToolStripMenuItem mnuKhachHang;
        private System.Windows.Forms.ToolStripMenuItem mnuBanHang;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuKho;
        private System.Windows.Forms.ToolStripMenuItem mnuTaiKhoan;
        private System.Windows.Forms.Panel pnlMain;
    }
}

