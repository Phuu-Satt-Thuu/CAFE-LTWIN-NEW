using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCafeNew
{
    public partial class UC_QuanLySanPham : UserControl
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        Bitmap memoryImage;

        public UC_QuanLySanPham()
        {
            InitializeComponent();
        }
        private void LoadSanPham()
        {
            using (var db = new QuanLyCafeNew())
            {
                var ds = db.DoUongs
                    .Join(db.LoaiDoUongs, sp => sp.MaLoai, loai => loai.MaLoai, (sp, loai) => new
                    {
                        sp.MaDU,
                        sp.TenDU,
                        sp.SizeSP,
                        sp.DonGia,
                        sp.HinhAnh,
                        sp.TonKhoSP,
                        sp.DaBanSP,
                        sp.TrangThaiSP,
                        loai.MaLoai,
                        loai.TenLoai
                    })
                    .ToList()
                    .Select(sp => new
                    {


                        sp.MaDU,
                        sp.TenDU,
                        sp.SizeSP,
                        sp.DonGia,
                        sp.TonKhoSP,
                        sp.DaBanSP,
                        sp.TrangThaiSP,
                        sp.TenLoai,
                        sp.MaLoai,
                        HinhAnh = (!string.IsNullOrEmpty(sp.HinhAnh) && File.Exists(sp.HinhAnh))
                            ? Image.FromFile(sp.HinhAnh)
                            : new Bitmap(1, 1)
                    })
                    .ToList();

                databaseSP.DataSource = null;
                databaseSP.AutoGenerateColumns = false;
                databaseSP.DataSource = ds;

                var colSize = databaseSP.Columns["colSize"] as DataGridViewComboBoxColumn;
                if (colSize != null)
                {
                    colSize.Items.Clear();
                    colSize.Items.AddRange("S", "M", "L");
                }
            }
        }


        private void UC_QuanLySanPham_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadSanPham();

            databaseSP.DataError += (s, ev) => { ev.ThrowException = false; };
        }

        private void SetupDataGridView()
        {
            databaseSP.AutoGenerateColumns = false;

            if (!(colImgSP is DataGridViewImageColumn))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "colImgSP";
                imgCol.HeaderText = "Hình ảnh";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.DataPropertyName = "HinhAnh";
                databaseSP.Columns.Add(imgCol);
            }
            else
            {
                ((DataGridViewImageColumn)colImgSP).ImageLayout = DataGridViewImageCellLayout.Zoom;
            }
            colImgSP.DataPropertyName = "HinhAnh";
            colMaSP.DataPropertyName = "MaDU";
            colTenSP.DataPropertyName = "TenDU";
            colMaLoai.DataPropertyName = "MaLoai";
            colTenLoaiSP.DataPropertyName = "TenLoai";
            colSize.DataPropertyName = "SizeSP";
            colDonGia.DataPropertyName = "DonGia";
            colTonKho.DataPropertyName = "TonKhoSP";
            colDaBan.DataPropertyName = "DaBanSP";
            colTrangThaiSP.DataPropertyName = "TrangThaiSP";

            colSua.Text = "✎";
            colSua.UseColumnTextForButtonValue = true;

            colAn.Text = "👁";
            colAn.UseColumnTextForButtonValue = true;

            colXoa.Text = "🗑";
            colXoa.UseColumnTextForButtonValue = true;
        }

        private void databaseSP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            
            string columnName = databaseSP.Columns[e.ColumnIndex].Name;
            string maSP = databaseSP.Rows[e.RowIndex].Cells["colMaSP"].Value?.ToString();

            if (string.IsNullOrEmpty(maSP)) return;

            DataGridViewRow row = databaseSP.Rows[e.RowIndex];
            bool isHidden = row.Tag != null && row.Tag.ToString() == "An";
            if (columnName == "colAn")
            {
                //DataGridViewRow row = databaseSP.Rows[e.RowIndex];
                if (!isHidden)
                {
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                    row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    row.Tag = "An";

                    foreach (DataGridViewCell cell in row.Cells)
                        cell.ReadOnly = true; // khóa toàn bộ cell

                    row.Cells["colSua"].Style.BackColor = Color.DarkGray;
                    row.Cells["colXoa"].Style.BackColor = Color.DarkGray;
                    row.Cells["colAn"].ReadOnly = false; // cho phép bấm lại để bỏ ẩn

                    MessageBox.Show("Sản phẩm đã được ẩn tạm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                    row.Tag = null;

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        cell.ReadOnly = false;
                    }
                    row.Cells["colSua"].Style.BackColor = Color.White;
                    row.Cells["colXoa"].Style.BackColor = Color.White;
                    MessageBox.Show("Đã bỏ ẩn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (columnName == "colSua")
            {
                if(!isHidden)
                {
                    frmEditSP f = new frmEditSP(maSP);
                    f.ShowDialog();
                    LoadSanPham();
                }
                else
                {
                    MessageBox.Show("Sản phẩm này đang bị ẩn, không thể sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (columnName == "colXoa")
            {
                if (!isHidden)
                {
                    frmEditSP f = new frmEditSP(maSP);
                    f.ShowDialog();
                    LoadSanPham();
                }
                if (databaseSP.Rows[e.RowIndex].Tag != null && databaseSP.Rows[e.RowIndex].Tag.ToString() == "An")
                {
                    MessageBox.Show("Không thể xóa khi sản phẩm đang bị ẩn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?",
                                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var sp = db.DoUongs.SingleOrDefault(x => x.MaDU == maSP);
                    if (sp != null)
                    {
                        db.DoUongs.Remove(sp);
                        db.SaveChanges();
                        MessageBox.Show("Đã xóa sản phẩm!");
                        LoadSanPham();
                    }
                }
            }
        }
        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            frmAddSP frm = new frmAddSP();
            frm.ShowDialog();
            LoadSanPham();
        }

        private void cbBoxFillSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocSanPham();
        }

        private void txtSearchSP_TextChanged(object sender, EventArgs e)
        {
            LocSanPham();
        }
        private void LocSanPham()
        {
            string keyword = txtSearchSP.Text.Trim().ToLower();
            string filter = cbBoxFillSP.SelectedItem?.ToString();

            using (var db = new QuanLyCafeNew())
            {
                var ds = db.DoUongs
                    .Join(db.LoaiDoUongs, sp => sp.MaLoai, loai => loai.MaLoai, (sp, loai) => new
                    {
                        sp.MaDU,
                        sp.TenDU,
                        sp.SizeSP,
                        sp.DonGia,
                        sp.TonKhoSP,
                        sp.DaBanSP,
                        sp.TrangThaiSP,
                        loai.TenLoai,
                        loai.MaLoai,
                        sp.HinhAnh
                    })
                    .ToList()
                    .Select(sp => new
                    {
                        sp.MaDU,
                        sp.TenDU,
                        sp.SizeSP,
                        sp.DonGia,
                        sp.TonKhoSP,
                        sp.DaBanSP,
                        sp.TrangThaiSP,
                        sp.TenLoai,
                        sp.MaLoai,
                        HinhAnh = (!string.IsNullOrEmpty(sp.HinhAnh) && File.Exists(sp.HinhAnh))
                            ? Image.FromFile(sp.HinhAnh)
                            : new Bitmap(1, 1)
                    })
                    .ToList();

                // Nếu có nhập từ khóa thì lọc theo loại được chọn
                if (!string.IsNullOrEmpty(keyword))
                {
                    if (string.IsNullOrEmpty(filter) || filter == "Tất cả")
                    {
                        // Không lọc -> tìm trong tất cả các trường
                        ds = ds.Where(x =>
                            x.MaDU.ToLower().Contains(keyword) ||
                            x.TenDU.ToLower().Contains(keyword) ||
                            x.MaLoai.ToLower().Contains(keyword) ||
                            x.TenLoai.ToLower().Contains(keyword) ||
                            x.SizeSP.ToLower().Contains(keyword) ||
                            x.TrangThaiSP.ToLower().Contains(keyword)
                        ).ToList();
                    }
                    else if (filter == "Mã SP")
                    {
                        ds = ds.Where(x => x.MaDU.ToLower().Contains(keyword)).ToList();
                    }
                    else if (filter == "Tên sản phẩm")
                    {
                        ds = ds.Where(x => x.TenDU.ToLower().Contains(keyword)).ToList();
                    }
                    else if (filter == "Mã loại")
                    {
                        ds = ds.Where(x => x.MaLoai.ToLower().Contains(keyword)).ToList();
                    }
                    else if (filter == "Loại sản phẩm")
                    {
                        ds = ds.Where(x => x.TenLoai.ToLower().Contains(keyword)).ToList();
                    }
                    else if (filter == "Size")
                    {
                        ds = ds.Where(x => x.SizeSP.ToLower().Contains(keyword)).ToList();
                    }
                    else if (filter == "Trạng thái")
                    {
                        ds = ds.Where(x => x.TrangThaiSP.ToLower().Contains(keyword)).ToList();
                    }
                }

                databaseSP.DataSource = null;
                databaseSP.AutoGenerateColumns = false;
                databaseSP.DataSource = ds;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PrintDataGridView();
        }
        private void PrintDataGridView()
        {
            // Lưu kích thước ban đầu
            int height = databaseSP.Height;

            // Tăng chiều cao để hiển thị toàn bộ hàng
            databaseSP.Height = databaseSP.RowCount * databaseSP.RowTemplate.Height + databaseSP.ColumnHeadersHeight;

            // Tạo bitmap chứa toàn bộ DataGridView
            memoryImage = new Bitmap(databaseSP.Width, databaseSP.Height);
            databaseSP.DrawToBitmap(memoryImage, new Rectangle(0, 0, databaseSP.Width, databaseSP.Height));

            // Khôi phục lại chiều cao
            databaseSP.Height = height;

            // Mở hộp thoại in
            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // In bitmap ra trang giấy
            e.Graphics.DrawImage(memoryImage, 0, 0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Form parentForm = this.FindForm();

                if (parentForm != null)
                {
                    parentForm.Hide();
                    LuaChonDangNhap f = new LuaChonDangNhap();
                    f.Show();
                    f.FormClosed += (s, args) => parentForm.Close();
                }
            }
        }
    }
}
