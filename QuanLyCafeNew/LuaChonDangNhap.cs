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
    public partial class LuaChonDangNhap : Form
    {
        public LuaChonDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhapQuanLy_Click(object sender, EventArgs e)
        {
            DangNhapQuanLy frm = new DangNhapQuanLy();
            frm.ShowDialog();
        }

        private void btnDangNhapNhanVien_Click(object sender, EventArgs e)
        {
            DangNhapNhanVien frm = new DangNhapNhanVien();
            frm.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Nếu chọn Yes thì thoát hẳn chương trình
                Application.Exit();
            }
            else
            {

            }
        }
    }
}
