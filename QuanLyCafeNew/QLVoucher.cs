using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class QLVoucher : Form
	{
		private int? _maVCSelected;

		public QLVoucher()
		{
			InitializeComponent();
		}

		private void QLVoucher_Load(object sender, EventArgs e)
		{
			using (var db = new QuanLyCafeLinqDataContext())
			{
				var loaiVCs = db.KieuVCs
								.OrderBy(k => k.MaLoaiVC)
								.ToList();

				cboLoaiFilter.Items.Clear();
				cboLoaiFilter.Items.Add("Tất cả");  

				foreach (var l in loaiVCs)
				{
					cboLoaiFilter.Items.Add(l.TenLoai); 
				}

				cboLoaiFilter.SelectedIndex = 0;
			}

			LoadVoucher();
		}

		private void LoadVoucher(string keyword = "")
		{
			using (var db = new QuanLyCafeLinqDataContext())
			{
				// 1. Base query: Voucher + KieuVC + LoaiSP (y hệt code cũ)
				var query =
					from v in db.Vouchers
					join k in db.KieuVCs on v.MaLoaiVC equals k.MaLoaiVC

					// join loại sản phẩm (có thể null) → LEFT JOIN
					join lo in db.LoaiSPs on v.MaLoai equals lo.MaLoai into loJoin
					from lo in loJoin.DefaultIfEmpty()

						// 2. LEFT JOIN ChiTietVC
					join ct in db.ChiTietVCs on v.MaVC equals ct.MaVC into ctJoin
					from ct in ctJoin.DefaultIfEmpty()

						// 3. LEFT JOIN SanPhamKichCo
					join spkc in db.SanPhamKichCos on ct.IdSPKC equals spkc.IdSPKC into spkcJoin
					from spkc in spkcJoin.DefaultIfEmpty()

						// 4. LEFT JOIN SanPham để lấy tên SP
					join sp in db.SanPhams on spkc.MaSP equals sp.MaSP into spJoin
					from sp in spJoin.DefaultIfEmpty()

					select new
					{
						MaVC = v.MaVC,
						Code = v.Code,
						TenMaGiamGia = v.TenMaGiamGia,
						GiaTri = v.GiaTri,
						NgayBD = v.NgayBD,
						NgayKT = v.NgayKT,
						DieuKien = v.DieuKien,
						MaLoaiVC = v.MaLoaiVC,
						TenLoaiVC = k.TenLoai,
						MaLoai = v.MaLoai,
						TenLoaiSP = (lo != null ? lo.TenLoai : ""),

						// Món mua: mô tả theo loại SP, chỉ áp dụng B1G1
						SanPhamMua =
							(v.MaLoaiVC == 2 || v.MaLoaiVC == 4)
								? (lo != null
									? "Mua sản phẩm thuộc loại " + lo.TenLoai
									: "Mua sản phẩm bất kỳ")
								: "",

						// Món tặng: tên sản phẩm tặng (nếu có dòng ChiTietVC)
						SanPhamTang = (sp != null ? sp.TenSP : "")
					};

				// 5. Search
				if (!string.IsNullOrWhiteSpace(keyword))
				{
					keyword = keyword.Trim();
					query = query.Where(p =>
						p.Code.Contains(keyword) ||
						p.TenMaGiamGia.Contains(keyword));
				}

				// 6. Filter theo loại
				if (cboLoaiFilter != null && cboLoaiFilter.SelectedIndex > 0)
				{
					int maLoaiVC = cboLoaiFilter.SelectedIndex;  // vì bạn add theo thứ tự MaLoaiVC = 1..n
					query = query.Where(p => p.MaLoaiVC == maLoaiVC);
				}

				// 7. Gán DataSource
				var list = query
					.OrderByDescending(p => p.NgayBD)
					.ToList();

				// DEBUG: xem có bao nhiêu voucher sau join
				MessageBox.Show("Số voucher: " + list.Count);

				dgvVoucher.AutoGenerateColumns = true; // nếu bạn tự tạo cột trong Designer
				dgvVoucher.DataSource = list;
			}
		}

		private void dgvVoucher_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			var row = dgvVoucher.Rows[e.RowIndex];

			_maVCSelected = Convert.ToInt32(row.Cells["MaVC"].Value);
		}

		private void btnReload_Click(object sender, EventArgs e)
		{
			txtSearch.Clear();
			if (cboLoaiFilter != null) cboLoaiFilter.SelectedIndex = 0;
			LoadVoucher();
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var f = new FormVoucherAdd())
			{
				f.Mode = "add";
				if (f.ShowDialog() == DialogResult.OK)
				{
					LoadVoucher(txtSearch.Text);
				}
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (_maVCSelected == null)
			{
				MessageBox.Show("Vui lòng chọn mã giảm giá trong bảng");
				return;
			}

			using (var f = new FormVoucherAdd())
			{
				f.Mode = "edit";
				f.MaVC = _maVCSelected.Value;
				if (f.ShowDialog() == DialogResult.OK)
				{
					LoadVoucher(txtSearch.Text);
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (_maVCSelected == null)
			{
				MessageBox.Show("Vui lòng chọn mã giảm giá cần xoá");
				return;
			}

			if (MessageBox.Show("Xoá mã giảm giá này?", "Xác nhận",
				MessageBoxButtons.YesNo) == DialogResult.No) return;

			using (var db = new QuanLyCafeLinqDataContext())
			{
				var v = db.Vouchers
						  .SingleOrDefault(x => x.MaVC == _maVCSelected.Value);
				if (v == null) return;

				db.Vouchers.DeleteOnSubmit(v);
				db.SubmitChanges();
			}

			LoadVoucher(txtSearch.Text);
		}

		private void txtSearch_TextChanged_1(object sender, EventArgs e)
		{
			LoadVoucher(txtSearch.Text);
		}
	}
}
