using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class FormVoucherB1G1Edit : Form
	{
		public int MaVC { get; set; }  // ID voucher cần sửa

		private int? _idSpMua;
		private int? _idSpTang;

		public FormVoucherB1G1Edit()
		{
			InitializeComponent();
		}

		private void FormVoucherB1G1Edit_Load(object sender, EventArgs e)
		{
			try
			{
				using (var db = new QuanLyCafeLinqDataContext())
				{
					/* ===== 1️⃣ Load danh sách sản phẩm ===== */
					var data = from spkc in db.SanPhamKichCos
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
					dgvSanPham.AutoGenerateColumns = true;
					dgvSanPham.DataSource = list;

					/* ===== 2️⃣ Load thông tin voucher ===== */
					var v = db.Vouchers.SingleOrDefault(p => p.MaVC == MaVC);
					if (v == null)
					{
						MessageBox.Show("Không tìm thấy mã giảm giá để sửa!");
						return;
					}

					txtMaGiamGia.Text = v.Code;
					txtTenMaGiamGia.Text = v.TenMaGiamGia;
					dtpNgayBatDau.Value = v.NgayBD;
					dtpNgayHetHan.Value = v.NgayKT;

					/* ===== 3️⃣ Load chi tiết B1G1 ===== */
					var ct = db.ChiTietVCs.SingleOrDefault(c => c.MaVC == MaVC);
					if (ct != null)
					{
						_idSpTang = ct.IdSPKC;

						// Lấy tên sản phẩm tặng hiện tại
						var spTangName = (from spkc in db.SanPhamKichCos
										  join sp in db.SanPhams on spkc.MaSP equals sp.MaSP
										  where spkc.IdSPKC == _idSpTang.Value
										  select sp.TenSP).FirstOrDefault();

						if (!string.IsNullOrEmpty(spTangName))
						{
							txtSpTang.Text = spTangName;
						}

						// Highlight dòng sản phẩm tặng trong dgv
						foreach (DataGridViewRow row in dgvSanPham.Rows)
						{
							if (row.Cells["IdSPKC"].Value != null &&
								Convert.ToInt32(row.Cells["IdSPKC"].Value) == _idSpTang.Value)
							{
								row.Selected = true;
								dgvSanPham.CurrentCell = row.Cells["TenSP"];
								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message);
			}
		}

		/* ===== 4️⃣ Nút chọn sản phẩm mua ===== */
		private void btnChonMua_Click(object sender, EventArgs e)
		{
			if (dgvSanPham.CurrentRow != null)
			{
				_idSpMua = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["IdSPKC"].Value);
				string tenSp = dgvSanPham.CurrentRow.Cells["TenSP"].Value.ToString();
				txtSpMua.Text = tenSp;
			}
		}

		/* ===== 5️⃣ Nút chọn sản phẩm tặng ===== */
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

		/* ===== 6️⃣ Nút Lưu ===== */
		private void btnOK_Click(object sender, EventArgs e)
		{
			string code = txtMaGiamGia.Text.Trim();
			if (string.IsNullOrWhiteSpace(code))
			{
				MessageBox.Show("Mã giảm giá không được trống");
				txtMaGiamGia.Focus();
				return;
			}

			try
			{
				using (var db = new QuanLyCafeLinqDataContext())
				{
					var v = db.Vouchers.SingleOrDefault(p => p.MaVC == MaVC);
					if (v == null)
					{
						MessageBox.Show("Không tìm thấy voucher để cập nhật!");
						return;
					}

					// Kiểm tra trùng mã
					if (!string.Equals(v.Code, code, StringComparison.OrdinalIgnoreCase))
					{
						bool exist = db.Vouchers.Any(x => x.Code == code && x.MaVC != MaVC);
						if (exist)
						{
							MessageBox.Show("Mã giảm giá (Code) đã tồn tại!");
							return;
						}
					}

					// Cập nhật voucher
					v.Code = code;
					v.TenMaGiamGia = txtTenMaGiamGia.Text.Trim();
					v.NgayBD = dtpNgayBatDau.Value;
					v.NgayKT = dtpNgayHetHan.Value;

					// Cập nhật chi tiết
					var ct = db.ChiTietVCs.SingleOrDefault(c => c.MaVC == MaVC);
					if (ct != null)
					{
						if (_idSpTang != null)
							ct.IdSPKC = _idSpTang.Value;
					}
					else if (_idSpTang != null)
					{
						var newCt = new ChiTietVC
						{
							MaVC = MaVC,
							IdSPKC = _idSpTang.Value
						};
						db.ChiTietVCs.InsertOnSubmit(newCt);
					}

					db.SubmitChanges();
				}

				MessageBox.Show("Cập nhật thành công!");
				this.DialogResult = DialogResult.OK;
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi lưu: " + ex.Message);
			}
		}

		/* ===== 7️⃣ Nút Hủy ===== */
		private void btnCancel_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn hủy thay đổi?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				this.DialogResult = DialogResult.Cancel;
				this.Close();
			}
		}

		private void btnCancel_Click_1(object sender, EventArgs e)
		{
			this.Close();

		}

		private void label4_Click(object sender, EventArgs e)
		{

		}

		private void label5_Click(object sender, EventArgs e)
		{

		}

		private void dtpNgayBatDau_ValueChanged(object sender, EventArgs e)
		{

		}

		private void dtpNgayHetHan_ValueChanged(object sender, EventArgs e)
		{

		}
	}
}
