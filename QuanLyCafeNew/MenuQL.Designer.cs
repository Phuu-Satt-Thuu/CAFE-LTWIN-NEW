namespace QuanLyCafeNew
{
	partial class MenuQL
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
			this.btnQLKhachHang = new System.Windows.Forms.Button();
			this.btnQLVoucher = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnCancel = new System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnQLKhachHang
			// 
			this.btnQLKhachHang.BackColor = System.Drawing.Color.Maroon;
			this.btnQLKhachHang.ForeColor = System.Drawing.Color.White;
			this.btnQLKhachHang.Location = new System.Drawing.Point(93, 2);
			this.btnQLKhachHang.Name = "btnQLKhachHang";
			this.btnQLKhachHang.Size = new System.Drawing.Size(130, 44);
			this.btnQLKhachHang.TabIndex = 0;
			this.btnQLKhachHang.Text = "Quản Lý Khách Hàng";
			this.btnQLKhachHang.UseVisualStyleBackColor = false;
			this.btnQLKhachHang.Click += new System.EventHandler(this.btnQLKhachHang_Click);
			// 
			// btnQLVoucher
			// 
			this.btnQLVoucher.BackColor = System.Drawing.Color.Maroon;
			this.btnQLVoucher.ForeColor = System.Drawing.Color.White;
			this.btnQLVoucher.Location = new System.Drawing.Point(229, 2);
			this.btnQLVoucher.Name = "btnQLVoucher";
			this.btnQLVoucher.Size = new System.Drawing.Size(130, 44);
			this.btnQLVoucher.TabIndex = 1;
			this.btnQLVoucher.Text = "Quản Lý Voucher";
			this.btnQLVoucher.UseVisualStyleBackColor = false;
			this.btnQLVoucher.Click += new System.EventHandler(this.btnQLVoucher_Click);
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.Silver;
			this.panel1.Controls.Add(this.btnCancel);
			this.panel1.Location = new System.Drawing.Point(-5, 394);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(807, 58);
			this.panel1.TabIndex = 2;
			// 
			// btnCancel
			// 
			this.btnCancel.BackColor = System.Drawing.Color.Maroon;
			this.btnCancel.ForeColor = System.Drawing.Color.White;
			this.btnCancel.Location = new System.Drawing.Point(705, 0);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(75, 58);
			this.btnCancel.TabIndex = 0;
			this.btnCancel.Text = "Thoát";
			this.btnCancel.UseVisualStyleBackColor = false;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// MenuQL
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.btnQLVoucher);
			this.Controls.Add(this.btnQLKhachHang);
			this.Name = "MenuQL";
			this.Text = "MenuQL";
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btnQLKhachHang;
		private System.Windows.Forms.Button btnQLVoucher;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button btnCancel;
	}
}