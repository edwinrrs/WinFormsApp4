using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form1
    {
        double altura, largo, ancho;
        double den_organico, den_inorganico, den_reci, den_biosani;
        double horas_calcul;


        string rutaAjustes = Path.Combine(Application.StartupPath, "ajustes.txt");
        
        private bool guardarcambios()
        {
            if (double.TryParse(textBox1.Text, out double a) &&
                double.TryParse(textBox2.Text, out double l) &&
                double.TryParse(textBox3.Text, out double an) &&
                double.TryParse(textBox4.Text, out double dReci) &&
                double.TryParse(textBox5.Text, out double dInorg) &&
                double.TryParse(textBox6.Text, out double dOrg) &&
                double.TryParse(textBox7.Text, out double dBio) &&
                double.TryParse(textBox8.Text, out double horas))
            {
                altura = a;
                largo = l;
                ancho = an;
                den_reci = dReci;
                den_inorganico = dInorg;
                den_organico = dOrg;
                den_biosani = dBio;
                horas_calcul = horas;

                if (guardarEnArchivo())
                {
                    MessageBox.Show("SE GUARDARON LOS CAMBIOS CORRECTAMENTE");
                    return true;
                }
                return false;
            }

            MessageBox.Show("VERIFIQUE SI LOS DATOS INTRODUCIDOS EN LOS CAMPOS SON LETRAS Y NÚMEROS");
            return false;
        }

        private bool guardarEnArchivo()
        {
            try
            {
                double[] valores = { altura, largo, ancho, den_organico,
                                     den_inorganico, den_reci, den_biosani, horas_calcul };

                // InvariantCulture: siempre punto decimal en el archivo
                string linea = string.Join(";", valores.Select(v => v.ToString(CultureInfo.InvariantCulture)));
                File.WriteAllText(rutaAjustes, linea);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO SE PUDO GUARDAR EL ARCHIVO: " + ex.Message);
                return false;
            }
        }

        private void cargarajustes()
        {
            try
            {
                if (!File.Exists(rutaAjustes)) return;   
                string[] partes = File.ReadAllText(rutaAjustes).Split(';');
                if (partes.Length != 8) return;

                double[] v = new double[8];
                for (int i = 0; i < 8; i++)
                {
                    if (!double.TryParse(partes[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]))
                        return;   
                }

                altura = v[0];
                largo = v[1];
                ancho = v[2];
                den_organico = v[3];
                den_inorganico = v[4];
                den_reci = v[5];
                den_biosani = v[6];
                horas_calcul = v[7];

                textBox1.Text = altura.ToString();
                textBox2.Text = largo.ToString();
                textBox3.Text = ancho.ToString();
                textBox4.Text = den_reci.ToString();
                textBox5.Text = den_inorganico.ToString();
                textBox6.Text = den_organico.ToString();
                textBox7.Text = den_biosani.ToString();
                textBox8.Text = horas_calcul.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO SE PUDIERON CARGAR LOS AJUSTES: " + ex.Message);
            }
        }
    }
}