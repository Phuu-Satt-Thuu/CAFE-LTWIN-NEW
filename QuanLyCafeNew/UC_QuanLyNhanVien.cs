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
    public partial class UC_QuanLyNhanVien : UserControl
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        public UC_QuanLyNhanVien()
        {
            InitializeComponent();
        }

        private void databaseNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Lấy tên cột được click
            string columnName = databaseNhanVien.Columns[e.ColumnIndex].Name;
            // Lấy mã nhân viên từ cột "colMaNV"
            string maNV = databaseNhanVien.Rows[e.RowIndex].Cells["colMaNV"].Value?.ToString();

            if (string.IsNullOrEmpty(maNV)) return;
            if (columnName == "colSua")
            {
                frmEditNV f = new frmEditNV(maNV);
                f.ShowDialog();
                LoadNhanVien();
            }
            else if (columnName == "colResetPass")
            {
                if (MessageBox.Show("Reset mật khẩu nhân viên này về '123'?",
                                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var nv = db.NhanViens.SingleOrDefault(x => x.MaNV == maNV);
                    if (nv != null)
                    {
                        nv.MatKhau = "123";
                        db.SaveChanges();
                        MessageBox.Show("Đã reset mật khẩu về 123!", "Thông báo");
                    }
                }
            }
            else if (columnName == "colXoa")
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?",
                                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var nv = db.NhanViens.SingleOrDefault(x => x.MaNV == maNV);
                    if (nv != null)
                    {
                        db.NhanViens.Remove(nv);
                        db.SaveChanges();
                        MessageBox.Show("Đã xóa nhân viên!");
                        LoadNhanVien();
                    }
                }
            }
        }

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            frmAddNV f = new frmAddNV();
            f.ShowDialog();
            LoadNhanVien();
        }

        private void lblQuanLyNhanVien_Click(object sender, EventArgs e)
        {

        }
        private void UC_QuanLyNhanVien_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadNhanVien();
        }
        private void SetupDataGridView()
        {
            databaseNhanVien.AutoGenerateColumns = false;

            colMaNV.DataPropertyName = "MaNV";
            colTenNV.DataPropertyName = "TenNV";
            colSDT.DataPropertyName = "SDT";
            colDiaChi.DataPropertyName = "DiaChi";
            colChucVu.DataPropertyName = "ChucVu";
            colGioLam.DataPropertyName = "GioLam";
            colSoHD.DataPropertyName = "SoHoaDon";
            colTrangThai.DataPropertyName = "TrangThai";
            colSua.Text = "✎";
            colSua.UseColumnTextForButtonValue = true;

            colResetPass.Text = "↺";
            colResetPass.UseColumnTextForButtonValue = true;

            colXoa.Text = "🗑";
            colXoa.UseColumnTextForButtonValue = true;
        }

        // Load dữ liệu nhân viên
        private void LoadNhanVien()
        {
            using (var db = new QuanLyCafeNew()) // Tạo context mới mỗi lần
            {
                var ds = db.NhanViens
                    .ToList()
                    .Select(nv => new
                    {
                        nv.MaNV,
                        nv.TenNV,
                        nv.SDT,
                        nv.DiaChi,
                        nv.ChucVu,
                        GioLam = $"{nv.GioBatDau:hh\\:mm} - {nv.GioKetThuc:hh\\:mm}",
                        nv.SoHoaDon,
                        nv.TrangThai
                    })
                    .ToList();

                databaseNhanVien.DataSource = null;
                databaseNhanVien.AutoGenerateColumns = false;
                databaseNhanVien.DataSource = ds;
            }
        }
    }
}
