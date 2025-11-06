namespace QuanLyCafeNew
{
    partial class UC_QuanLyNhanVien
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnThemNhanVien = new System.Windows.Forms.Button();
            this.databaseNhanVien = new System.Windows.Forms.DataGridView();
            this.colMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoHD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSua = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colResetPass = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colXoa = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblQuanLyNhanVien = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.databaseNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThemNhanVien
            // 
            this.btnThemNhanVien.BackColor = System.Drawing.Color.MediumBlue;
            this.btnThemNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnThemNhanVien.Location = new System.Drawing.Point(1117, 52);
            this.btnThemNhanVien.Name = "btnThemNhanVien";
            this.btnThemNhanVien.Size = new System.Drawing.Size(231, 46);
            this.btnThemNhanVien.TabIndex = 8;
            this.btnThemNhanVien.Text = "+ Thêm nhân viên";
            this.btnThemNhanVien.UseVisualStyleBackColor = false;
            this.btnThemNhanVien.Click += new System.EventHandler(this.btnThemNhanVien_Click);
            // 
            // databaseNhanVien
            // 
            this.databaseNhanVien.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.databaseNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.databaseNhanVien.ColumnHeadersHeight = 29;
            this.databaseNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.databaseNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaNV,
            this.colTenNV,
            this.colDiaChi,
            this.colSDT,
            this.colChucVu,
            this.colGioLam,
            this.colSoHD,
            this.colTrangThai,
            this.colSua,
            this.colResetPass,
            this.colXoa});
            this.databaseNhanVien.EnableHeadersVisualStyles = false;
            this.databaseNhanVien.GridColor = System.Drawing.Color.DarkGray;
            this.databaseNhanVien.Location = new System.Drawing.Point(71, 114);
            this.databaseNhanVien.MultiSelect = false;
            this.databaseNhanVien.Name = "databaseNhanVien";
            this.databaseNhanVien.RowHeadersWidth = 51;
            this.databaseNhanVien.RowTemplate.Height = 24;
            this.databaseNhanVien.Size = new System.Drawing.Size(1278, 490);
            this.databaseNhanVien.TabIndex = 7;
            this.databaseNhanVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.databaseNhanVien_CellContentClick);
            // 
            // colMaNV
            // 
            this.colMaNV.HeaderText = "MaNV";
            this.colMaNV.MinimumWidth = 6;
            this.colMaNV.Name = "colMaNV";
            this.colMaNV.Width = 60;
            // 
            // colTenNV
            // 
            this.colTenNV.HeaderText = "TênNV";
            this.colTenNV.MinimumWidth = 6;
            this.colTenNV.Name = "colTenNV";
            this.colTenNV.Width = 125;
            // 
            // colDiaChi
            // 
            this.colDiaChi.HeaderText = "Địa chỉ";
            this.colDiaChi.MinimumWidth = 6;
            this.colDiaChi.Name = "colDiaChi";
            this.colDiaChi.Width = 80;
            // 
            // colSDT
            // 
            this.colSDT.HeaderText = "Điện thoại";
            this.colSDT.MinimumWidth = 6;
            this.colSDT.Name = "colSDT";
            this.colSDT.Width = 110;
            // 
            // colChucVu
            // 
            this.colChucVu.HeaderText = "Chức vụ";
            this.colChucVu.MinimumWidth = 6;
            this.colChucVu.Name = "colChucVu";
            this.colChucVu.Width = 80;
            // 
            // colGioLam
            // 
            this.colGioLam.HeaderText = "Giờ làm";
            this.colGioLam.MinimumWidth = 6;
            this.colGioLam.Name = "colGioLam";
            this.colGioLam.Width = 125;
            // 
            // colSoHD
            // 
            this.colSoHD.HeaderText = "Số hóa đơn";
            this.colSoHD.MinimumWidth = 6;
            this.colSoHD.Name = "colSoHD";
            this.colSoHD.Width = 110;
            // 
            // colTrangThai
            // 
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Width = 125;
            // 
            // colSua
            // 
            this.colSua.HeaderText = "";
            this.colSua.MinimumWidth = 6;
            this.colSua.Name = "colSua";
            this.colSua.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colSua.Width = 30;
            // 
            // colResetPass
            // 
            this.colResetPass.HeaderText = "";
            this.colResetPass.MinimumWidth = 6;
            this.colResetPass.Name = "colResetPass";
            this.colResetPass.Width = 30;
            // 
            // colXoa
            // 
            this.colXoa.HeaderText = "";
            this.colXoa.MinimumWidth = 6;
            this.colXoa.Name = "colXoa";
            this.colXoa.Width = 30;
            // 
            // lblQuanLyNhanVien
            // 
            this.lblQuanLyNhanVien.AutoSize = true;
            this.lblQuanLyNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuanLyNhanVien.Location = new System.Drawing.Point(64, 52);
            this.lblQuanLyNhanVien.Name = "lblQuanLyNhanVien";
            this.lblQuanLyNhanVien.Size = new System.Drawing.Size(272, 36);
            this.lblQuanLyNhanVien.TabIndex = 6;
            this.lblQuanLyNhanVien.Text = "Quản lý nhân viên";
            this.lblQuanLyNhanVien.Click += new System.EventHandler(this.lblQuanLyNhanVien_Click);
            // 
            // UC_QuanLyNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnThemNhanVien);
            this.Controls.Add(this.databaseNhanVien);
            this.Controls.Add(this.lblQuanLyNhanVien);
            this.Name = "UC_QuanLyNhanVien";
            this.Size = new System.Drawing.Size(1671, 929);
            this.Load += new System.EventHandler(this.UC_QuanLyNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.databaseNhanVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThemNhanVien;
        private System.Windows.Forms.DataGridView databaseNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewButtonColumn colSua;
        private System.Windows.Forms.DataGridViewButtonColumn colResetPass;
        private System.Windows.Forms.DataGridViewButtonColumn colXoa;
        private System.Windows.Forms.Label lblQuanLyNhanVien;
    }
}
