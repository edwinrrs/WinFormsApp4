using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form1
    {
        List<PointF> puntosRuta = new List<PointF>();  
        string rutaVecinosTxt = Path.Combine(Application.StartupPath, "vecinos.txt");
        bool paintRutaEnganchado = false;

        private void trazar_ruta()
        {
            if (!File.Exists(rutaVecinosTxt))
            {
                MessageBox.Show("NO SE ENCONTRÓ vecinos.txt", "Ruta",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            puntosRuta.Clear();

            foreach (string linea in File.ReadAllLines(rutaVecinosTxt))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] partes = linea.Split(';');
                if (partes.Length < 2) continue;

                if (float.TryParse(partes[0].Trim().Replace(',', '.'), NumberStyles.Float,
                                   CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(partes[1].Trim().Replace(',', '.'), NumberStyles.Float,
                                   CultureInfo.InvariantCulture, out float y))
                {
                    puntosRuta.Add(new PointF(x, y));
                }
            }

            if (puntosRuta.Count < 2)
            {
                MessageBox.Show("NO HAY SUFICIENTES PUNTOS PARA TRAZAR LA RUTA");
                return;
            }

            if (!paintRutaEnganchado)
            {
                pictureBox1.Paint += pictureBox1_PaintRuta;
                paintRutaEnganchado = true;
            }

            pictureBox1.Invalidate();
        }

        private void pictureBox1_PaintRuta(object sender, PaintEventArgs e)
        {
            if (puntosRuta.Count < 2) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen lapiz = new Pen(Color.Red, 3))
            {
                for (int i = 0; i < puntosRuta.Count - 1; i++)
                {
                    e.Graphics.DrawLine(lapiz, puntosRuta[i], puntosRuta[i + 1]); 
                }
            }
        }


        private void borrar_ruta()
        {
            puntosRuta.Clear();
            pictureBox1.Invalidate();
        }
    }
}