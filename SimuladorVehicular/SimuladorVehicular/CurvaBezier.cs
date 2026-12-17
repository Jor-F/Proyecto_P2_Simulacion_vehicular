using System;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class CurvaBezier : Pista
    {
        public CurvaBezier(Color color) : base(color)
        {
        }

        public override bool EsCerrada
        {
            get { return false; }
        }

        public override Vector2D Evaluar(double t)
        {
            int n = PuntosControl.Count - 1;
            double x = 0;
            double y = 0;

            for (int i = 0; i <= n; i++)
            {
                double b = Bernstein(i, n, t);
                x += PuntosControl[i].X * b;
                y += PuntosControl[i].Y * b;
            }

            return new Vector2D(x, y);
        }

        public override Vector2D Tangente(double t)
        {
            int n = PuntosControl.Count - 1;
            double x = 0;
            double y = 0;

            for (int i = 0; i < n; i++)
            {
                double b = Bernstein(i, n - 1, t);
                x += n * (PuntosControl[i + 1].X - PuntosControl[i].X) * b;
                y += n * (PuntosControl[i + 1].Y - PuntosControl[i].Y) * b;
            }

            return new Vector2D(x, y);
        }

        private double Bernstein(int i, int n, double t)
        {
            return Combinacion(n, i) * Math.Pow(t, i) * Math.Pow(1 - t, n - i);
        }

        private double Combinacion(int n, int k)
        {
            double resultado = 1;

            for (int j = 1; j <= k; j++)
            {
                resultado = resultado * (n - k + j) / j;
            }

            return resultado;
        }
    }
}
