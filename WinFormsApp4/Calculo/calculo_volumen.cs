using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp4
{
    public partial class Form1
    {

        private double cal_volumen(double horas_calcul, double basura_por_hora, int pasos = 1000)
        {

            double v0 = 0;                 
            double h = horas_calcul / pasos;     
            double integral = 0;

            for (int i = 0; i < pasos; i++)
            {
                double tau1 = i * h;
                double tau2 = (i + 1) * h;

                double r1 = r(tau1, basura_por_hora);
                double r2 = r(tau2, basura_por_hora);

                integral += (r1 + r2) / 2 * h;   
            }

            return v0 + integral;
        }

        private double r(double tau, double basura_por_hora)
        {
            return basura_por_hora;
        }

    }
}
