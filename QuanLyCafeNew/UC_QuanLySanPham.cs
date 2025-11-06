using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace QuanLyCafeNew
{
    public partial class UC_QuanLySanPham : UserControl
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        public UC_QuanLySanPham()
        {
            InitializeComponent();
        }
        private void LoadSanPham()
        {
            fLayoutSanPham.Controls.Clear();

            var listSP = from sp in db.DoUongs
                         join loai in db.LoaiDoUongs on sp.MaLoai equals loai.MaLoai
                         select new
                         {
                             sp.MaDU,
                             sp.TenDU,
                             sp.DonGia,
                             sp.HinhAnh,
                             sp.SizeSP,
                             sp.TonKhoSP,
                             sp.DaBanSP,
                             sp.TrangThaiSP,
                             loai.TenLoai
                         };

            foreach (var item in listSP)
            {
                Panel pnl = ClonePanel(pnlTheSanPham);

                ((Label)pnl.Controls["lblTenSP"]).Text = item.TenDU;
                ((Label)pnl.Controls["lblTenDanhMuc"]).Text = item.TenLoai;
                ((Label)pnl.Controls["lblSizeDetail"]).Text = item.SizeSP;
                ((Label)pnl.Controls["lblTonKhoCount"]).Text = item.TonKhoSP?.ToString() ?? "0";
                ((Label)pnl.Controls["lblSLBanSP"]).Text = item.DaBanSP?.ToString() ?? "0";
                ((Label)pnl.Controls["lblGia"]).Text = (item.DonGia ?? 0).ToString("N0") + " đ";
                Label lblTrangThai = (Label)pnl.Controls["lblTrangThai"];
                lblTrangThai.Text = item.TrangThaiSP ?? "Không xác định";
                lblTrangThai.AutoSize = false;
                lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;
                lblTrangThai.BackColor = item.TrangThaiSP == "Đang bán" ? Color.LightGreen : Color.LightCoral;
                lblTrangThai.ForeColor = item.TrangThaiSP == "Đang bán" ? Color.DarkGreen : Color.DarkRed;

                PictureBox pic = (PictureBox)pnl.Controls["pictureBox1"];
                if (!string.IsNullOrEmpty(item.HinhAnh) && File.Exists(item.HinhAnh))
                    pic.Image = Image.FromFile(item.HinhAnh);
                else
                    pic.Image = Properties.Resources.cafe;

                Button btnEdit = (Button)pnl.Controls["btnEditSP"];
                btnEdit.Click += (s, e) => EditSanPham(item.MaDU);

                Button btnDelete = (Button)pnl.Controls["btnDelSP"];
                btnDelete.Click += (s, e) => DeleteSanPham(item.MaDU);

                Button btnPause = (Button)pnl.Controls["btnPauseSP"];
                btnPause.Click += (s, e) => ToggleTrangThai(item.MaDU);

                Button btnEye = (Button)pnl.Controls["btnEyeSP"];
                if (item.TrangThaiSP == "Ẩn")
                {
                    btnEye.BackColor = Color.LightGray;
                }
                else
                {
                    btnEye.BackColor = Color.Transparent;
                }
                btnEye.Click += (s, e) => ToggleHidden(item.MaDU);
                bool isHidden = item.TrangThaiSP == "Ẩn";
                ApplyHiddenStyle(pnl, isHidden);

                pnl.Visible = true;
                fLayoutSanPham.Controls.Add(pnl);
            }
        }
        private Panel ClonePanel(Panel original)
        {
            Panel clone = new Panel
            {
                Size = original.Size,
                BorderStyle = original.BorderStyle,
                BackColor = original.BackColor,
                Margin = original.Margin,
                Padding = original.Padding
            };

            foreach (Control ctrl in original.Controls)
            {
                Control copy = null;

                if (ctrl is Label lbl)
                {
                    copy = new Label
                    {
                        Name = lbl.Name,
                        Text = lbl.Text,
                        Font = lbl.Font,
                        ForeColor = lbl.ForeColor,
                        BackColor = lbl.BackColor,
                        AutoSize = lbl.AutoSize,
                        Size = lbl.Size,
                        Location = lbl.Location,
                        TextAlign = lbl.TextAlign
                    };
                    copy.AutoSize = false;
                }
                else if (ctrl is PictureBox pic)
                {
                    copy = new PictureBox
                    {
                        Name = pic.Name,
                        Size = pic.Size,
                        Location = pic.Location,
                        SizeMode = pic.SizeMode,
                        Image = pic.Image, // Giữ lại hình gốc
                        BorderStyle = pic.BorderStyle,
                        BackColor = pic.BackColor
                    };
                }
                else if (ctrl is Button btn)
                {
                    copy = new Button
                    {
                        Name = btn.Name,
                        Text = "",
                        Font = btn.Font,
                        Size = btn.Size,
                        Location = btn.Location,
                        BackColor = btn.BackColor,
                        ForeColor = btn.ForeColor,
                        FlatStyle = btn.FlatStyle,
                        Image = btn.Image,
                        BackgroundImage = btn.BackgroundImage,
                        BackgroundImageLayout = btn.BackgroundImageLayout,
                        ImageAlign = btn.ImageAlign,
                        TextAlign = btn.TextAlign,
                        Cursor = btn.Cursor
                    };
                    ((Button)copy).FlatAppearance.BorderSize = 0;
                    ((Button)copy).FlatAppearance.MouseDownBackColor = Color.Transparent;
                    ((Button)copy).FlatAppearance.MouseOverBackColor = Color.Transparent;
                }
                if (copy != null)
                    clone.Controls.Add(copy);
            }

            return clone;
        }
        private void EditSanPham(string maDU)
        {
            frmEditSP frm = new frmEditSP(maDU);
            frm.FormClosed += (s, e) => LoadSanPham();
            frm.ShowDialog();
        }

        private void DeleteSanPham(string maDU)
        {
            if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var sp = db.DoUongs.FirstOrDefault(x => x.MaDU == maDU);
                if (sp != null)
                {
                    db.DoUongs.Remove(sp);
                    db.SaveChanges();
                    LoadSanPham();
                }
            }
        }

        private void ToggleTrangThai(string maDU)
        {
            var sp = db.DoUongs.FirstOrDefault(x => x.MaDU == maDU);
            if (sp != null)
            {
                sp.TrangThaiSP = sp.TrangThaiSP == "Đang bán" ? "Ngừng bán" : "Đang bán";
                db.SaveChanges();
                LoadSanPham();
            }
        }
        private void ToggleHidden(string maDU)
        {
            var sp = db.DoUongs.FirstOrDefault(x => x.MaDU == maDU);
            if (sp != null)
            {
                sp.TrangThaiSP = (sp.TrangThaiSP == "Ẩn") ? "Đang bán" : "Ẩn";
                db.SaveChanges();
                LoadSanPham();
            }
        }

        private void UC_QuanLySanPham_Load(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            frmAddSP frm = new frmAddSP();
            frm.FormClosed += (s, ev) => LoadSanPham();
            frm.ShowDialog();
        }
        private void ApplyHiddenStyle(Panel pnl, bool hidden)
        {
            foreach (Control c in pnl.Controls)
            {
                // Giữ nút eye luôn có thể click để bật lại
                if (c.Name == "btnEyeSP")
                {
                    c.Enabled = true;
                    continue;
                }

                // Các control khác bị disable để trông "mờ"
                c.Enabled = !hidden;
            }
            if (hidden)
            {
                pnl.BackColor = Color.FromArgb(240, 240, 240);
                foreach (Control c in pnl.Controls.OfType<Label>())
                    c.ForeColor = Color.Gray;
            }
            else
            {
                pnl.BackColor = pnlTheSanPham.BackColor;
                foreach (Control c in pnl.Controls.OfType<Label>())
                    c.ForeColor = Color.Black;
            }
        }
    }
}
