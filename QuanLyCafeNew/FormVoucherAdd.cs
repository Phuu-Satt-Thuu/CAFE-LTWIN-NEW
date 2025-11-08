using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class FormVoucherAdd : Form
	{
		public string Mode { get; set; }   // "add" hoặc "edit"
		public int MaVC { get; set; }      // ID voucher khi sửa

		public FormVoucherAdd()
		{
			InitializeComponent();
		}

		// Sự kiện Load (tên có thể đang gán là FormVoucherEdit_Load trong Designer)
		private void FormVoucherEdit_Load(object sender, EventArgs e)
		{
			if (Mode == "edit")
			{
				btnThemMua1Tang1.Text = "Sửa mua 1 tặng 1";
			}
			else
			{
				btnThemMua1Tang1.Text = "Thêm mua 1 tặng 1";
			}
			
			using (var db = new QuanLyCafeLinqDataContext())
			{
				var loaiVCs = db.KieuVCs
								.Where(l => l.MaLoaiVC == 1 || l.MaLoaiVC == 3)
								.OrderBy(l => l.MaLoaiVC)
								.ToList();

				cboLoaiMa.DataSource = loaiVCs;
				cboLoaiMa.DisplayMember = "TenLoai";
				cboLoaiMa.ValueMember = "MaLoaiVC";
			}

			if (Mode == "edit")
			{
				using (var db = new QuanLyCafeLinqDataContext())
				{
					var v = db.Vouchers
							  .SingleOrDefault(x => x.MaVC == MaVC);

					if (v != null)
					{
						txtMaGiamGia.Text = v.Code;
						txtTenMaGiamGia.Text = v.TenMaGiamGia;
						txtGiaTriGiam.Text = v.GiaTri.ToString();
						txtDonToiThieu.Text = (v.DieuKien ?? 0).ToString();

						dtpNgayBatDau.Value = v.NgayBD;
						dtpNgayKetThuc.Value = v.NgayKT;

						cboLoaiMa.SelectedValue = v.MaLoaiVC;
					}
				}
			}
			else
			{
				txtGiaTriGiam.Text = "0";
				txtDonToiThieu.Text = "0";
				dtpNgayBatDau.Value = DateTime.Today;
				dtpNgayKetThuc.Value = DateTime.Today.AddDays(7);

				if (cboLoaiMa.Items.Count > 0)
					cboLoaiMa.SelectedIndex = 0;
			}
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtMaGiamGia.Text))
			{
				MessageBox.Show("Mã giảm giá không được trống");
				txtMaGiamGia.Focus();
				return;
			}
			if (string.IsNullOrWhiteSpace(txtTenMaGiamGia.Text))
			{
				MessageBox.Show("Tên mã giảm giá không được trống");
				txtTenMaGiamGia.Focus();
				return;
			}

			decimal giaTriGiam;
			if (!decimal.TryParse(txtGiaTriGiam.Text.Trim(), out giaTriGiam))
			{
				MessageBox.Show("Giá trị giảm không hợp lệ");
				txtGiaTriGiam.Focus();
				return;
			}

			decimal? donToiThieu = null;
			decimal tmpDec;
			if (decimal.TryParse(txtDonToiThieu.Text.Trim(), out tmpDec))
				donToiThieu = tmpDec;

			int maLoaiVC = (int)cboLoaiMa.SelectedValue;

			string code = txtMaGiamGia.Text.Trim();

			using (var db = new QuanLyCafeLinqDataContext())
			{
				if (Mode == "add")
				{
					bool exist = db.Vouchers.Any(x => x.Code == code);
					if (exist)
					{
						MessageBox.Show("Mã giảm giá (Code) đã tồn tại");
						return;
					}

					var v = new Voucher
					{
						Code = code,
						TenMaGiamGia = txtTenMaGiamGia.Text.Trim(),
						GiaTri = giaTriGiam,
						NgayBD = dtpNgayBatDau.Value,
						NgayKT = dtpNgayKetThuc.Value,
						DieuKien = donToiThieu,
						MaLoaiVC = maLoaiVC,
						MaLoai = null
					};

					db.Vouchers.InsertOnSubmit(v);
				}
				else if (Mode == "edit")
				{
					var v = db.Vouchers
							  .SingleOrDefault(x => x.MaVC == MaVC);
					if (v == null)
					{
						MessageBox.Show("Không tìm thấy mã giảm giá để sửa");
						return;
					}

					if (!string.Equals(v.Code, code, StringComparison.OrdinalIgnoreCase))
					{
						bool exist = db.Vouchers.Any(x => x.Code == code && x.MaVC != MaVC);
						if (exist)
						{
							MessageBox.Show("Mã giảm giá (Code) đã tồn tại");
							return;
						}
					}

					v.Code = code;
					v.TenMaGiamGia = txtTenMaGiamGia.Text.Trim();
					v.GiaTri = giaTriGiam;
					v.NgayBD = dtpNgayBatDau.Value;
					v.NgayKT = dtpNgayKetThuc.Value;
					v.DieuKien = donToiThieu;
					v.MaLoaiVC = maLoaiVC;
				}

				db.SubmitChanges();
			}

			this.DialogResult = DialogResult.OK;
			this.Close();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}

		private void btnThemMua1Tang1_Click(object sender, EventArgs e)
		{
			if (Mode == "add")
    {
        // Đang ở form thêm voucher thường, người dùng muốn tạo 1 voucher B1G1 mới
        using (var f = new FormVoucherB1G1Add())
        {
            if (f.ShowDialog() == DialogResult.OK)
            {
                // Sau khi thêm xong, báo cho form cha reload list
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
    else if (Mode == "edit")
    {
        // Đang ở form sửa voucher, người dùng muốn sửa cấu hình B1G1 của voucher này
        // 1. Check voucher có tồn tại và có phải loại B1G1 không
        using (var db = new QuanLyCafeLinqDataContext())
        {
            var v = db.Vouchers.SingleOrDefault(x => x.MaVC == MaVC);
            if (v == null)
            {
                MessageBox.Show("Không tìm thấy voucher để sửa mua 1 tặng 1");
                return;
            }

            // MaLoaiVC = 2 hoặc 4 là các loại Mua X Tặng Y theo script DB của bạn
            if (v.MaLoaiVC != 2 && v.MaLoaiVC != 4)
            {
                MessageBox.Show("Voucher này không phải loại mua 1 tặng 1");
                return;
            }
        }

        // 2. Mở form Edit B1G1, truyền MaVC
        using (var f = new FormVoucherB1G1Edit())
        {
            f.MaVC = this.MaVC;  // cần có public int MaVC { get; set; } trong FormVoucherB1G1Edit

            if (f.ShowDialog() == DialogResult.OK)
            {
                // Sau khi sửa xong, có thể reload lại thông tin nếu cần
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
		}
	}
}
