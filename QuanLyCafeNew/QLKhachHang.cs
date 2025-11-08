using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class QLKhachHang : Form
	{
		private int? _maKHSelected;

		public QLKhachHang()
		{
			InitializeComponent();
		}

		private void QLKhachHang_Load(object sender, EventArgs e)
		{
			LoadKhachHang();
		}

		private void LoadKhachHang(string keyword = "")
		{
			using (var db = new QuanLyCafeLinqDataContext()) 
			{
				var query = db.KhachHangs.AsQueryable();

				if (!string.IsNullOrWhiteSpace(keyword))
				{
					keyword = keyword.Trim();

					query = query.Where(k =>
						k.TenKH.Contains(keyword) ||
						k.SDT.Contains(keyword));
				}

				var data = query
					.OrderBy(k => k.TenKH)
					.Select(k => new
					{
						MaKH = k.MaKH,
						TenKH = k.TenKH,
						SDT = k.SDT,
						TichDiem = k.TichDiem
					})
					.ToList();

				dgvKhachHang.DataSource = data;
			}
		}

		private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			var row = dgvKhachHang.Rows[e.RowIndex];

			_maKHSelected = Convert.ToInt32(row.Cells["MaKH"].Value);
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			LoadKhachHang(txtSearch.Text);
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var f = new FormKhachHangEdit())
			{
				f.Mode = "add";
				if (f.ShowDialog() == DialogResult.OK)
				{
					LoadKhachHang(txtSearch.Text);
				}
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (_maKHSelected == null)
			{
				MessageBox.Show("Vui lòng chọn khách hàng trong bảng");
				return;
			}

			using (var f = new FormKhachHangEdit())
			{
				f.Mode = "edit";
				f.MaKH = _maKHSelected.Value;   
				if (f.ShowDialog() == DialogResult.OK)
				{
					LoadKhachHang(txtSearch.Text);
				}
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (_maKHSelected == null)
			{
				MessageBox.Show("Vui lòng chọn khách hàng cần xóa");
				return;
			}

			if (MessageBox.Show("Xóa khách hàng này?", "Xác nhận",
				MessageBoxButtons.YesNo) == DialogResult.No) return;

			using (var db = new QuanLyCafeLinqDataContext())
			{
				var kh = db.KhachHangs.SingleOrDefault(k => k.MaKH == _maKHSelected.Value);
				if (kh == null) return;

				db.KhachHangs.DeleteOnSubmit(kh);
				db.SubmitChanges();
			}

			LoadKhachHang(txtSearch.Text);
		}

		private void btnReload_Click(object sender, EventArgs e)
		{
			txtSearch.Clear();
			LoadKhachHang();
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
