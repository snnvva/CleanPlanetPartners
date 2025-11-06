using System;
using System.Windows.Forms;

namespace CleanPlanetPartners
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем форму авторизации вместо главной формы
            Application.Run(new LoginForm());
        }
    }
}