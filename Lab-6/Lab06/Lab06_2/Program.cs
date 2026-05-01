using System;
using System.Windows.Forms;

namespace Lab06_2
{
    static class Program
    {
        // Точка входу в застосунок
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new fMain());
        }
    }
}
