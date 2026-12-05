using System;
using System.Windows.Forms;

namespace WinFormsApp4
{
    [System.ComponentModel.DesignerCategory("Code")]
    public partial class Form1
    {
        private void aplicar_llenado(double v_org, double v_ino, double v_reci, double v_bio)
        {
            contadorcontenedores contador = new contadorcontenedores();
            if (!contador.Contar())
            {
                MessageBox.Show("NO HAY CONTENEDORES REGISTRADOS");
                return;
            }

            int cant_verdes = contador.Verdes;
            int cant_rojos = contador.Rojos;
            int cant_blancos = contador.Blancos;
            int cant_negros = contador.Negros;

            double capacidad = (altura * largo * ancho)/1000; 
            if (capacidad <= 0)
            {
                MessageBox.Show("LA CAPACIDAD DEL CONTENEDOR DEBE SER MAYOR A 0");
                return;
            }

            try
            {
                llenadocontenedores llenador = new llenadocontenedores();

                double llenado_org = llenador.Sumar(-8323200, v_org, cant_verdes, capacidad);
                double llenado_ino = llenador.Sumar(-16777216, v_ino, cant_negros, capacidad);
                double llenado_reci = llenador.Sumar(-1, v_reci, cant_blancos, capacidad);
                double llenado_bio = llenador.Sumar(-16192, v_bio, cant_rojos, capacidad);

                MessageBox.Show("LLENADO ACTUALIZADO EN contenedores.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO SE PUDO ACTUALIZAR contenedores.txt: " + ex.Message);
            }
        }
    }
}