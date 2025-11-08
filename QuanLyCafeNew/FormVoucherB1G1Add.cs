using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class FormVoucherB1G1Add : Form
	{
		private int? _idSpMua;
		private int? _idSpTang;

		public FormVoucherB1G1Add()
		{
			InitializeComponent();
		}

		

		private void btnChonMua_Click(object sender, EventArgs e)
		{
			if (dgvSanPham.CurrentRow == null)
			{
				MessageBox.Show("Vui lòng chọn 1 sản phẩm trên bảng");
				return;
			}

			_idSpMua = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["IdSPKC"].Value);
			string tenSp = dgvSanPham.CurrentRow.Cells["TenSP"].Value.ToString();

			txtSpMua.Text = tenSp;
		}

		private void btnChonTang_Click(object sender, EventArgs e)
		{
			if (dgvSanPham.CurrentRow == null)
			{
				MessageBox.Show("Vui lòng chọn 1 sản phẩm trên bảng");
				return;
			}

			_idSpTang = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["IdSPKC"].Value);
			string tenSp = dgvSanPham.CurrentRow.Cells["TenSP"].Value.ToString();

			txtSpTang.Text = tenSp;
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
			if (_idSpTang == null)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm tặng");
				return;
			}

			string code = txtMaGiamGia.Text.Trim();

			using (var db = new QuanLyCafeLinqDataContext())
			{
				if (db.Vouchers.Any(vc => vc.Code == code))
				{
					MessageBox.Show("Mã giảm giá đã tồn tại");
					return;
				}

				var voucher = new Voucher
				{
					Code = code,
					TenMaGiamGia = txtTenMaGiamGia.Text.Trim(),
					GiaTri = 0,                       
					NgayBD = dtpNgayBatDau.Value,
					NgayKT = dtpNgayHetHan.Value,
					DieuKien = null,                    
					MaLoaiVC = 2,                       
					MaLoai = null
				};

				db.Vouchers.InsertOnSubmit(voucher);
				db.SubmitChanges(); 

				var ct = new ChiTietVC
				{
					MaVC = voucher.MaVC,
					IdSPKC = _idSpTang.Value          
				};
				db.ChiTietVCs.InsertOnSubmit(ct);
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

		private void FormVoucherB1G1Add_Load(object sender, EventArgs e)
		{
			try
			{
				using (var db = new QuanLyCafeLinqDataContext())
				{
					var sanPhamKichCoTable = db.SanPhamKichCos;   

					var data = from spkc in sanPhamKichCoTable
							   join sp in db.SanPhams on spkc.MaSP equals sp.MaSP
							   join lo in db.LoaiSPs on sp.MaLoai equals lo.MaLoai
							   select new
							   {
								   IdSPKC = spkc.IdSPKC,
								   MaSP = sp.MaSP,
								   TenSP = sp.TenSP,
								   Loai = lo.TenLoai,
								   GiaBan = spkc.GiaBan
							   };

					var list = data.ToList();

					MessageBox.Show("Số sản phẩm load được: " + list.Count);

					dgvSanPham.AutoGenerateColumns = true;
					dgvSanPham.DataSource = list;
				}

				dtpNgayBatDau.Value = DateTime.Today;
				dtpNgayHetHan.Value = DateTime.Today.AddMonths(1);

				txtSpMua.Text = "";
				txtSpTang.Text = "";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi load sản phẩm: " + ex.Message);
			}
		}
	}
}
