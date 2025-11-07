using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QuanLyCafeNew
{
    public partial class frmAddNV : Form
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        public frmAddNV()
        {
            InitializeComponent();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (HasValidationErrors(this))
                {
                    MessageBox.Show("Vui lòng sửa hết lỗi trước khi lưu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string newMaNV = txtAddMaNV.Text.Trim();

                if (string.IsNullOrEmpty(newMaNV))
                {
                    MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trùng mã
                if (db.NhanViens.Any(x => x.MaNV == newMaNV))
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại, vui lòng nhập mã khác!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tenChuanHoa = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                    .ToTitleCase(txtAddName.Text.Trim().ToLower());

                double? luong = double.TryParse(txtAddLuong.Text.Trim(), out double luongValue)
                    ? luongValue : (double?)null;

                DateTime? ngaySinh = dateTimePicker1.Value;

                NhanVien nv = new NhanVien
                {                   
                    // Gán vào đối tượng
                    MaNV = newMaNV,
                    TenNV = tenChuanHoa,
                    DiaChi = txtAddDiaChi.Text.Trim(), // hoặc textbox địa chỉ riêng
                    SDT = txtAddSDT.Text.Trim(),
                    Email = txtAddEmail.Text.Trim(),
                    NgaySinh = ngaySinh,
                    TenTaiKhoan = tenChuanHoa.Replace(" ", ""),
                    MatKhau = txtAddMKNV.Text.Trim(),                  
                    ChucVu = cbBoxChucVu.Text.Trim(),
                    Luong = luong,
                    TenNganHang = cbBoxAddNganHang.Text.Trim(),
                    SoTaiKhoanNH = txtAddSTK.Text.Trim()                 
                };

                db.NhanViens.Add(nv);
                db.SaveChanges();

                MessageBox.Show("Thêm nhân viên thành công!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhân viên: " + ex.Message);
            }
        }
        private bool HasValidationErrors(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (!string.IsNullOrEmpty(errorProvider1.GetError(c)))
                    return true;
                if (c.HasChildren && HasValidationErrors(c))
                    return true;
            }
            return false;
        }

        private void frmAddNV_Load(object sender, EventArgs e)
        {
            int count = db.NhanViens.Count();
            string newMaNV = "NV" + (count + 1).ToString("D4");
            txtAddMaNV.Text = newMaNV;
        }

        private void lblTitleNameNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleEmailNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleSDTNV_Click(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleBirth_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleTenTKNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleMKNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleNhapLaiMK_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleChucVuNV_Click(object sender, EventArgs e)
        {

        }

        private void txtTitleLuong_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleNganHang_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleSTK_Click(object sender, EventArgs e)
        {

        }

        private void txtAddNhapLaiMK_TextChanged(object sender, EventArgs e)
        {
            if (txtAddMKNV.Text.Trim() != txtAddNhapLaiMK.Text.Trim())
                errorProvider1.SetError(txtAddNhapLaiMK, "Mật khẩu nhập lại không khớp!");
            else
                errorProvider1.SetError(txtAddNhapLaiMK, "");
        }

        private void txtAddSDT_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtAddSDT.Text.Trim(), @"^0\d{9}$"))
                errorProvider1.SetError(txtAddSDT, "SĐT phải có 10 số và bắt đầu bằng 0!");
            else
                errorProvider1.SetError(txtAddSDT, "");
        }

        private void txtAddDiaChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddName_TextChanged(object sender, EventArgs e)
        {
            string tenChuanHoa = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(txtAddName.Text.Trim().ToLower());
            txtAddTenTKNV.Text = tenChuanHoa.Replace(" ", "");

            if (string.IsNullOrWhiteSpace(txtAddName.Text))
                errorProvider1.SetError(txtAddName, "Tên không được để trống!");
            else
                errorProvider1.SetError(txtAddName, "");
        }

        private void lblFrmAddNhanVien_Click(object sender, EventArgs e)
        {

        }

        private void cbBoxChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAddEmail_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtAddEmail.Text.Trim(), @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
                errorProvider1.SetError(txtAddEmail, "Email không hợp lệ! Phải có dạng ...@gmail.com");
            else
                errorProvider1.SetError(txtAddEmail, "");
        }

        private void txtAddMKNV_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddMKNV.Text))
                errorProvider1.SetError(txtAddMKNV, "Mật khẩu không được trống!");
            else
                errorProvider1.SetError(txtAddMKNV, "");
        }

        private void txtAddLuong_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(txtAddLuong.Text.Trim(), out double luong))
            {
                errorProvider1.SetError(txtAddLuong, "Vui lòng nhập đúng định dạng số!");
            }
            else if (luong < 0)
            {
                errorProvider1.SetError(txtAddLuong, "Lương không được âm!");
            }
            else
            {
                errorProvider1.SetError(txtAddLuong, "");
            }
        }

        private void txtAddTenTKNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbBoxAddNganHang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSTK_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtAddSTK.Text.Trim(), @"^\d+$"))
                errorProvider1.SetError(txtAddSTK, "Số tài khoản chỉ được chứa số!");
            else
                errorProvider1.SetError(txtAddSTK, "");
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hien = chkShowPassword.Checked;
            txtAddMKNV.PasswordChar = hien ? '\0' : '*';
        }

        private void chkShowPassword2_CheckedChanged(object sender, EventArgs e)
        {
            bool hien = chkShowPassword2.Checked;
            txtAddNhapLaiMK.PasswordChar = hien ? '\0' : '*';
        }

        private void txtAddMaNV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
