namespace QuanLyCafeNew
{
    partial class UC_QuanLySanPham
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnThemSanPham = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtSearchSP = new System.Windows.Forms.TextBox();
            this.lblFillNV = new System.Windows.Forms.Label();
            this.cbBoxFillSP = new System.Windows.Forms.ComboBox();
            this.databaseSP = new System.Windows.Forms.DataGridView();
            this.lblTimKiemNV = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.colImgSP = new System.Windows.Forms.DataGridViewImageColumn();
            this.colMaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenLoaiSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThaiSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSua = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colAn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colXoa = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.databaseSP)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThemSanPham
            // 
            this.btnThemSanPham.BackColor = System.Drawing.Color.DarkRed;
            this.btnThemSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemSanPham.ForeColor = System.Drawing.Color.White;
            this.btnThemSanPham.Location = new System.Drawing.Point(1573, 58);
            this.btnThemSanPham.Name = "btnThemSanPham";
            this.btnThemSanPham.Size = new System.Drawing.Size(167, 46);
            this.btnThemSanPham.TabIndex = 8;
            this.btnThemSanPham.Text = "+";
            this.btnThemSanPham.UseVisualStyleBackColor = false;
            this.btnThemSanPham.Click += new System.EventHandler(this.btnThemSanPham_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.DarkRed;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1649, 631);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(91, 46);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtSearchSP
            // 
            this.txtSearchSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchSP.Location = new System.Drawing.Point(199, 66);
            this.txtSearchSP.Name = "txtSearchSP";
            this.txtSearchSP.Size = new System.Drawing.Size(218, 34);
            this.txtSearchSP.TabIndex = 19;
            this.txtSearchSP.TextChanged += new System.EventHandler(this.txtSearchSP_TextChanged);
            // 
            // lblFillNV
            // 
            this.lblFillNV.AutoSize = true;
            this.lblFillNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFillNV.Location = new System.Drawing.Point(1179, 69);
            this.lblFillNV.Name = "lblFillNV";
            this.lblFillNV.Size = new System.Drawing.Size(144, 29);
            this.lblFillNV.TabIndex = 18;
            this.lblFillNV.Text = "LỌC THEO";
            // 
            // cbBoxFillSP
            // 
            this.cbBoxFillSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBoxFillSP.FormattingEnabled = true;
            this.cbBoxFillSP.Items.AddRange(new object[] {
            "",
            "Mã SP",
            "Tên sản phẩm",
            "Mã loại",
            "Loại sản phẩm",
            "Size",
            "Trạng thái"});
            this.cbBoxFillSP.Location = new System.Drawing.Point(1338, 63);
            this.cbBoxFillSP.Name = "cbBoxFillSP";
            this.cbBoxFillSP.Size = new System.Drawing.Size(210, 37);
            this.cbBoxFillSP.TabIndex = 17;
            this.cbBoxFillSP.SelectedIndexChanged += new System.EventHandler(this.cbBoxFillSP_SelectedIndexChanged);
            // 
            // databaseSP
            // 
            this.databaseSP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.databaseSP.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.DarkRed;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.MistyRose;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.databaseSP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.databaseSP.ColumnHeadersHeight = 29;
            this.databaseSP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.databaseSP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colImgSP,
            this.colMaSP,
            this.colTenSP,
            this.colMaLoai,
            this.colTenLoaiSP,
            this.colSize,
            this.colDonGia,
            this.colTonKho,
            this.colDaBan,
            this.colTrangThaiSP,
            this.colSua,
            this.colAn,
            this.colXoa});
            this.databaseSP.EnableHeadersVisualStyles = false;
            this.databaseSP.GridColor = System.Drawing.Color.DarkGray;
            this.databaseSP.Location = new System.Drawing.Point(71, 122);
            this.databaseSP.MultiSelect = false;
            this.databaseSP.Name = "databaseSP";
            this.databaseSP.RowHeadersWidth = 51;
            this.databaseSP.RowTemplate.Height = 24;
            this.databaseSP.Size = new System.Drawing.Size(1666, 489);
            this.databaseSP.TabIndex = 15;
            this.databaseSP.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.databaseSP_CellContentClick);
            // 
            // lblTimKiemNV
            // 
            this.lblTimKiemNV.AutoSize = true;
            this.lblTimKiemNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiemNV.Location = new System.Drawing.Point(66, 71);
            this.lblTimKiemNV.Name = "lblTimKiemNV";
            this.lblTimKiemNV.Size = new System.Drawing.Size(127, 29);
            this.lblTimKiemNV.TabIndex = 14;
            this.lblTimKiemNV.Text = "TÌM KIẾM";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkRed;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = global::QuanLyCafeNew.Properties.Resources.iconstack_io____Printer_Regular_;
            this.button1.Location = new System.Drawing.Point(1533, 631);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(91, 46);
            this.button1.TabIndex = 21;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // colImgSP
            // 
            this.colImgSP.HeaderText = "ẢNH";
            this.colImgSP.MinimumWidth = 6;
            this.colImgSP.Name = "colImgSP";
            this.colImgSP.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colImgSP.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colImgSP.Width = 80;
            // 
            // colMaSP
            // 
            this.colMaSP.HeaderText = "MÃ SP";
            this.colMaSP.MinimumWidth = 6;
            this.colMaSP.Name = "colMaSP";
            this.colMaSP.Width = 99;
            // 
            // colTenSP
            // 
            this.colTenSP.HeaderText = "TÊN SẢN PHẨM";
            this.colTenSP.MinimumWidth = 6;
            this.colTenSP.Name = "colTenSP";
            this.colTenSP.Width = 186;
            // 
            // colMaLoai
            // 
            this.colMaLoai.HeaderText = "MÃ LOẠI";
            this.colMaLoai.MinimumWidth = 6;
            this.colMaLoai.Name = "colMaLoai";
            this.colMaLoai.Width = 117;
            // 
            // colTenLoaiSP
            // 
            this.colTenLoaiSP.HeaderText = "LOẠI SẢN PHẨM";
            this.colTenLoaiSP.MinimumWidth = 6;
            this.colTenLoaiSP.Name = "colTenLoaiSP";
            this.colTenLoaiSP.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colTenLoaiSP.Width = 190;
            // 
            // colSize
            // 
            this.colSize.HeaderText = "SIZE";
            this.colSize.MinimumWidth = 6;
            this.colSize.Name = "colSize";
            this.colSize.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colSize.Width = 82;
            // 
            // colDonGia
            // 
            this.colDonGia.HeaderText = "ĐƠN GIÁ";
            this.colDonGia.MinimumWidth = 6;
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.Width = 121;
            // 
            // colTonKho
            // 
            this.colTonKho.HeaderText = "TỒN KHO";
            this.colTonKho.MinimumWidth = 6;
            this.colTonKho.Name = "colTonKho";
            this.colTonKho.Width = 129;
            // 
            // colDaBan
            // 
            this.colDaBan.HeaderText = "ĐÃ BÁN";
            this.colDaBan.MinimumWidth = 6;
            this.colDaBan.Name = "colDaBan";
            this.colDaBan.Width = 112;
            // 
            // colTrangThaiSP
            // 
            this.colTrangThaiSP.HeaderText = "TRẠNG THÁI";
            this.colTrangThaiSP.MinimumWidth = 6;
            this.colTrangThaiSP.Name = "colTrangThaiSP";
            this.colTrangThaiSP.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colTrangThaiSP.Width = 159;
            // 
            // colSua
            // 
            this.colSua.HeaderText = "SỬA";
            this.colSua.MinimumWidth = 6;
            this.colSua.Name = "colSua";
            this.colSua.Text = "";
            this.colSua.Width = 56;
            // 
            // colAn
            // 
            this.colAn.HeaderText = "Ẩn";
            this.colAn.MinimumWidth = 6;
            this.colAn.Name = "colAn";
            this.colAn.Width = 40;
            // 
            // colXoa
            // 
            this.colXoa.HeaderText = "XÓA";
            this.colXoa.MinimumWidth = 6;
            this.colXoa.Name = "colXoa";
            this.colXoa.Width = 57;
            // 
            // UC_QuanLySanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtSearchSP);
            this.Controls.Add(this.lblFillNV);
            this.Controls.Add(this.cbBoxFillSP);
            this.Controls.Add(this.databaseSP);
            this.Controls.Add(this.lblTimKiemNV);
            this.Controls.Add(this.btnThemSanPham);
            this.Name = "UC_QuanLySanPham";
            this.Size = new System.Drawing.Size(1851, 1303);
            this.Load += new System.EventHandler(this.UC_QuanLySanPham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.databaseSP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThemSanPham;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtSearchSP;
        private System.Windows.Forms.Label lblFillNV;
        private System.Windows.Forms.ComboBox cbBoxFillSP;
        private System.Windows.Forms.DataGridView databaseSP;
        private System.Windows.Forms.Label lblTimKiemNV;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewImageColumn colImgSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenLoaiSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTonKho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThaiSP;
        private System.Windows.Forms.DataGridViewButtonColumn colSua;
        private System.Windows.Forms.DataGridViewButtonColumn colAn;
        private System.Windows.Forms.DataGridViewButtonColumn colXoa;
    }
}
