using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace WinFormsApp4
{
    internal class ordenador
    {
        string rutaOrigen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "contenedores.txt");
        string rutaOrdenado = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ordenado.txt");

        const int COLOR_ENTRADA = -16711681;  
        const int COLOR_SALIDA = -29696;   

        public void txtordenar()
        {
            if (!File.Exists(rutaOrdenado))
                File.Create(rutaOrdenado).Dispose();
        }

        public bool ordenarcont()
        {
            txtordenar();

            if (!File.Exists(rutaOrigen)) return false;

            var entradas = new List<string>();
            var salidas = new List<string>();
            var medios = new List<(double llenado, string linea)>();

            foreach (string linea in File.ReadAllLines(rutaOrigen))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] partes = linea.Split(';');
                if (partes.Length < 5) continue;

                if (!int.TryParse(partes[4].Trim(), out int color)) continue;

                if (color == COLOR_ENTRADA)
                {
                    entradas.Add(linea);
                }
                else if (color == COLOR_SALIDA)
                {
                    salidas.Add(linea);
                }
                else if (double.TryParse(partes[3].Replace(',', '.'), NumberStyles.Float,
                                         CultureInfo.InvariantCulture, out double llenado)
                         && llenado >= 50)
                {
                    medios.Add((llenado, linea));
                }
            }

            var resultado = new List<string>();
            resultado.AddRange(entradas);                                           
            resultado.AddRange(medios.OrderByDescending(m => m.llenado)    
                                     .Select(m => m.linea));
            resultado.AddRange(salidas);                                          

            File.WriteAllLines(rutaOrdenado, resultado);
            return true;
        }


    }
}