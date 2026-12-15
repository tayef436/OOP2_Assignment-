using System;
using System.Windows.Forms;

namespace ShopEase
{
    internal static class Program
    {
        /// <summary>The main entry point. The program starts with the login form.</summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
