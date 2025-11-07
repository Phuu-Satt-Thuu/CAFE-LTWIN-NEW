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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnThemNhanVien = new System.Windows.Forms.Button();
            this.databaseNhanVien = new System.Windows.Forms.DataGridView();
            this.colMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBirth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSua = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colResetPass = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colXoa = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblTimKiemNV = new System.Windows.Forms.Label();
            this.cbBoxFillNV = new System.Windows.Forms.ComboBox();
            this.lblFillNV = new System.Windows.Forms.Label();
            this.txtSearchNV = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.databaseNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThemNhanVien
            // 
            this.btnThemNhanVien.BackColor = System.Drawing.Color.DarkRed;
            this.btnThemNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnThemNhanVien.Location = new System.Drawing.Point(1534, 51);
            this.btnThemNhanVien.Name = "btnThemNhanVien";
            this.btnThemNhanVien.Size = new System.Drawing.Size(151, 46);
            this.btnThemNhanVien.TabIndex = 8;
            this.btnThemNhanVien.Text = "+";
            this.btnThemNhanVien.UseVisualStyleBackColor = false;
            this.btnThemNhanVien.Click += new System.EventHandler(this.btnThemNhanVien_Click);
            // 
            // databaseNhanVien
            // 
            this.databaseNhanVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.databaseNhanVien.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkRed;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCoral;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.databaseNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.databaseNhanVien.ColumnHeadersHeight = 29;
            this.databaseNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.databaseNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaNV,
            this.colTenNV,
            this.colBirth,
            this.colDiaChi,
            this.colSDT,
            this.colChucVu,
            this.colEmail,
            this.colLuong,
            this.colSua,
            this.colResetPass,
            this.colXoa});
            this.databaseNhanVien.EnableHeadersVisualStyles = false;
            this.databaseNhanVien.GridColor = System.Drawing.Color.DarkGray;
            this.databaseNhanVien.Location = new System.Drawing.Point(80, 116);
            this.databaseNhanVien.MultiSelect = false;
            this.databaseNhanVien.Name = "databaseNhanVien";
            this.databaseNhanVien.RowHeadersWidth = 51;
            this.databaseNhanVien.RowTemplate.Height = 24;
            this.databaseNhanVien.Size = new System.Drawing.Size(1605, 490);
            this.databaseNhanVien.TabIndex = 7;
            this.databaseNhanVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.databaseNhanVien_CellContentClick);
            // 
            // colMaNV
            // 
            this.colMaNV.HeaderText = "MÃ NV";
            this.colMaNV.MinimumWidth = 6;
            this.colMaNV.Name = "colMaNV";
            // 
            // colTenNV
            // 
            this.colTenNV.HeaderText = "TÊN NHÂN VIÊN";
            this.colTenNV.MinimumWidth = 6;
            this.colTenNV.Name = "colTenNV";
            this.colTenNV.Width = 191;
            // 
            // colBirth
            // 
            this.colBirth.HeaderText = "NGÀY SINH";
            this.colBirth.MinimumWidth = 6;
            this.colBirth.Name = "colBirth";
            this.colBirth.Width = 146;
            // 
            // colDiaChi
            // 
            this.colDiaChi.HeaderText = "ĐỊA CHỈ";
            this.colDiaChi.MinimumWidth = 6;
            this.colDiaChi.Name = "colDiaChi";
            this.colDiaChi.Width = 110;
            // 
            // colSDT
            // 
            this.colSDT.HeaderText = "SỐ ĐIỆN THOẠI";
            this.colSDT.MinimumWidth = 6;
            this.colSDT.Name = "colSDT";
            this.colSDT.Width = 185;
            // 
            // colChucVu
            // 
            this.colChucVu.HeaderText = "CHỨC VỤ";
            this.colChucVu.MinimumWidth = 6;
            this.colChucVu.Name = "colChucVu";
            this.colChucVu.Width = 128;
            // 
            // colEmail
            // 
            this.colEmail.HeaderText = "EMAIL NHÂN VIÊN";
            this.colEmail.MinimumWidth = 6;
            this.colEmail.Name = "colEmail";
            this.colEmail.Width = 208;
            // 
            // colLuong
            // 
            this.colLuong.HeaderText = "LƯƠNG";
            this.colLuong.MinimumWidth = 6;
            this.colLuong.Name = "colLuong";
            this.colLuong.Width = 108;
            // 
            // colSua
            // 
            this.colSua.HeaderText = "SỬA";
            this.colSua.MinimumWidth = 6;
            this.colSua.Name = "colSua";
            this.colSua.Text = "";
            this.colSua.Width = 56;
            // 
            // colResetPass
            // 
            this.colResetPass.HeaderText = "RESET";
            this.colResetPass.MinimumWidth = 6;
            this.colResetPass.Name = "colResetPass";
            this.colResetPass.Width = 82;
            // 
            // colXoa
            // 
            this.colXoa.HeaderText = "XÓA";
            this.colXoa.MinimumWidth = 6;
            this.colXoa.Name = "colXoa";
            this.colXoa.Width = 57;
            // 
            // lblTimKiemNV
            // 
            this.lblTimKiemNV.AutoSize = true;
            this.lblTimKiemNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiemNV.Location = new System.Drawing.Point(75, 65);
            this.lblTimKiemNV.Name = "lblTimKiemNV";
            this.lblTimKiemNV.Size = new System.Drawing.Size(127, 29);
            this.lblTimKiemNV.TabIndex = 6;
            this.lblTimKiemNV.Text = "TÌM KIẾM";
            this.lblTimKiemNV.Click += new System.EventHandler(this.lblQuanLyNhanVien_Click);
            // 
            // cbBoxFillNV
            // 
            this.cbBoxFillNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBoxFillNV.FormattingEnabled = true;
            this.cbBoxFillNV.Items.AddRange(new object[] {
            "",
            "Mã nhân viên",
            "Tên nhân viên",
            "Chức vụ"});
            this.cbBoxFillNV.Location = new System.Drawing.Point(1283, 57);
            this.cbBoxFillNV.Name = "cbBoxFillNV";
            this.cbBoxFillNV.Size = new System.Drawing.Size(210, 37);
            this.cbBoxFillNV.TabIndex = 10;
            this.cbBoxFillNV.SelectedIndexChanged += new System.EventHandler(this.cbBoxFillNV_SelectedIndexChanged);
            // 
            // lblFillNV
            // 
            this.lblFillNV.AutoSize = true;
            this.lblFillNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFillNV.Location = new System.Drawing.Point(1124, 63);
            this.lblFillNV.Name = "lblFillNV";
            this.lblFillNV.Size = new System.Drawing.Size(144, 29);
            this.lblFillNV.TabIndex = 11;
            this.lblFillNV.Text = "LỌC THEO";
            // 
            // txtSearchNV
            // 
            this.txtSearchNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchNV.Location = new System.Drawing.Point(208, 60);
            this.txtSearchNV.Name = "txtSearchNV";
            this.txtSearchNV.Size = new System.Drawing.Size(218, 34);
            this.txtSearchNV.TabIndex = 12;
            this.txtSearchNV.TextChanged += new System.EventHandler(this.txtSearchNV_TextChanged);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.DarkRed;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1594, 625);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(91, 46);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // UC_QuanLyNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtSearchNV);
            this.Controls.Add(this.lblFillNV);
            this.Controls.Add(this.cbBoxFillNV);
            this.Controls.Add(this.btnThemNhanVien);
            this.Controls.Add(this.databaseNhanVien);
            this.Controls.Add(this.lblTimKiemNV);
            this.Name = "UC_QuanLyNhanVien";
            this.Size = new System.Drawing.Size(1948, 789);
            this.Load += new System.EventHandler(this.UC_QuanLyNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.databaseNhanVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThemNhanVien;
        private System.Windows.Forms.DataGridView databaseNhanVien;
        private System.Windows.Forms.Label lblTimKiemNV;
        private System.Windows.Forms.ComboBox cbBoxFillNV;
        private System.Windows.Forms.Label lblFillNV;
        private System.Windows.Forms.TextBox txtSearchNV;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBirth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLuong;
        private System.Windows.Forms.DataGridViewButtonColumn colSua;
        private System.Windows.Forms.DataGridViewButtonColumn colResetPass;
        private System.Windows.Forms.DataGridViewButtonColumn colXoa;
    }
}
