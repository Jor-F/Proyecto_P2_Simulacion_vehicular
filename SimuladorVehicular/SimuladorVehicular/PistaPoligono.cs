using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class PistaPoligono : Pista
    {
        public PistaPoligono(Color color) : base(color)
        {
        }

        public override bool EsCerrada
        {
            get { return true; }
        }

        public override bool EsValida()
        {
            return PuntosControl.Count >= 3;
        }

        public override Vector2D Evaluar(double t)
        {
            double avance;
            int lado = BuscarLado(t, out avance);
            Vector2D inicio = PuntosControl[lado];
            Vector2D fin = PuntosControl[(lado + 1) % PuntosControl.Count];

            return inicio.Sumar(fin.Restar(inicio).Multiplicar(avance));
        }

        public override Vector2D Tangente(double t)
        {
            double avance;
            int lado = BuscarLado(t, out avance);
            Vector2D inicio = PuntosControl[lado];
            Vector2D fin = PuntosControl[(lado + 1) % PuntosControl.Count];

            return fin.Restar(inicio);
        }

        protected override List<Vector2D> ObtenerMuestras()
        {
            List<Vector2D> muestras = new List<Vector2D>();

            for (int i = 0; i < PuntosControl.Count; i++)
            {
                Vector2D inicio = PuntosControl[i];
                Vector2D fin = PuntosControl[(i + 1) % PuntosControl.Count];
                int divisiones = Math.Max(1, (int)(inicio.DistanciaA(fin) / 10));

                for (int k = 0; k < divisiones; k++)
                {
                    muestras.Add(inicio.Sumar(fin.Restar(inicio).Multiplicar((double)k / divisiones)));
                }
            }

            return muestras;
        }

        private double Perimetro()
        {
            double total = 0;

            for (int i = 0; i < PuntosControl.Count; i++)
            {
                total += PuntosControl[i].DistanciaA(PuntosControl[(i + 1) % PuntosControl.Count]);
            }

            return total;
        }

        private int BuscarLado(double t, out double avance)
        {
            double objetivo = Math.Max(0, Math.Min(1, t)) * Perimetro();
            double recorrido = 0;

            for (int i = 0; i < PuntosControl.Count; i++)
            {
                double largo = PuntosControl[i].DistanciaA(PuntosControl[(i + 1) % PuntosControl.Count]);

                if (recorrido + largo >= objetivo && largo > 0)
                {
                    avance = (objetivo - recorrido) / largo;
                    return i;
                }

                recorrido += largo;
            }

            avance = 1;
            return PuntosControl.Count - 1;
        }
    }
}
