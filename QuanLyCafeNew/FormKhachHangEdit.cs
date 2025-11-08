using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class FormKhachHangEdit : Form
	{
		public string Mode { get; set; }

		public int MaKH { get; set; }

		public FormKhachHangEdit()
		{
			InitializeComponent();
		}

		private void FormKhachHangEdit_Load(object sender, EventArgs e)
		{
			if (Mode == "edit")
			{
				using (var db = new QuanLyCafeLinqDataContext()) 
				{
					var kh = db.KhachHangs
							   .SingleOrDefault(k => k.MaKH == MaKH);

					if (kh != null)
					{
						txtTenKH.Text = kh.TenKH;
						txtSDT.Text = kh.SDT;
						nudDiem.Value = kh.TichDiem;
					}
				}
			}
			else
			{
				nudDiem.Value = 0;
			}
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtTenKH.Text))
			{
				MessageBox.Show("Tên khách hàng không được trống");
				txtTenKH.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtSDT.Text))
			{
				MessageBox.Show("Số điện thoại không được trống");
				txtSDT.Focus();
				return;
			}

			using (var db = new QuanLyCafeLinqDataContext())
			{
				if (Mode == "add")
				{
					bool exist = db.KhachHangs.Any(k => k.SDT == txtSDT.Text.Trim());
					if (exist)
					{
						MessageBox.Show("Số điện thoại đã tồn tại, hãy nhập số khác.");
						return;
					}

					var kh = new KhachHang
					{
						TenKH = txtTenKH.Text.Trim(),
						SDT = txtSDT.Text.Trim(),
						TichDiem = (int)nudDiem.Value
					};

					db.KhachHangs.InsertOnSubmit(kh);
				}
				else if (Mode == "edit")
				{
					var kh = db.KhachHangs.SingleOrDefault(k => k.MaKH == MaKH);
					if (kh == null)
					{
						MessageBox.Show("Không tìm thấy khách hàng để sửa");
						return;
					}

					string sdtMoi = txtSDT.Text.Trim();
					if (kh.SDT != sdtMoi &&
						db.KhachHangs.Any(k => k.SDT == sdtMoi))
					{
						MessageBox.Show("Số điện thoại đã tồn tại, hãy nhập số khác.");
						return;
					}

					kh.TenKH = txtTenKH.Text.Trim();
					kh.SDT = sdtMoi;
					kh.TichDiem = (int)nudDiem.Value;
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
	}
}
