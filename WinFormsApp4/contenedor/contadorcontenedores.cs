using System;
using System.IO;

namespace WinFormsApp4
{
    internal class contadorcontenedores
    {
        string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "contenedores.txt");

        public int Total { get; private set; }
        public int Verdes { get; private set; }
        public int Rojos { get; private set; }
        public int Blancos { get; private set; }
        public int Negros { get; private set; }

        public bool Contar()
        {
            Total = Verdes = Rojos = Blancos = Negros = 0;

            if (!File.Exists(ruta)) return false;

            foreach (string linea in File.ReadAllLines(ruta))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] partes = linea.Split(';');
                if (partes.Length < 5) continue;

                Total++;

                if (!int.TryParse(partes[4].Trim(), out int color)) continue;

                switch (color)
                {
                    case -8323200: Verdes++; break;
                    case -16192: Rojos++; break;
                    case -1: Blancos++; break;
                    case -16777216: Negros++; break;
                }
            }

            return Total > 0;
        }
        

    }
}