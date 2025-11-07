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
                string tenChuanHoa = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                    .ToTitleCase(txtEditNameSP.Text.Trim().ToLower());
                string selectedSize = "";
                if (checkSizeS.Checked) selectedSize = "S";
                else if (checkSizeM.Checked) selectedSize = "M";
                else if (checkSizeL.Checked) selectedSize = "L";

                if (string.IsNullOrEmpty(selectedSize))
                {
                    MessageBox.Show("Vui lòng chọn size sản phẩm!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                sp.TenDU = txtEditNameSP.Text;
                sp.MaLoai = cbBoxEditLoaiSP.SelectedValue.ToString();
                sp.DonGia = nbRicEditGiaSP.Value;
                sp.SizeSP = selectedSize;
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


        private void frmEditSP_Load(object sender, EventArgs e)
        {
            cbBoxEditLoaiSP.DataSource = db.LoaiDoUongs.ToList();
            cbBoxEditLoaiSP.DisplayMember = "TenLoai";
            cbBoxEditLoaiSP.ValueMember = "MaLoai";

            var sp = db.DoUongs.FirstOrDefault(x => x.MaDU == maDU);
            if (sp != null)
            {
                txtEditMaSP.Text = sp.MaDU;
                txtEditNameSP.Text = sp.TenDU;
                nbRicEditGiaSP.Value = (decimal)sp.DonGia;
                nbRicEditTonKho.Value = sp.TonKhoSP ?? 0;
                nbRicEditDaBanSP.Value = sp.DaBanSP ?? 0;
                cbBoxEditLoaiSP.SelectedValue = sp.MaLoai;
                cbBoxEditTrangThaiSP.Text = sp.TrangThaiSP;
                imagePath = sp.HinhAnh;
                checkSizeS.Checked = sp.SizeSP == "S";
                checkSizeM.Checked = sp.SizeSP == "M";
                checkSizeL.Checked = sp.SizeSP == "L";

                nbRicEditGiaSP.Enabled = true;

                if (!string.IsNullOrEmpty(sp.HinhAnh) && File.Exists(sp.HinhAnh))
                    picEditImgSP.Image = Image.FromFile(sp.HinhAnh);
            }
        }

        private void txtAddMaSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDaBanSP_Click(object sender, EventArgs e)
        {

        }

        private void nbRicAddGiaSP3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSize3_TextChanged(object sender, EventArgs e)
        {

        }

        private void nbRicAddGiaSP2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSize2_TextChanged(object sender, EventArgs e)
        {

        }

        private void nbRicEditDaBanSP_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void picEditImgSP_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                picEditImgSP.Image = Image.FromFile(imagePath);
            }
        }

        private void cbBoxEditTrangThaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void nbRicEditGiaSP_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cbBoxEditLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nbRicEditTonKho_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtEditSize_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtEditNameSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void lblFrmEditSP_Click(object sender, EventArgs e)
        {

        }

        private void lblL_Click(object sender, EventArgs e)
        {

        }

        private void lblM_Click(object sender, EventArgs e)
        {

        }

        private void lblSizeS_Click(object sender, EventArgs e)
        {

        }

        private void checkSizeL_CheckedChanged(object sender, EventArgs e)
        {
            if (checkSizeL.Checked)
            {
                checkSizeS.Checked = false;
                checkSizeM.Checked = false;
                nbRicEditGiaSP.Enabled = true;
            }
            else if (!checkSizeS.Checked && !checkSizeM.Checked)
            {
                nbRicEditGiaSP.Enabled = false;
                nbRicEditGiaSP.Value = 0;
            }
        }

        private void checkSizeM_CheckedChanged(object sender, EventArgs e)
        {
            if (checkSizeM.Checked)
            {
                checkSizeS.Checked = false;
                checkSizeL.Checked = false;
                nbRicEditGiaSP.Enabled = true;
            }
            else if (!checkSizeS.Checked && !checkSizeL.Checked)
            {
                nbRicEditGiaSP.Enabled = false;
                nbRicEditGiaSP.Value = 0;
            }
        }

        private void checkSizeS_CheckedChanged(object sender, EventArgs e)
        {
            if (checkSizeS.Checked)
            {
                checkSizeM.Checked = false;
                checkSizeL.Checked = false;
                nbRicEditGiaSP.Enabled = true;
            }
            else if (!checkSizeM.Checked && !checkSizeL.Checked)
            {
                nbRicEditGiaSP.Enabled = false;
                nbRicEditGiaSP.Value = 0;
            }
        }
    }
}
