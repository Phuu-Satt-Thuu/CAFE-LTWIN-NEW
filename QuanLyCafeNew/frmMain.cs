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
    public partial class frmMain : Form
    {
        private string _tenDangNhap;
        ToolStripMenuItem currentMenu = null;

        public frmMain(string tenDangNhap)
        {
            InitializeComponent();
            _tenDangNhap = tenDangNhap;
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadUserControl(UserControl uc)
        {
            pnlMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(uc);
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            
            LoadUserControl(new UC_QuanLyNhanVien());

            

            // Chọn mặc định "Quản lý nhân viên"
            SelectMenu(mnuNhanVien);
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            SelectMenu(mnuNhanVien);
            LoadUserControl(new UC_QuanLyNhanVien());
        }

        private void mnuSanPham_Click(object sender, EventArgs e)
        {
            SelectMenu(mnuSanPham);
            LoadUserControl(new UC_QuanLySanPham());
        }

        private void lblNameAdmin_Click(object sender, EventArgs e)
        {

        }

        private void lblDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất không?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Ẩn form hiện tại
                this.Hide();

                // Mở lại form lựa chọn đăng nhập
                LuaChonDangNhap f = new LuaChonDangNhap();
                f.Show();

                // Đóng form chính sau khi mở lại form chọn đăng nhập
                this.Close();
            }
        }
        private void SelectMenu(ToolStripMenuItem menu)
        {
            // Reset lại menu cũ nếu có
            if (currentMenu != null)
            {
                currentMenu.BackColor = Color.DarkRed;
                currentMenu.ForeColor = Color.White;
            }

            // Đánh dấu menu hiện tại
            currentMenu = menu;
            currentMenu.BackColor = Color.LightBlue;
            currentMenu.ForeColor = Color.Black;

            // Xử lý theo tên menu
            switch (menu.Name)
            {
                case "mnuNhanVien":
                    LoadUserControl(new UC_QuanLyNhanVien());
                    break;

                case "mnuSanPham":
                    LoadUserControl(new UC_QuanLySanPham());
                    break;

                    // thêm các mục khác nếu có
            }
        }

        private void splitContainer2_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }
    }
}
