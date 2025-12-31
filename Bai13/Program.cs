using Example13.Presentation;
using System;
using System.Windows.Forms;

namespace Example13
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new IntroForm());  // Chạy IntroForm thay vì Form1
        }
    }
}
