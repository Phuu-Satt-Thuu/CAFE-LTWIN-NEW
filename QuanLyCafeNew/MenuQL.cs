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
	public partial class MenuQL : Form
	{
		public MenuQL()
		{
			InitializeComponent();
		}

		private void btnQLKhachHang_Click(object sender, EventArgs e)
		{
			var f = new QLKhachHang();
			f.ShowDialog();
		}

		private void btnQLVoucher_Click(object sender, EventArgs e)
		{
			var f = new QLVoucher();
			f.ShowDialog();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
