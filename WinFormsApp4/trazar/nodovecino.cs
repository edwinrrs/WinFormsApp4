using System;
using System.Globalization;
using System.IO;

namespace WinFormsApp4
{
    internal class calculoorden
    {
        string rutaVecinos = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vecinos.txt");
        string rutaOrdenado = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ordenado.txt");
        public bool existevecinos()
        {
            if (File.Exists(rutaVecinos))
                return true;

            File.Create(rutaVecinos).Dispose();
            return false;
        }

        public bool nodovecino()
        {
            if (!File.Exists(rutaOrdenado)) return false;

            string[] lineas = File.ReadAllLines(rutaOrdenado)
                                  .Where(l => !string.IsNullOrWhiteSpace(l))
                                  .ToArray();
            if (lineas.Length < 2) return false;


            string[] p1 = lineas[0].Split(';');
            double x1 = leer(p1[1]);
            double y1 = leer(p1[2]);

            var resultados = new List<(string x, string y, double d)>();
            resultados.Add((p1[1], p1[2], 0));  

            for (int i = 1; i < lineas.Length - 1; i++)
            {
                string[] p = lineas[i].Split(';');
                double x2 = leer(p[1]);
                double y2 = leer(p[2]);

                double d = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
                resultados.Add((p[1], p[2], d));
            }


            var salida = resultados.OrderBy(r => r.d)
                                   .Select(r => $"{r.x};{r.y};{formato(r.d)}")
                                   .ToList();

            string[] ps = lineas[lineas.Length - 1].Split(';');
            salida.Add($"{ps[1]};{ps[2]};0");

            File.WriteAllLines(rutaVecinos, salida);
            return true;
        }

        private string formato(double d)
        {
            return d == 0 ? "0" : d.ToString("F2", CultureInfo.InvariantCulture);
        }

        private double leer(string texto)
        {
            return double.Parse(texto.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
        }
    }
}