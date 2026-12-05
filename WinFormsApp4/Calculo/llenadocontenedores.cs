using System;
using System.Globalization;
using System.IO;

namespace WinFormsApp4
{
    internal class llenadocontenedores
    {
        string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "contenedores.txt");
        public double Sumar(int color, double volumen, int cantidad, double capacidad)
        {
            if (cantidad == 0 || capacidad <= 0 || !File.Exists(ruta)) return 0;

            double llenado = ((volumen / cantidad) / (capacidad)) * 100;

            string[] lineas = File.ReadAllLines(ruta);

            for (int i = 0; i < lineas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lineas[i])) continue;

                string[] partes = lineas[i].Split(';');
                if (partes.Length < 5) continue;
                if (!int.TryParse(partes[4].Trim(), out int c) || c != color) continue;

                if (!double.TryParse(partes[3].Replace(',', '.'), NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out double actual))
                    continue;

                partes[3] = Math.Round(actual + llenado, 2).ToString(CultureInfo.InvariantCulture);
                lineas[i] = string.Join(";", partes);
            }

            File.WriteAllLines(ruta, lineas);
            return llenado;
        }
    }
}