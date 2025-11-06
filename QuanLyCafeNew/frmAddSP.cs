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
    public partial class frmAddSP : Form
    {
        QuanLyCafeNew db = new QuanLyCafeNew();
        string imagePath = "";
        public frmAddSP()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                DoUong sp = new DoUong();

                sp.MaDU = "DU" + DateTime.Now.Ticks.ToString();
                sp.TenDU = txtAddNameSP.Text;
                sp.MaLoai = cbBoxAddLoaiSP.SelectedValue.ToString();
                sp.DonGia = (decimal)nbRicAddGiaSP.Value;
                sp.SizeSP = txtAddSize.Text;
                sp.TonKhoSP = (int)nbRicAddTonKho.Value;
                sp.DaBanSP = 0;
                sp.TrangThaiSP = cbBoxAddTrangThaiSP.SelectedItem.ToString();
                sp.HinhAnh = imagePath;


                db.DoUongs.Add(sp);
                db.SaveChanges();

                MessageBox.Show("Thêm sản phẩm thành công!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picAddImgSP_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                picAddImgSP.Image = Image.FromFile(imagePath);
            }
        }

        private void frmAddSP_Load(object sender, EventArgs e)
        {
            cbBoxAddLoaiSP.DataSource = db.LoaiDoUongs.ToList();
            cbBoxAddLoaiSP.DisplayMember = "TenLoai";  // Hiển thị tên loại cho admin chọn
            cbBoxAddLoaiSP.ValueMember = "MaLoai";     // Lưu mã loại vào DB khi lưu

            cbBoxAddTrangThaiSP.SelectedIndex = 0;
        }
    }
}
