using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WinFormsApp4
{
    internal class ContenedorRepository : IRepository<Contenedor, int>
    {
        private readonly string _ruta;
        private readonly Dictionary<int, Contenedor> _datos = new();

        public ContenedorRepository(string ruta)
        {
            _ruta = ruta;
            Cargar();
        }


        private void Cargar()
        {
            if (!File.Exists(_ruta))
            {
                File.Create(_ruta).Dispose();
                return;
            }

            foreach (var linea in File.ReadAllLines(_ruta))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                var c = Contenedor.Deserialize(linea);
                _datos[c.Id] = c;
            }
        }

        public void Add(Contenedor obj) => _datos.Add(obj.Id, obj);
        public void Update(Contenedor obj) => _datos[obj.Id] = obj;
        public void Delete(int id) => _datos.Remove(id);
        public bool Exist(int id) => _datos.ContainsKey(id);
        public Contenedor GetById(int id) => _datos[id];
        public IEnumerable<Contenedor> GetAll() => _datos.Values;
        public bool IsEmpty() => _datos.Count == 0;

        public void commit() =>
            File.WriteAllLines(_ruta, _datos.Values.Select(Contenedor.Serialize));
        public void Clear()
        {
            _datos.Clear();   
            commit();       
        }
    }
}