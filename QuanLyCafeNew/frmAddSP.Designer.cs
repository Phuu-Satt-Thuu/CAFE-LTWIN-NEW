namespace QuanLyCafeNew
{
    partial class frmAddSP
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
            this.cbBoxAddTrangThaiSP = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiSP = new System.Windows.Forms.Label();
            this.nbRicAddGiaSP = new System.Windows.Forms.NumericUpDown();
            this.lblTitleGia = new System.Windows.Forms.Label();
            this.cbBoxAddLoaiSP = new System.Windows.Forms.ComboBox();
            this.nbRicAddTonKho = new System.Windows.Forms.NumericUpDown();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTitleImgSP = new System.Windows.Forms.Label();
            this.lblTitleTonKhoSP = new System.Windows.Forms.Label();
            this.txtAddSize = new System.Windows.Forms.TextBox();
            this.lblTitleSizeSP = new System.Windows.Forms.Label();
            this.lblTitleLoaiSP = new System.Windows.Forms.Label();
            this.txtAddNameSP = new System.Windows.Forms.TextBox();
            this.lblTitleNameSP = new System.Windows.Forms.Label();
            this.lblFrmAddSP = new System.Windows.Forms.Label();
            this.picAddImgSP = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddGiaSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddImgSP)).BeginInit();
            this.SuspendLayout();
            // 
            // cbBoxAddTrangThaiSP
            // 
            this.cbBoxAddTrangThaiSP.FormattingEnabled = true;
            this.cbBoxAddTrangThaiSP.Items.AddRange(new object[] {
            "Đang bán",
            "Hết hàng",
            "Ngừng bán"});
            this.cbBoxAddTrangThaiSP.Location = new System.Drawing.Point(208, 284);
            this.cbBoxAddTrangThaiSP.Name = "cbBoxAddTrangThaiSP";
            this.cbBoxAddTrangThaiSP.Size = new System.Drawing.Size(127, 24);
            this.cbBoxAddTrangThaiSP.TabIndex = 90;
            // 
            // lblTrangThaiSP
            // 
            this.lblTrangThaiSP.AutoSize = true;
            this.lblTrangThaiSP.Location = new System.Drawing.Point(205, 265);
            this.lblTrangThaiSP.Name = "lblTrangThaiSP";
            this.lblTrangThaiSP.Size = new System.Drawing.Size(67, 16);
            this.lblTrangThaiSP.TabIndex = 89;
            this.lblTrangThaiSP.Text = "Trạng thái";
            // 
            // nbRicAddGiaSP
            // 
            this.nbRicAddGiaSP.Location = new System.Drawing.Point(28, 286);
            this.nbRicAddGiaSP.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nbRicAddGiaSP.Name = "nbRicAddGiaSP";
            this.nbRicAddGiaSP.Size = new System.Drawing.Size(123, 22);
            this.nbRicAddGiaSP.TabIndex = 88;
            // 
            // lblTitleGia
            // 
            this.lblTitleGia.AutoSize = true;
            this.lblTitleGia.Location = new System.Drawing.Point(25, 266);
            this.lblTitleGia.Name = "lblTitleGia";
            this.lblTitleGia.Size = new System.Drawing.Size(28, 16);
            this.lblTitleGia.TabIndex = 87;
            this.lblTitleGia.Text = "Giá";
            // 
            // cbBoxAddLoaiSP
            // 
            this.cbBoxAddLoaiSP.FormattingEnabled = true;
            this.cbBoxAddLoaiSP.Location = new System.Drawing.Point(28, 155);
            this.cbBoxAddLoaiSP.Name = "cbBoxAddLoaiSP";
            this.cbBoxAddLoaiSP.Size = new System.Drawing.Size(150, 24);
            this.cbBoxAddLoaiSP.TabIndex = 86;
            // 
            // nbRicAddTonKho
            // 
            this.nbRicAddTonKho.Location = new System.Drawing.Point(28, 222);
            this.nbRicAddTonKho.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nbRicAddTonKho.Name = "nbRicAddTonKho";
            this.nbRicAddTonKho.Size = new System.Drawing.Size(127, 22);
            this.nbRicAddTonKho.TabIndex = 85;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(283, 399);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(52, 43);
            this.btnLuu.TabIndex = 84;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(217, 399);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(52, 43);
            this.btnHuy.TabIndex = 83;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTitleImgSP
            // 
            this.lblTitleImgSP.AutoSize = true;
            this.lblTitleImgSP.Location = new System.Drawing.Point(25, 331);
            this.lblTitleImgSP.Name = "lblTitleImgSP";
            this.lblTitleImgSP.Size = new System.Drawing.Size(92, 16);
            this.lblTitleImgSP.TabIndex = 82;
            this.lblTitleImgSP.Text = "Ảnh sản phẩm";
            // 
            // lblTitleTonKhoSP
            // 
            this.lblTitleTonKhoSP.AutoSize = true;
            this.lblTitleTonKhoSP.Location = new System.Drawing.Point(25, 202);
            this.lblTitleTonKhoSP.Name = "lblTitleTonKhoSP";
            this.lblTitleTonKhoSP.Size = new System.Drawing.Size(56, 16);
            this.lblTitleTonKhoSP.TabIndex = 81;
            this.lblTitleTonKhoSP.Text = "Tồn kho";
            // 
            // txtAddSize
            // 
            this.txtAddSize.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAddSize.Location = new System.Drawing.Point(208, 155);
            this.txtAddSize.Name = "txtAddSize";
            this.txtAddSize.Size = new System.Drawing.Size(127, 22);
            this.txtAddSize.TabIndex = 80;
            // 
            // lblTitleSizeSP
            // 
            this.lblTitleSizeSP.AutoSize = true;
            this.lblTitleSizeSP.Location = new System.Drawing.Point(205, 136);
            this.lblTitleSizeSP.Name = "lblTitleSizeSP";
            this.lblTitleSizeSP.Size = new System.Drawing.Size(33, 16);
            this.lblTitleSizeSP.TabIndex = 79;
            this.lblTitleSizeSP.Text = "Size";
            // 
            // lblTitleLoaiSP
            // 
            this.lblTitleLoaiSP.AutoSize = true;
            this.lblTitleLoaiSP.Location = new System.Drawing.Point(25, 136);
            this.lblTitleLoaiSP.Name = "lblTitleLoaiSP";
            this.lblTitleLoaiSP.Size = new System.Drawing.Size(85, 16);
            this.lblTitleLoaiSP.TabIndex = 78;
            this.lblTitleLoaiSP.Text = "Loại đồ uống";
            // 
            // txtAddNameSP
            // 
            this.txtAddNameSP.Location = new System.Drawing.Point(28, 97);
            this.txtAddNameSP.Name = "txtAddNameSP";
            this.txtAddNameSP.Size = new System.Drawing.Size(307, 22);
            this.txtAddNameSP.TabIndex = 77;
            // 
            // lblTitleNameSP
            // 
            this.lblTitleNameSP.AutoSize = true;
            this.lblTitleNameSP.Location = new System.Drawing.Point(25, 78);
            this.lblTitleNameSP.Name = "lblTitleNameSP";
            this.lblTitleNameSP.Size = new System.Drawing.Size(52, 16);
            this.lblTitleNameSP.TabIndex = 76;
            this.lblTitleNameSP.Text = "Tên SP";
            // 
            // lblFrmAddSP
            // 
            this.lblFrmAddSP.AutoSize = true;
            this.lblFrmAddSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrmAddSP.Location = new System.Drawing.Point(23, 28);
            this.lblFrmAddSP.Name = "lblFrmAddSP";
            this.lblFrmAddSP.Size = new System.Drawing.Size(167, 25);
            this.lblFrmAddSP.TabIndex = 75;
            this.lblFrmAddSP.Text = "Thêm sản phẩm";
            // 
            // picAddImgSP
            // 
            this.picAddImgSP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.picAddImgSP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAddImgSP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picAddImgSP.Location = new System.Drawing.Point(28, 351);
            this.picAddImgSP.Name = "picAddImgSP";
            this.picAddImgSP.Size = new System.Drawing.Size(307, 25);
            this.picAddImgSP.TabIndex = 91;
            this.picAddImgSP.TabStop = false;
            this.picAddImgSP.Click += new System.EventHandler(this.picAddImgSP_Click);
            // 
            // frmAddSP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 470);
            this.Controls.Add(this.picAddImgSP);
            this.Controls.Add(this.cbBoxAddTrangThaiSP);
            this.Controls.Add(this.lblTrangThaiSP);
            this.Controls.Add(this.nbRicAddGiaSP);
            this.Controls.Add(this.lblTitleGia);
            this.Controls.Add(this.cbBoxAddLoaiSP);
            this.Controls.Add(this.nbRicAddTonKho);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTitleImgSP);
            this.Controls.Add(this.lblTitleTonKhoSP);
            this.Controls.Add(this.txtAddSize);
            this.Controls.Add(this.lblTitleSizeSP);
            this.Controls.Add(this.lblTitleLoaiSP);
            this.Controls.Add(this.txtAddNameSP);
            this.Controls.Add(this.lblTitleNameSP);
            this.Controls.Add(this.lblFrmAddSP);
            this.Name = "frmAddSP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddSP";
            this.Load += new System.EventHandler(this.frmAddSP_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddGiaSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddImgSP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picAddImgSP;
        private System.Windows.Forms.ComboBox cbBoxAddTrangThaiSP;
        private System.Windows.Forms.Label lblTrangThaiSP;
        private System.Windows.Forms.NumericUpDown nbRicAddGiaSP;
        private System.Windows.Forms.Label lblTitleGia;
        private System.Windows.Forms.ComboBox cbBoxAddLoaiSP;
        private System.Windows.Forms.NumericUpDown nbRicAddTonKho;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblTitleImgSP;
        private System.Windows.Forms.Label lblTitleTonKhoSP;
        private System.Windows.Forms.TextBox txtAddSize;
        private System.Windows.Forms.Label lblTitleSizeSP;
        private System.Windows.Forms.Label lblTitleLoaiSP;
        private System.Windows.Forms.TextBox txtAddNameSP;
        private System.Windows.Forms.Label lblTitleNameSP;
        private System.Windows.Forms.Label lblFrmAddSP;
    }
}