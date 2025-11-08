using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;  // <-- Thêm dòng này để sửa lỗi 'ConfigurationManager'
using System.Data.SqlClient; // <-- Thêm dòng này để sửa lỗi 'SqlConnection'

namespace QuanLyCafeNew
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                string connString = ConfigurationManager.ConnectionStrings["QuanLyCafeNew"].ConnectionString;
                Console.WriteLine(connString);
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    MessageBox.Show("Kiểm tra kết nối trực tiếp THÀNH CÔNG!");
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiểm tra kết nối trực tiếp THẤT BẠI: \n" + ex.Message);
                Application.Exit();
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LuaChonDangNhap());
        }
    }
}
