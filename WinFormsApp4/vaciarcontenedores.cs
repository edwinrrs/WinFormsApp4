using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public partial class Form1
    {
        private void vaciar_contenedor()
        {
            try
            {
                int vaciados = 0;

                foreach (var c in _repo.GetAll().ToList())
                {
                    if (c.Capacidad >= 50)  
                    {
                        c.Capacidad = 0;
                        _repo.Update(c);
                        vaciados++;
                    }
                }

                _repo.commit();   

                MessageBox.Show($"Contenedores vaciados: {vaciados}", "Contenedores",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO SE PUDO VACIAR: " + ex.Message);
            }
        }
    }
}
