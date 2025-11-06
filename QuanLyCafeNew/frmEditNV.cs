using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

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
                var nv = db.NhanViens.SingleOrDefault(x => x.MaNV == maNV);
                if (nv != null)
                {
                    nv.TenNV = txtEditName.Text.Trim();
                    nv.SDT = txtEditSDT.Text.Trim();
                    nv.DiaChi = txtEditDiaChi.Text.Trim();
                    nv.ChucVu = cbBoxChucVu.Text.Trim();
                    nv.TrangThai = cbBoxTrangThai.Text.Trim();
                    nv.GioBatDau = dateTimeStartNV.Value.TimeOfDay;
                    nv.GioKetThuc = dateTimeEndNV.Value.TimeOfDay;

                    // 🔹 Kiểm tra giờ làm việc hợp lệ (tối đa 8 tiếng)
                    var gioLam = (dateTimeEndNV.Value - dateTimeStartNV.Value).TotalHours;
                    if (gioLam < 0 || gioLam > 12)
                    {
                        MessageBox.Show("Giờ làm việc không hợp lệ! Vui lòng chọn trong khoảng 12 tiếng.");
                        return;
                    }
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

        private void frmEditNV_Load(object sender, EventArgs e)
        {
            var nv = db.NhanViens.SingleOrDefault(x => x.MaNV == maNV);
            if (nv != null)
            {
                txtEditName.Text = nv.TenNV;
                txtEditSDT.Text = nv.SDT;
                txtEditDiaChi.Text = nv.DiaChi;
                cbBoxChucVu.Text = nv.ChucVu;
                cbBoxTrangThai.Text = nv.TrangThai;
                if (nv.GioBatDau.HasValue)
                    dateTimeStartNV.Value = DateTime.Today.Add(nv.GioBatDau.Value);

                if (nv.GioKetThuc.HasValue)
                    dateTimeEndNV.Value = DateTime.Today.Add(nv.GioKetThuc.Value);
            }
        }
    }
}
