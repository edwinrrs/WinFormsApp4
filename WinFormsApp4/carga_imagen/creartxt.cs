using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    internal class creartxt
    {
        public static void CrearTxtImagen(string rutaTxt, PictureBox pictureBox1)
        {
            if (File.Exists(rutaTxt))
            {
                try
                {
                    string ruta = File.ReadAllText(rutaTxt).Trim();
                    pictureBox1.Image = Image.FromFile(ruta);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch
                {
                }
            }
            else
            {
                File.WriteAllText(rutaTxt, "");
            }
        }
    }
}
