using DiseñadorDeFormularios;
using System;
using System.Windows.Forms;

namespace DiseñoFormularios
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMenu());
        }
    }
}

