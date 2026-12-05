using System;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form1
    {
        private void borrar_contenedores()
        {
            string ruta = Path.Combine(Application.StartupPath, "contenedores.txt");

            if (!File.Exists(ruta))
            {
                MessageBox.Show("NO HAY CONTENEDORES REGISTRADOS", "Contenedores",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres borrar todos los contenedores?",
                "Confirmar borrado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                File.WriteAllText(ruta, string.Empty);  

                MessageBox.Show("Contenedores borrados",
                                "Contenedores", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO SE PUDO BORRAR: " + ex.Message);
            }
        }
    }
}