using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
	public partial class DangNhapNhanVien : Form
	{
		public DangNhapNhanVien()
		{
			InitializeComponent();
		}

		private void btnDangNhap_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtMaDangNhap.Text))
			{
				MessageBox.Show("Chưa nhập thông tin tài khoản");
				txtMaDangNhap.Focus();
				return;
			}
			if (string.IsNullOrEmpty(txtMatKhau.Text))
			{
				MessageBox.Show("Chưa nhập thông tin mật khẩu");
				txtMatKhau.Focus();
				return;
			}

			string taiKhoan = txtMaDangNhap.Text.Trim();
			string matKhau = txtMatKhau.Text;

			try
			{
				using (var db = new QuanLyCafeLinqDataContext())
				{
					// NguoiDungs là entity sinh ra từ bảng NguoiDung trong .dbml
					var user = db.NguoiDungs.FirstOrDefault(
						nd => nd.TaiKhoan == taiKhoan
						   && nd.MatKhau == matKhau
						   && nd.ViTri == "NhanVien"
					);

					if (user != null)
					{
						MessageBox.Show(
							$"Đăng nhập thành công! Chào mừng {user.HoTen}.",
							"Thông báo",
							MessageBoxButtons.OK,
							MessageBoxIcon.Information);

						this.Hide();

						// Form menu cho nhân viên
						Menu frm = new Menu();
						frm.ShowDialog();

						this.Close();
					}
					else
					{
						MessageBox.Show(
							"Sai tài khoản hoặc mật khẩu, hoặc không phải Nhân viên",
							"Lỗi",
							MessageBoxButtons.OK,
							MessageBoxIcon.Error);
						txtMaDangNhap.Focus();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Lỗi kết nối cơ sở dữ liệu: " + ex.Message,
					"Lỗi nghiêm trọng",
					MessageBoxButtons.OK,
					MessageBoxIcon.Stop);
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
