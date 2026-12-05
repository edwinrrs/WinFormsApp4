using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp4 
{
    public partial class Form1
    {
        private void cargaimagen()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecciona una imagen";
                ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Todos los archivos|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(ofd.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    File.WriteAllText(rutaTxt, ofd.FileName);
                }
            }
        }
    }
}