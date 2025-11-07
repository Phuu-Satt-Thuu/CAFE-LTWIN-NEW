using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace QuanLyCafeNew
{
    public partial class frmEditNV : Form
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        string maNV;
        public frmEditNV(string maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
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

                var nv = db.NhanViens.SingleOrDefault(x => x.MaNV == maNV);
                if (nv != null)
                {
                    if (txtEditMKNV.Text.Trim() != nv.MatKhau)
                    {
                        MessageBox.Show("Mật khẩu không đúng! Vui lòng nhập lại.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    nv.TenNV = txtEditName.Text.Trim();
                    nv.SDT = txtEditSDT.Text.Trim();
                    nv.DiaChi = txtEditDiaChi.Text.Trim();
                    nv.ChucVu = cbBoxChucVu.Text.Trim();
                    nv.Email = txtEditEmail.Text.Trim();
                    nv.NgaySinh = dateTimeEditBirth.Value;
                    nv.TenTaiKhoan = ChuanHoaTen(txtEditName.Text.Trim());
                    nv.MatKhau = txtEditMKNV.Text.Trim();
                    nv.Luong = float.Parse(txtEditLuong.Text.Trim());
                    nv.TenNganHang = cbBoxEditNganHang.Text.Trim();
                    nv.SoTaiKhoanNH = txtEditSTK.Text.Trim();

                    db.Entry(nv).State = EntityState.Modified;
                    db.SaveChanges();
                    MessageBox.Show("Cập nhật thành công!");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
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

        private void frmEditNV_Load(object sender, EventArgs e)
        {
            var nv = db.NhanViens.SingleOrDefault(x => x.MaNV == maNV);
            if (nv != null)
            {
                txtEditName.Text = nv.TenNV;
                txtEditSDT.Text = nv.SDT;
                txtEditDiaChi.Text = nv.DiaChi;
                cbBoxChucVu.Text = nv.ChucVu;
                txtEditEmail.Text = nv.Email;
                dateTimeEditBirth.Value = nv.NgaySinh ?? DateTime.Now;
                txtEditTenTKNV.Text = nv.TenTaiKhoan;
                txtEditMKNV.Text = "";
                txtEditLuong.Text = nv.Luong?.ToString();
                cbBoxEditNganHang.Text = nv.TenNganHang;
                txtEditSTK.Text = nv.SoTaiKhoanNH;
            }
        }
        private string ChuanHoaTen(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            string[] words = input.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }
            return string.Join(" ", words);
        }
        

        private void txtEditSTK_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtEditSTK.Text.Trim(), @"^\d+$"))
                errorProvider1.SetError(txtEditSTK, "Số tài khoản chỉ được chứa số!");
            else
                errorProvider1.SetError(txtEditSTK, "");
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hien = chkShowPassword.Checked;
            txtEditMKNV.PasswordChar = hien ? '\0' : '*';
        }

        private void txtEditDiaChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbBoxChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblTitleChucVuNV_Click(object sender, EventArgs e)
        {

        }

        private void txtEditSDT_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtEditSDT.Text.Trim(), @"^0\d{9}$"))
                errorProvider1.SetError(txtEditSDT, "SĐT phải có 10 số và bắt đầu bằng 0!");
            else
                errorProvider1.SetError(txtEditSDT, "");
        }

        private void lblTitleSDTNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleEmailNV_Click(object sender, EventArgs e)
        {

        }

        private void txtEditName_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditName.Text))
                errorProvider1.SetError(txtEditName, "Tên nhân viên không được để trống!");
            else
                errorProvider1.SetError(txtEditName, "");

            // Tự động tạo tên tài khoản
            string ten = ChuanHoaTen(txtEditName.Text.Trim());
            txtEditTenTKNV.Text = ten.Replace(" ", "");
        }

        private void lblTitleNameNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleSTK_Click(object sender, EventArgs e)
        {

        }

        private void cbBoxEditNganHang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtEditTenTKNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTitleTenTKNV_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleNganHang_Click(object sender, EventArgs e)
        {

        }

        private void txtEditMKNV_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditMKNV.Text))
                errorProvider1.SetError(txtEditMKNV, "Mật khẩu không được để trống!");
            else
                errorProvider1.SetError(txtEditMKNV, "");
        }

        private void lblTitleMKNV_Click(object sender, EventArgs e)
        {

        }

        private void txtEditLuong_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(txtEditLuong.Text.Trim(), out float luong))
                errorProvider1.SetError(txtEditLuong, "Lương phải là số hợp lệ!");
            else if (luong < 0)
                errorProvider1.SetError(txtEditLuong, "Lương không được âm!");
            else
                errorProvider1.SetError(txtEditLuong, "");
        }

        private void txtTitleLuong_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleBirth_Click(object sender, EventArgs e)
        {

        }

        private void txtEditEmail_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtEditEmail.Text.Trim(), @"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
                errorProvider1.SetError(txtEditEmail, "Email không hợp lệ! Phải có dạng ...@gmail.com");
            else
                errorProvider1.SetError(txtEditEmail, "");
        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblFrmEditNhanVien_Click(object sender, EventArgs e)
        {

        }

        private void dateTimeEditBirth_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
