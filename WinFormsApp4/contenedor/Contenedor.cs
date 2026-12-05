using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Globalization;

namespace WinFormsApp4
{
    internal class Contenedor : IFactory<Contenedor>, IIdentity<int>, ISerialize<Contenedor>
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public double Capacidad { get; set; }
        public Color ColorBoton { get; set; }


        public static Contenedor Create() => new Contenedor();
        public static Contenedor Create(string textCsv) => Deserialize(textCsv);


        public static string Serialize(Contenedor c) =>
            $"{c.Id};{c.X};{c.Y};{c.Capacidad.ToString("F2", CultureInfo.InvariantCulture)};{c.ColorBoton.ToArgb()}";

        public static Contenedor Deserialize(string textCsv)
        {
            var p = textCsv.Split(';');
            var c = Create();
            c.Id = int.Parse(p[0], CultureInfo.InvariantCulture);
            c.X = int.Parse(p[1], CultureInfo.InvariantCulture);
            c.Y = int.Parse(p[2], CultureInfo.InvariantCulture);
            c.Capacidad = double.Parse(p[3].Replace(',', '.'), CultureInfo.InvariantCulture);
            c.ColorBoton = Color.FromArgb(int.Parse(p[4], CultureInfo.InvariantCulture));
            return c;
        }
    }
}