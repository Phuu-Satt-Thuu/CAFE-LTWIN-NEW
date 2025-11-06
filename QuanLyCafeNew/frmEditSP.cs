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
    public partial class frmEditSP : Form
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        string imagePath = "";
        string maDU;
        public frmEditSP(string ma)
        {
            InitializeComponent();
            this.maDU = ma;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var sp = db.DoUongs.FirstOrDefault(x => x.MaDU == maDU);
            if (sp != null)
            {
                sp.TenDU = txtEditNameSP.Text;
                sp.MaLoai = cbBoxEditLoaiSP.SelectedValue.ToString();
                sp.DonGia = (decimal)nbRicEditGiaSP.Value;
                sp.SizeSP = txtEditSize.Text;
                sp.TonKhoSP = (int)nbRicEditTonKho.Value;
                sp.DaBanSP = (int)nbRicEditDaBanSP.Value;
                sp.TrangThaiSP = cbBoxEditTrangThaiSP.Text;
                sp.HinhAnh = imagePath;

                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công!");
                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picEditImgSP_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                picEditImgSP.Image = Image.FromFile(imagePath);
            }
        }

        private void frmEditSP_Load(object sender, EventArgs e)
        {
            cbBoxEditLoaiSP.DataSource = db.LoaiDoUongs.ToList();
            cbBoxEditLoaiSP.DisplayMember = "TenLoai";
            cbBoxEditLoaiSP.ValueMember = "MaLoai";

            var sp = db.DoUongs.FirstOrDefault(x => x.MaDU == maDU);
            if (sp != null)
            {
                txtEditNameSP.Text = sp.TenDU;
                txtEditSize.Text = sp.SizeSP;
                nbRicEditGiaSP.Value = (decimal)sp.DonGia;
                nbRicEditTonKho.Value = sp.TonKhoSP ?? 0;
                nbRicEditDaBanSP.Value = sp.DaBanSP ?? 0;
                cbBoxEditLoaiSP.SelectedValue = sp.MaLoai;
                cbBoxEditTrangThaiSP.Text = sp.TrangThaiSP;
                imagePath = sp.HinhAnh;

                if (!string.IsNullOrEmpty(sp.HinhAnh) && File.Exists(sp.HinhAnh))
                    picEditImgSP.Image = Image.FromFile(sp.HinhAnh);
            }
        }
    }
}
