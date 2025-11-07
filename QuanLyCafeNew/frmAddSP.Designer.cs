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
            this.components = new System.ComponentModel.Container();
            this.cbBoxAddTrangThaiSP = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiSP = new System.Windows.Forms.Label();
            this.nbRicAddGiaSP = new System.Windows.Forms.NumericUpDown();
            this.lblTitleGia = new System.Windows.Forms.Label();
            this.cbBoxAddLoaiSP = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTitleImgSP = new System.Windows.Forms.Label();
            this.lblTitleSizeSP = new System.Windows.Forms.Label();
            this.lblTitleLoaiSP = new System.Windows.Forms.Label();
            this.txtAddNameSP = new System.Windows.Forms.TextBox();
            this.lblTitleNameSP = new System.Windows.Forms.Label();
            this.lblFrmAddSP = new System.Windows.Forms.Label();
            this.picAddImgSP = new System.Windows.Forms.PictureBox();
            this.txtAddMaSP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nbRicAddTonKho = new System.Windows.Forms.NumericUpDown();
            this.lblTitleTonKhoSP = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.checkSizeS = new System.Windows.Forms.CheckBox();
            this.checkSizeM = new System.Windows.Forms.CheckBox();
            this.checkSizeL = new System.Windows.Forms.CheckBox();
            this.lblSizeS = new System.Windows.Forms.Label();
            this.lblM = new System.Windows.Forms.Label();
            this.lblL = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddGiaSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddImgSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // cbBoxAddTrangThaiSP
            // 
            this.cbBoxAddTrangThaiSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBoxAddTrangThaiSP.FormattingEnabled = true;
            this.cbBoxAddTrangThaiSP.Items.AddRange(new object[] {
            "Đang bán",
            "Hết hàng",
            "Ngừng bán"});
            this.cbBoxAddTrangThaiSP.Location = new System.Drawing.Point(71, 441);
            this.cbBoxAddTrangThaiSP.Name = "cbBoxAddTrangThaiSP";
            this.cbBoxAddTrangThaiSP.Size = new System.Drawing.Size(254, 33);
            this.cbBoxAddTrangThaiSP.TabIndex = 90;
            this.cbBoxAddTrangThaiSP.SelectedIndexChanged += new System.EventHandler(this.cbBoxAddTrangThaiSP_SelectedIndexChanged);
            // 
            // lblTrangThaiSP
            // 
            this.lblTrangThaiSP.AutoSize = true;
            this.lblTrangThaiSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThaiSP.Location = new System.Drawing.Point(66, 413);
            this.lblTrangThaiSP.Name = "lblTrangThaiSP";
            this.lblTrangThaiSP.Size = new System.Drawing.Size(110, 25);
            this.lblTrangThaiSP.TabIndex = 89;
            this.lblTrangThaiSP.Text = "Trạng thái";
            this.lblTrangThaiSP.Click += new System.EventHandler(this.lblTrangThaiSP_Click);
            // 
            // nbRicAddGiaSP
            // 
            this.nbRicAddGiaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nbRicAddGiaSP.Location = new System.Drawing.Point(421, 361);
            this.nbRicAddGiaSP.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nbRicAddGiaSP.Name = "nbRicAddGiaSP";
            this.nbRicAddGiaSP.Size = new System.Drawing.Size(246, 30);
            this.nbRicAddGiaSP.TabIndex = 88;
            this.nbRicAddGiaSP.ValueChanged += new System.EventHandler(this.nbRicAddGiaSP_ValueChanged);
            // 
            // lblTitleGia
            // 
            this.lblTitleGia.AutoSize = true;
            this.lblTitleGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleGia.Location = new System.Drawing.Point(416, 333);
            this.lblTitleGia.Name = "lblTitleGia";
            this.lblTitleGia.Size = new System.Drawing.Size(87, 25);
            this.lblTitleGia.TabIndex = 87;
            this.lblTitleGia.Text = "Giá bán";
            this.lblTitleGia.Click += new System.EventHandler(this.lblTitleGia_Click);
            // 
            // cbBoxAddLoaiSP
            // 
            this.cbBoxAddLoaiSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbBoxAddLoaiSP.FormattingEnabled = true;
            this.cbBoxAddLoaiSP.Location = new System.Drawing.Point(69, 200);
            this.cbBoxAddLoaiSP.Name = "cbBoxAddLoaiSP";
            this.cbBoxAddLoaiSP.Size = new System.Drawing.Size(252, 33);
            this.cbBoxAddLoaiSP.TabIndex = 86;
            this.cbBoxAddLoaiSP.SelectedIndexChanged += new System.EventHandler(this.cbBoxAddLoaiSP_SelectedIndexChanged);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.DarkRed;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(598, 417);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(69, 57);
            this.btnLuu.TabIndex = 84;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Location = new System.Drawing.Point(514, 417);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(70, 57);
            this.btnHuy.TabIndex = 83;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTitleImgSP
            // 
            this.lblTitleImgSP.AutoSize = true;
            this.lblTitleImgSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleImgSP.Location = new System.Drawing.Point(69, 247);
            this.lblTitleImgSP.Name = "lblTitleImgSP";
            this.lblTitleImgSP.Size = new System.Drawing.Size(51, 25);
            this.lblTitleImgSP.TabIndex = 82;
            this.lblTitleImgSP.Text = "Ảnh";
            this.lblTitleImgSP.Click += new System.EventHandler(this.lblTitleImgSP_Click);
            // 
            // lblTitleSizeSP
            // 
            this.lblTitleSizeSP.AutoSize = true;
            this.lblTitleSizeSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSizeSP.Location = new System.Drawing.Point(418, 247);
            this.lblTitleSizeSP.Name = "lblTitleSizeSP";
            this.lblTitleSizeSP.Size = new System.Drawing.Size(55, 25);
            this.lblTitleSizeSP.TabIndex = 79;
            this.lblTitleSizeSP.Text = "Size";
            this.lblTitleSizeSP.Click += new System.EventHandler(this.lblTitleSizeSP_Click);
            // 
            // lblTitleLoaiSP
            // 
            this.lblTitleLoaiSP.AutoSize = true;
            this.lblTitleLoaiSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleLoaiSP.Location = new System.Drawing.Point(64, 172);
            this.lblTitleLoaiSP.Name = "lblTitleLoaiSP";
            this.lblTitleLoaiSP.Size = new System.Drawing.Size(153, 25);
            this.lblTitleLoaiSP.TabIndex = 78;
            this.lblTitleLoaiSP.Text = "Loại sản phẩm";
            this.lblTitleLoaiSP.Click += new System.EventHandler(this.lblTitleLoaiSP_Click);
            // 
            // txtAddNameSP
            // 
            this.txtAddNameSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddNameSP.Location = new System.Drawing.Point(421, 130);
            this.txtAddNameSP.Name = "txtAddNameSP";
            this.txtAddNameSP.Size = new System.Drawing.Size(246, 30);
            this.txtAddNameSP.TabIndex = 77;
            this.txtAddNameSP.TextChanged += new System.EventHandler(this.txtAddNameSP_TextChanged);
            // 
            // lblTitleNameSP
            // 
            this.lblTitleNameSP.AutoSize = true;
            this.lblTitleNameSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleNameSP.Location = new System.Drawing.Point(416, 102);
            this.lblTitleNameSP.Name = "lblTitleNameSP";
            this.lblTitleNameSP.Size = new System.Drawing.Size(150, 25);
            this.lblTitleNameSP.TabIndex = 76;
            this.lblTitleNameSP.Text = "Tên sản phẩm";
            this.lblTitleNameSP.Click += new System.EventHandler(this.lblTitleNameSP_Click);
            // 
            // lblFrmAddSP
            // 
            this.lblFrmAddSP.AutoSize = true;
            this.lblFrmAddSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrmAddSP.Location = new System.Drawing.Point(63, 45);
            this.lblFrmAddSP.Name = "lblFrmAddSP";
            this.lblFrmAddSP.Size = new System.Drawing.Size(230, 32);
            this.lblFrmAddSP.TabIndex = 75;
            this.lblFrmAddSP.Text = "Thêm sản phẩm";
            this.lblFrmAddSP.Click += new System.EventHandler(this.lblFrmAddSP_Click);
            // 
            // picAddImgSP
            // 
            this.picAddImgSP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.picAddImgSP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAddImgSP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picAddImgSP.Location = new System.Drawing.Point(69, 275);
            this.picAddImgSP.Name = "picAddImgSP";
            this.picAddImgSP.Size = new System.Drawing.Size(252, 116);
            this.picAddImgSP.TabIndex = 91;
            this.picAddImgSP.TabStop = false;
            this.picAddImgSP.Click += new System.EventHandler(this.picAddImgSP_Click);
            // 
            // txtAddMaSP
            // 
            this.txtAddMaSP.BackColor = System.Drawing.Color.White;
            this.txtAddMaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddMaSP.Location = new System.Drawing.Point(69, 130);
            this.txtAddMaSP.Name = "txtAddMaSP";
            this.txtAddMaSP.Size = new System.Drawing.Size(254, 30);
            this.txtAddMaSP.TabIndex = 93;
            this.txtAddMaSP.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(66, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 25);
            this.label1.TabIndex = 92;
            this.label1.Text = "Mã sản phẩm";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // nbRicAddTonKho
            // 
            this.nbRicAddTonKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nbRicAddTonKho.Location = new System.Drawing.Point(421, 203);
            this.nbRicAddTonKho.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nbRicAddTonKho.Name = "nbRicAddTonKho";
            this.nbRicAddTonKho.Size = new System.Drawing.Size(246, 30);
            this.nbRicAddTonKho.TabIndex = 85;
            this.nbRicAddTonKho.ValueChanged += new System.EventHandler(this.nbRicAddTonKho_ValueChanged);
            // 
            // lblTitleTonKhoSP
            // 
            this.lblTitleTonKhoSP.AutoSize = true;
            this.lblTitleTonKhoSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleTonKhoSP.Location = new System.Drawing.Point(416, 175);
            this.lblTitleTonKhoSP.Name = "lblTitleTonKhoSP";
            this.lblTitleTonKhoSP.Size = new System.Drawing.Size(91, 25);
            this.lblTitleTonKhoSP.TabIndex = 81;
            this.lblTitleTonKhoSP.Text = "Tồn kho";
            this.lblTitleTonKhoSP.Click += new System.EventHandler(this.lblTitleTonKhoSP_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // checkSizeS
            // 
            this.checkSizeS.AutoSize = true;
            this.checkSizeS.Location = new System.Drawing.Point(455, 293);
            this.checkSizeS.Name = "checkSizeS";
            this.checkSizeS.Size = new System.Drawing.Size(18, 17);
            this.checkSizeS.TabIndex = 102;
            this.checkSizeS.UseVisualStyleBackColor = true;
            this.checkSizeS.CheckedChanged += new System.EventHandler(this.checkSizeS_CheckedChanged);
            // 
            // checkSizeM
            // 
            this.checkSizeM.AutoSize = true;
            this.checkSizeM.Location = new System.Drawing.Point(543, 293);
            this.checkSizeM.Name = "checkSizeM";
            this.checkSizeM.Size = new System.Drawing.Size(18, 17);
            this.checkSizeM.TabIndex = 103;
            this.checkSizeM.UseVisualStyleBackColor = true;
            this.checkSizeM.CheckedChanged += new System.EventHandler(this.checkSizeM_CheckedChanged);
            // 
            // checkSizeL
            // 
            this.checkSizeL.AutoSize = true;
            this.checkSizeL.Location = new System.Drawing.Point(622, 293);
            this.checkSizeL.Name = "checkSizeL";
            this.checkSizeL.Size = new System.Drawing.Size(18, 17);
            this.checkSizeL.TabIndex = 104;
            this.checkSizeL.UseVisualStyleBackColor = true;
            this.checkSizeL.CheckedChanged += new System.EventHandler(this.checkSizeL_CheckedChanged);
            // 
            // lblSizeS
            // 
            this.lblSizeS.AutoSize = true;
            this.lblSizeS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSizeS.Location = new System.Drawing.Point(423, 288);
            this.lblSizeS.Name = "lblSizeS";
            this.lblSizeS.Size = new System.Drawing.Size(26, 25);
            this.lblSizeS.TabIndex = 105;
            this.lblSizeS.Text = "S";
            // 
            // lblM
            // 
            this.lblM.AutoSize = true;
            this.lblM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblM.Location = new System.Drawing.Point(509, 288);
            this.lblM.Name = "lblM";
            this.lblM.Size = new System.Drawing.Size(29, 25);
            this.lblM.TabIndex = 106;
            this.lblM.Text = "M";
            // 
            // lblL
            // 
            this.lblL.AutoSize = true;
            this.lblL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblL.Location = new System.Drawing.Point(595, 288);
            this.lblL.Name = "lblL";
            this.lblL.Size = new System.Drawing.Size(23, 25);
            this.lblL.TabIndex = 107;
            this.lblL.Text = "L";
            // 
            // frmAddSP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 583);
            this.Controls.Add(this.lblL);
            this.Controls.Add(this.lblM);
            this.Controls.Add(this.lblSizeS);
            this.Controls.Add(this.checkSizeL);
            this.Controls.Add(this.checkSizeM);
            this.Controls.Add(this.checkSizeS);
            this.Controls.Add(this.txtAddMaSP);
            this.Controls.Add(this.label1);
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
            ((System.ComponentModel.ISupportInitialize)(this.picAddImgSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRicAddTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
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
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblTitleImgSP;
        private System.Windows.Forms.Label lblTitleSizeSP;
        private System.Windows.Forms.Label lblTitleLoaiSP;
        private System.Windows.Forms.TextBox txtAddNameSP;
        private System.Windows.Forms.Label lblTitleNameSP;
        private System.Windows.Forms.Label lblFrmAddSP;
        private System.Windows.Forms.TextBox txtAddMaSP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nbRicAddTonKho;
        private System.Windows.Forms.Label lblTitleTonKhoSP;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.CheckBox checkSizeL;
        private System.Windows.Forms.CheckBox checkSizeM;
        private System.Windows.Forms.CheckBox checkSizeS;
        private System.Windows.Forms.Label lblL;
        private System.Windows.Forms.Label lblM;
        private System.Windows.Forms.Label lblSizeS;
    }
}