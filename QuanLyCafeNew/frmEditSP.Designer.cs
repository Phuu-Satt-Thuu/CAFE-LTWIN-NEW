namespace QuanLyCafeNew
{
    partial class frmEditSP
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
            this.nbRicEditDaBanSP = new System.Windows.Forms.NumericUpDown();
            this.lblDaBanSP = new System.Windows.Forms.Label();
            this.cbBoxEditTrangThaiSP = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiSP = new System.Windows.Forms.Label();
            this.nbRicEditGiaSP = new System.Windows.Forms.NumericUpDown();
            this.lblTitleGia = new System.Windows.Forms.Label();
            this.cbBoxEditLoaiSP = new System.Windows.Forms.ComboBox();
            this.nbRicEditTonKho = new System.Windows.Forms.NumericUpDown();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTitleImgSP = new System.Windows.Forms.Label();
            this.lblTitleTonKhoSP = new System.Windows.Forms.Label();
            this.txtEditSize = new System.Windows.Forms.TextBox();
            this.lblTitleSizeSP = new System.Windows.Forms.Label();
            this.lblTitleLoaiSP = new System.Windows.Forms.Label();
            this.txtEditNameSP = new System.Windows.Forms.TextBox();
            this.lblTitleNameSP = new System.Windows.Forms.Label();
            this.lblFrmEditSP = new System.Windows.Forms.Label();
            this.picEditImgSP = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicEditDaBanSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicEditGiaSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicEditTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEditImgSP)).BeginInit();
            this.SuspendLayout();
            // 
            // nbRicEditDaBanSP
            // 
            this.nbRicEditDaBanSP.Location = new System.Drawing.Point(208, 222);
            this.nbRicEditDaBanSP.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nbRicEditDaBanSP.Name = "nbRicEditDaBanSP";
            this.nbRicEditDaBanSP.Size = new System.Drawing.Size(127, 22);
            this.nbRicEditDaBanSP.TabIndex = 73;
            // 
            // lblDaBanSP
            // 
            this.lblDaBanSP.AutoSize = true;
            this.lblDaBanSP.Location = new System.Drawing.Point(205, 202);
            this.lblDaBanSP.Name = "lblDaBanSP";
            this.lblDaBanSP.Size = new System.Drawing.Size(50, 16);
            this.lblDaBanSP.TabIndex = 72;
            this.lblDaBanSP.Text = "Đã bán";
            // 
            // cbBoxEditTrangThaiSP
            // 
            this.cbBoxEditTrangThaiSP.FormattingEnabled = true;
            this.cbBoxEditTrangThaiSP.Items.AddRange(new object[] {
            "Đang bán",
            "Hết hàng",
            "Ngừng bán"});
            this.cbBoxEditTrangThaiSP.Location = new System.Drawing.Point(208, 284);
            this.cbBoxEditTrangThaiSP.Name = "cbBoxEditTrangThaiSP";
            this.cbBoxEditTrangThaiSP.Size = new System.Drawing.Size(127, 24);
            this.cbBoxEditTrangThaiSP.TabIndex = 71;
            // 
            // lblTrangThaiSP
            // 
            this.lblTrangThaiSP.AutoSize = true;
            this.lblTrangThaiSP.Location = new System.Drawing.Point(205, 265);
            this.lblTrangThaiSP.Name = "lblTrangThaiSP";
            this.lblTrangThaiSP.Size = new System.Drawing.Size(67, 16);
            this.lblTrangThaiSP.TabIndex = 70;
            this.lblTrangThaiSP.Text = "Trạng thái";
            // 
            // nbRicEditGiaSP
            // 
            this.nbRicEditGiaSP.Location = new System.Drawing.Point(28, 286);
            this.nbRicEditGiaSP.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nbRicEditGiaSP.Name = "nbRicEditGiaSP";
            this.nbRicEditGiaSP.Size = new System.Drawing.Size(123, 22);
            this.nbRicEditGiaSP.TabIndex = 69;
            // 
            // lblTitleGia
            // 
            this.lblTitleGia.AutoSize = true;
            this.lblTitleGia.Location = new System.Drawing.Point(25, 266);
            this.lblTitleGia.Name = "lblTitleGia";
            this.lblTitleGia.Size = new System.Drawing.Size(28, 16);
            this.lblTitleGia.TabIndex = 68;
            this.lblTitleGia.Text = "Giá";
            // 
            // cbBoxEditLoaiSP
            // 
            this.cbBoxEditLoaiSP.FormattingEnabled = true;
            this.cbBoxEditLoaiSP.Location = new System.Drawing.Point(28, 155);
            this.cbBoxEditLoaiSP.Name = "cbBoxEditLoaiSP";
            this.cbBoxEditLoaiSP.Size = new System.Drawing.Size(150, 24);
            this.cbBoxEditLoaiSP.TabIndex = 67;
            // 
            // nbRicEditTonKho
            // 
            this.nbRicEditTonKho.Location = new System.Drawing.Point(28, 222);
            this.nbRicEditTonKho.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nbRicEditTonKho.Name = "nbRicEditTonKho";
            this.nbRicEditTonKho.Size = new System.Drawing.Size(127, 22);
            this.nbRicEditTonKho.TabIndex = 66;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(283, 399);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(52, 43);
            this.btnLuu.TabIndex = 65;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(217, 399);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(52, 43);
            this.btnHuy.TabIndex = 64;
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
            this.lblTitleImgSP.TabIndex = 63;
            this.lblTitleImgSP.Text = "Ảnh sản phẩm";
            // 
            // lblTitleTonKhoSP
            // 
            this.lblTitleTonKhoSP.AutoSize = true;
            this.lblTitleTonKhoSP.Location = new System.Drawing.Point(25, 202);
            this.lblTitleTonKhoSP.Name = "lblTitleTonKhoSP";
            this.lblTitleTonKhoSP.Size = new System.Drawing.Size(56, 16);
            this.lblTitleTonKhoSP.TabIndex = 62;
            this.lblTitleTonKhoSP.Text = "Tồn kho";
            // 
            // txtEditSize
            // 
            this.txtEditSize.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtEditSize.Location = new System.Drawing.Point(208, 155);
            this.txtEditSize.Name = "txtEditSize";
            this.txtEditSize.Size = new System.Drawing.Size(127, 22);
            this.txtEditSize.TabIndex = 61;
            // 
            // lblTitleSizeSP
            // 
            this.lblTitleSizeSP.AutoSize = true;
            this.lblTitleSizeSP.Location = new System.Drawing.Point(205, 136);
            this.lblTitleSizeSP.Name = "lblTitleSizeSP";
            this.lblTitleSizeSP.Size = new System.Drawing.Size(33, 16);
            this.lblTitleSizeSP.TabIndex = 60;
            this.lblTitleSizeSP.Text = "Size";
            // 
            // lblTitleLoaiSP
            // 
            this.lblTitleLoaiSP.AutoSize = true;
            this.lblTitleLoaiSP.Location = new System.Drawing.Point(25, 136);
            this.lblTitleLoaiSP.Name = "lblTitleLoaiSP";
            this.lblTitleLoaiSP.Size = new System.Drawing.Size(85, 16);
            this.lblTitleLoaiSP.TabIndex = 59;
            this.lblTitleLoaiSP.Text = "Loại đồ uống";
            // 
            // txtEditNameSP
            // 
            this.txtEditNameSP.Location = new System.Drawing.Point(28, 97);
            this.txtEditNameSP.Name = "txtEditNameSP";
            this.txtEditNameSP.Size = new System.Drawing.Size(307, 22);
            this.txtEditNameSP.TabIndex = 58;
            // 
            // lblTitleNameSP
            // 
            this.lblTitleNameSP.AutoSize = true;
            this.lblTitleNameSP.Location = new System.Drawing.Point(25, 78);
            this.lblTitleNameSP.Name = "lblTitleNameSP";
            this.lblTitleNameSP.Size = new System.Drawing.Size(52, 16);
            this.lblTitleNameSP.TabIndex = 57;
            this.lblTitleNameSP.Text = "Tên SP";
            // 
            // lblFrmEditSP
            // 
            this.lblFrmEditSP.AutoSize = true;
            this.lblFrmEditSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrmEditSP.Location = new System.Drawing.Point(23, 28);
            this.lblFrmEditSP.Name = "lblFrmEditSP";
            this.lblFrmEditSP.Size = new System.Drawing.Size(203, 25);
            this.lblFrmEditSP.TabIndex = 56;
            this.lblFrmEditSP.Text = "Thông tin sản phẩm";
            // 
            // picEditImgSP
            // 
            this.picEditImgSP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.picEditImgSP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picEditImgSP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picEditImgSP.Location = new System.Drawing.Point(28, 351);
            this.picEditImgSP.Name = "picEditImgSP";
            this.picEditImgSP.Size = new System.Drawing.Size(307, 25);
            this.picEditImgSP.TabIndex = 74;
            this.picEditImgSP.TabStop = false;
            this.picEditImgSP.Click += new System.EventHandler(this.picEditImgSP_Click);
            // 
            // frmEditSP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(365, 470);
            this.Controls.Add(this.picEditImgSP);
            this.Controls.Add(this.nbRicEditDaBanSP);
            this.Controls.Add(this.lblDaBanSP);
            this.Controls.Add(this.cbBoxEditTrangThaiSP);
            this.Controls.Add(this.lblTrangThaiSP);
            this.Controls.Add(this.nbRicEditGiaSP);
            this.Controls.Add(this.lblTitleGia);
            this.Controls.Add(this.cbBoxEditLoaiSP);
            this.Controls.Add(this.nbRicEditTonKho);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTitleImgSP);
            this.Controls.Add(this.lblTitleTonKhoSP);
            this.Controls.Add(this.txtEditSize);
            this.Controls.Add(this.lblTitleSizeSP);
            this.Controls.Add(this.lblTitleLoaiSP);
            this.Controls.Add(this.txtEditNameSP);
            this.Controls.Add(this.lblTitleNameSP);
            this.Controls.Add(this.lblFrmEditSP);
            this.Name = "frmEditSP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmEditSP";
            this.Load += new System.EventHandler(this.frmEditSP_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nbRicEditDaBanSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicEditGiaSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicEditTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEditImgSP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picEditImgSP;
        private System.Windows.Forms.NumericUpDown nbRicEditDaBanSP;
        private System.Windows.Forms.Label lblDaBanSP;
        private System.Windows.Forms.ComboBox cbBoxEditTrangThaiSP;
        private System.Windows.Forms.Label lblTrangThaiSP;
        private System.Windows.Forms.NumericUpDown nbRicEditGiaSP;
        private System.Windows.Forms.Label lblTitleGia;
        private System.Windows.Forms.ComboBox cbBoxEditLoaiSP;
        private System.Windows.Forms.NumericUpDown nbRicEditTonKho;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblTitleImgSP;
        private System.Windows.Forms.Label lblTitleTonKhoSP;
        private System.Windows.Forms.TextBox txtEditSize;
        private System.Windows.Forms.Label lblTitleSizeSP;
        private System.Windows.Forms.Label lblTitleLoaiSP;
        private System.Windows.Forms.TextBox txtEditNameSP;
        private System.Windows.Forms.Label lblTitleNameSP;
        private System.Windows.Forms.Label lblFrmEditSP;
    }
}