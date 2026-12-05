using WinFormsApp4;

namespace RutaCircular   // deja el nombre que ya tengas, no lo cambies
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var login = new login())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;   // si cierra el login con la X, el programa termina
            }

            Application.Run(new Form1());
        }
    }
}