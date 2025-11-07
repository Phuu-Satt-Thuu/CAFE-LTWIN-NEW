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
        string newMaSP = "";
        public frmAddSP()
        {
            InitializeComponent();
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
                string maSP = txtAddMaSP.Text.Trim();
                if (string.IsNullOrEmpty(maSP))
                {
                    MessageBox.Show("Vui lòng nhập mã sản phẩm!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (db.DoUongs.Any(d => d.MaDU == maSP))
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại! Vui lòng nhập mã khác.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string tenChuanHoa = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                    .ToTitleCase(txtAddNameSP.Text.Trim().ToLower());
                
                var selectedLoai = (LoaiDoUong)cbBoxAddLoaiSP.SelectedItem;
                string selectedSize = "";
                if (checkSizeS.Checked) selectedSize = "S";
                else if (checkSizeM.Checked) selectedSize = "M";
                else if (checkSizeL.Checked) selectedSize = "L";

                if (string.IsNullOrEmpty(selectedSize))
                {
                    MessageBox.Show("Vui lòng chọn size cho sản phẩm!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DoUong sp = new DoUong
                {
                    // Gán vào đối tượng
                    MaDU = maSP,
                    TenDU = tenChuanHoa,
                    MaLoai = selectedLoai.MaLoai,
                    TonKhoSP = (int)nbRicAddTonKho.Value,
                    SizeSP = selectedSize,
                    DonGia = nbRicAddGiaSP.Value,
                    DaBanSP = 0,
                    TrangThaiSP = cbBoxAddTrangThaiSP.SelectedItem.ToString(),
                    HinhAnh = imagePath,

                };

                db.DoUongs.Add(sp);
                db.SaveChanges();

                MessageBox.Show("Thêm sản phẩm thành công!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message);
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

        private void frmAddSP_Load(object sender, EventArgs e)
        {
            cbBoxAddLoaiSP.DataSource = db.LoaiDoUongs.ToList();
            cbBoxAddLoaiSP.DisplayMember = "TenLoai";
            cbBoxAddLoaiSP.ValueMember = "MaLoai";

            cbBoxAddTrangThaiSP.SelectedIndex = 0;
            int count = db.DoUongs.Count();
            newMaSP = "SP" + (count + 1).ToString("D4");
            txtAddMaSP.Text = newMaSP;

            nbRicAddGiaSP.Enabled = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbBoxAddLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbBoxAddTrangThaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblTrangThaiSP_Click(object sender, EventArgs e)
        {

        }

        private void nbRicAddGiaSP_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblTitleGia_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleImgSP_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleSizeSP_Click(object sender, EventArgs e)
        {

        }

        private void lblTitleLoaiSP_Click(object sender, EventArgs e)
        {

        }

        private void txtAddNameSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTitleNameSP_Click(object sender, EventArgs e)
        {

        }

        private void lblFrmAddSP_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void nbRicAddTonKho_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblTitleTonKhoSP_Click(object sender, EventArgs e)
        {

        }

        private void nbRicAddGiaSP2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSize2_TextChanged(object sender, EventArgs e)
        {

        }

        private void nbRicAddGiaSP3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSize_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSize2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAddSize3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkSizeS_CheckedChanged(object sender, EventArgs e)
        {
            if (checkSizeS.Checked)
            {
                checkSizeM.Checked = false;
                checkSizeL.Checked = false;
                nbRicAddGiaSP.Enabled = true;
            }
            else if (!checkSizeM.Checked && !checkSizeL.Checked)
            {
                nbRicAddGiaSP.Enabled = false;
                nbRicAddGiaSP.Value = 0;
            }
        }

        private void checkSizeM_CheckedChanged(object sender, EventArgs e)
        {
            if (checkSizeM.Checked)
            {
                checkSizeS.Checked = false;
                checkSizeL.Checked = false;
                nbRicAddGiaSP.Enabled = true;
            }
            else if (!checkSizeS.Checked && !checkSizeL.Checked)
            {
                nbRicAddGiaSP.Enabled = false;
                nbRicAddGiaSP.Value = 0;
            }
        }

        private void checkSizeL_CheckedChanged(object sender, EventArgs e)
        {
            if (checkSizeL.Checked)
            {
                checkSizeS.Checked = false;
                checkSizeM.Checked = false;
                nbRicAddGiaSP.Enabled = true;
            }
            else if (!checkSizeS.Checked && !checkSizeM.Checked)
            {
                nbRicAddGiaSP.Enabled = false;
                nbRicAddGiaSP.Value = 0;
            }
        }
    }
}
