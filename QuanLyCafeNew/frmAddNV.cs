using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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
                if (string.IsNullOrWhiteSpace(txtAddName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên nhân viên!");
                    return;
                }

                int count = db.NhanViens.Count();
                // Sinh mã mới theo dạng NV0001, NV0002, ...
                string newMaNV = "NV" + (count + 1).ToString("D4");
                NhanVien nv = new NhanVien
                {                   
                    // Gán vào đối tượng
                    MaNV = newMaNV,
                    TenNV = txtAddName.Text.Trim(),
                    SDT = txtAddSDT.Text.Trim(),
                    DiaChi = txtAddEmail.Text.Trim(), // hoặc textbox địa chỉ riêng
                    ChucVu = cbBoxChucVu.Text.Trim(),
                    MatKhau = "123",// mật khẩu mặc định
                    SoHoaDon = 0,
                    TrangThai = "Đang làm"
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

    }
}
