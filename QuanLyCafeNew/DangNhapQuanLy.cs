using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
    public partial class DangNhapQuanLy : Form
    {
        public DangNhapQuanLy()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDangNhap.Text))
            {
                MessageBox.Show("Chưa nhập thông tin mã đăng nhập");
                txtMaDangNhap.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMatKhau.Text))
            {
                MessageBox.Show("Chưa nhập thông tin mật khẩu");
                txtMaDangNhap.Focus();
                return;
            }
            string maDangNhap = txtMaDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;
            try
            {
                using (var db = new QuanLyCafeNew())
                {
                    var nhanVien = db.NhanViens.FirstOrDefault(
                        nv => nv.MaNV == maDangNhap && nv.MatKhau == matKhau && nv.ChucVu == "Quản lý"
                    );
                    if (nhanVien != null)
                    {
                        MessageBox.Show($"Đăng nhập thành công! Chào mừng {nhanVien.TenNV}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Hide();

                        frmMain frm = new frmMain(nhanVien.TenNV);

                        frm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Sai thông tin mã đăng nhập hoặc mật khẩu", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMaDangNhap.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
