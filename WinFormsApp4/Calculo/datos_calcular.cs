using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public partial class Form1
    {
        double basu_diario_org = 1912.4;
        double basu_diario_ino = 593.6;
        double basu_diario_reci = 294;
        double basu_diario_bio = 15;
        double vol_basu_orgh, vol_basu_inoh, vol_basu_recih, vol_basu_bioh;
        private void calcular_volumenes_hora()
        {
            vol_basu_orgh = ((basu_diario_org / den_organico)/24)*1000;
            vol_basu_inoh = ((basu_diario_ino / den_inorganico)/24)*1000;
            vol_basu_recih = ((basu_diario_reci / den_reci)/24)*1000;   
            vol_basu_bioh = ((basu_diario_bio / den_biosani)/24)*1000;
        }

    }
}
