using System;
using System.Windows.Forms;
using quanlynhatrothongminh.GUI;

namespace quanlynhatrothongminh
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                frmDangNhap fLogin = new frmDangNhap();
                if (fLogin.ShowDialog() != DialogResult.OK)
                    break;

                frmMain fMain = new frmMain();
                Application.Run(fMain);

                if (!fMain.IsLogout)
                    break;
            }
        }
    }
}