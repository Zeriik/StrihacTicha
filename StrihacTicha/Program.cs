using System;
using System.Windows.Forms;

namespace StrihacTicha
{
    internal static class Program
    {
        // Spustenie aplikácie
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Pri nečakanej chybe sa zobrazí správa namiesto pádu aplikácie
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (odosielatel, chyba) =>
            {
                MessageBox.Show("Nastala nečakaná chyba:\n\n" + chyba.Exception.Message,
                    "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            Application.Run(new HlavneOkno());
        }
    }
}
