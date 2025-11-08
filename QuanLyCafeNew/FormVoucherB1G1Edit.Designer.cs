namespace QuanLyCafeNew
{
	partial class FormVoucherB1G1Edit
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
			this.dtpNgayHetHan = new System.Windows.Forms.DateTimePicker();
			this.dtpNgayBatDau = new System.Windows.Forms.DateTimePicker();
			this.btnChonTang = new System.Windows.Forms.Button();
			this.btnChonMua = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnOK = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.dgvSanPham = new System.Windows.Forms.DataGridView();
			this.label3 = new System.Windows.Forms.Label();
			this.cboLoaiSanPhamMua = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtTenMaGiamGia = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.txtMaGiamGia = new System.Windows.Forms.TextBox();
			this.txtSpTang = new System.Windows.Forms.TextBox();
			this.txtSpMua = new System.Windows.Forms.TextBox();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
			this.SuspendLayout();
			// 
			// dtpNgayHetHan
			// 
			this.dtpNgayHetHan.Location = new System.Drawing.Point(557, 117);
			this.dtpNgayHetHan.Name = "dtpNgayHetHan";
			this.dtpNgayHetHan.Size = new System.Drawing.Size(173, 20);
			this.dtpNgayHetHan.TabIndex = 29;
			this.dtpNgayHetHan.ValueChanged += new System.EventHandler(this.dtpNgayHetHan_ValueChanged);
			// 
			// dtpNgayBatDau
			// 
			this.dtpNgayBatDau.Location = new System.Drawing.Point(558, 78);
			this.dtpNgayBatDau.Name = "dtpNgayBatDau";
			this.dtpNgayBatDau.Size = new System.Drawing.Size(172, 20);
			this.dtpNgayBatDau.TabIndex = 28;
			this.dtpNgayBatDau.ValueChanged += new System.EventHandler(this.dtpNgayBatDau_ValueChanged);
			// 
			// btnChonTang
			// 
			this.btnChonTang.BackColor = System.Drawing.Color.Maroon;
			this.btnChonTang.ForeColor = System.Drawing.Color.White;
			this.btnChonTang.Location = new System.Drawing.Point(558, 284);
			this.btnChonTang.Name = "btnChonTang";
			this.btnChonTang.Size = new System.Drawing.Size(140, 34);
			this.btnChonTang.TabIndex = 27;
			this.btnChonTang.Text = "Chọn sản phẩm tặng";
			this.btnChonTang.UseVisualStyleBackColor = false;
			this.btnChonTang.Click += new System.EventHandler(this.btnChonTang_Click);
			// 
			// btnChonMua
			// 
			this.btnChonMua.BackColor = System.Drawing.Color.Maroon;
			this.btnChonMua.ForeColor = System.Drawing.Color.White;
			this.btnChonMua.Location = new System.Drawing.Point(558, 233);
			this.btnChonMua.Name = "btnChonMua";
			this.btnChonMua.Size = new System.Drawing.Size(140, 34);
			this.btnChonMua.TabIndex = 26;
			this.btnChonMua.Text = "Chọn sản phẩm mua";
			this.btnChonMua.UseVisualStyleBackColor = false;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.Silver;
			this.panel1.Controls.Add(this.btnCancel);
			this.panel1.Controls.Add(this.btnOK);
			this.panel1.Location = new System.Drawing.Point(-2, 400);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(807, 53);
			this.panel1.TabIndex = 25;
			// 
			// btnCancel
			// 
			this.btnCancel.BackColor = System.Drawing.Color.Maroon;
			this.btnCancel.ForeColor = System.Drawing.Color.White;
			this.btnCancel.Location = new System.Drawing.Point(657, 0);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(75, 53);
			this.btnCancel.TabIndex = 1;
			this.btnCancel.Text = "hủy";
			this.btnCancel.UseVisualStyleBackColor = false;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
			// 
			// btnOK
			// 
			this.btnOK.BackColor = System.Drawing.Color.Maroon;
			this.btnOK.ForeColor = System.Drawing.Color.White;
			this.btnOK.Location = new System.Drawing.Point(576, 0);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(75, 53);
			this.btnOK.TabIndex = 0;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = false;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(457, 120);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(94, 13);
			this.label5.TabIndex = 24;
			this.label5.Text = "NGÀY KẾT THÚC";
			this.label5.Click += new System.EventHandler(this.label5_Click);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(464, 82);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(87, 13);
			this.label4.TabIndex = 23;
			this.label4.Text = "NGÀY BẮT ĐẦU";
			this.label4.Click += new System.EventHandler(this.label4_Click);
			// 
			// dgvSanPham
			// 
			this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvSanPham.Location = new System.Drawing.Point(119, 218);
			this.dgvSanPham.Name = "dgvSanPham";
			this.dgvSanPham.Size = new System.Drawing.Size(282, 150);
			this.dgvSanPham.TabIndex = 22;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(133, 157);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(90, 13);
			this.label3.TabIndex = 21;
			this.label3.Text = "LOẠI SẢN PHẨM";
			// 
			// cboLoaiSanPhamMua
			// 
			this.cboLoaiSanPhamMua.FormattingEnabled = true;
			this.cboLoaiSanPhamMua.Location = new System.Drawing.Point(229, 154);
			this.cboLoaiSanPhamMua.Name = "cboLoaiSanPhamMua";
			this.cboLoaiSanPhamMua.Size = new System.Drawing.Size(172, 21);
			this.cboLoaiSanPhamMua.TabIndex = 20;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(124, 117);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(99, 13);
			this.label2.TabIndex = 19;
			this.label2.Text = "TÊN MÃ GIẢM GIÁ";
			// 
			// txtTenMaGiamGia
			// 
			this.txtTenMaGiamGia.Location = new System.Drawing.Point(229, 114);
			this.txtTenMaGiamGia.Name = "txtTenMaGiamGia";
			this.txtTenMaGiamGia.Size = new System.Drawing.Size(172, 20);
			this.txtTenMaGiamGia.TabIndex = 18;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(149, 78);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(74, 13);
			this.label1.TabIndex = 17;
			this.label1.Text = "MÃ GIẢM GIÁ";
			// 
			// txtMaGiamGia
			// 
			this.txtMaGiamGia.Location = new System.Drawing.Point(229, 75);
			this.txtMaGiamGia.Name = "txtMaGiamGia";
			this.txtMaGiamGia.Size = new System.Drawing.Size(172, 20);
			this.txtMaGiamGia.TabIndex = 16;
			// 
			// txtSpTang
			// 
			this.txtSpTang.Location = new System.Drawing.Point(422, 292);
			this.txtSpTang.Name = "txtSpTang";
			this.txtSpTang.ReadOnly = true;
			this.txtSpTang.Size = new System.Drawing.Size(130, 20);
			this.txtSpTang.TabIndex = 30;
			// 
			// txtSpMua
			// 
			this.txtSpMua.Location = new System.Drawing.Point(422, 241);
			this.txtSpMua.Name = "txtSpMua";
			this.txtSpMua.ReadOnly = true;
			this.txtSpMua.Size = new System.Drawing.Size(130, 20);
			this.txtSpMua.TabIndex = 31;
			// 
			// FormVoucherB1G1Edit
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.txtSpMua);
			this.Controls.Add(this.txtSpTang);
			this.Controls.Add(this.dtpNgayHetHan);
			this.Controls.Add(this.dtpNgayBatDau);
			this.Controls.Add(this.btnChonTang);
			this.Controls.Add(this.btnChonMua);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.dgvSanPham);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.cboLoaiSanPhamMua);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtTenMaGiamGia);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtMaGiamGia);
			this.Name = "FormVoucherB1G1Edit";
			this.Text = "FormVoucherB1G1Edit";
			this.Load += new System.EventHandler(this.FormVoucherB1G1Edit_Load);
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.DateTimePicker dtpNgayHetHan;
		private System.Windows.Forms.DateTimePicker dtpNgayBatDau;
		private System.Windows.Forms.Button btnChonTang;
		private System.Windows.Forms.Button btnChonMua;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button btnCancel;
		private System.Windows.Forms.Button btnOK;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.DataGridView dgvSanPham;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.ComboBox cboLoaiSanPhamMua;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtTenMaGiamGia;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtMaGiamGia;
		private System.Windows.Forms.TextBox txtSpTang;
		private System.Windows.Forms.TextBox txtSpMua;
	}
}