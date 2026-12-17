using System;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class CurvaBSpline : Pista
    {
        public CurvaBSpline(Color color) : base(color)
        {
        }

        public override bool EsCerrada
        {
            get { return false; }
        }

        public override Vector2D Evaluar(double t)
        {
            int n = PuntosControl.Count;

            if (t >= 1)
                return new Vector2D(PuntosControl[n - 1].X, PuntosControl[n - 1].Y);

            int orden = Math.Min(4, n);
            double[] nudos = GenerarNudos(n, orden);
            double x = 0;
            double y = 0;

            for (int i = 0; i < n; i++)
            {
                double b = FuncionBase(i, orden, t, nudos);
                x += PuntosControl[i].X * b;
                y += PuntosControl[i].Y * b;
            }

            return new Vector2D(x, y);
        }

        public override Vector2D Tangente(double t)
        {
            int n = PuntosControl.Count;
            int orden = Math.Min(4, n);
            double[] nudos = GenerarNudos(n, orden);
            double valor = Math.Min(t, 0.999999);
            double x = 0;
            double y = 0;

            for (int i = 0; i < n - 1; i++)
            {
                double divisor = nudos[i + orden] - nudos[i + 1];

                if (divisor <= 0)
                    continue;

                double b = (orden - 1) / divisor * FuncionBase(i + 1, orden - 1, valor, nudos);
                x += (PuntosControl[i + 1].X - PuntosControl[i].X) * b;
                y += (PuntosControl[i + 1].Y - PuntosControl[i].Y) * b;
            }

            return new Vector2D(x, y);
        }

        private double[] GenerarNudos(int n, int orden)
        {
            double[] nudos = new double[n + orden];
            int internos = n - orden;

            for (int i = 0; i < nudos.Length; i++)
            {
                if (i < orden)
                    nudos[i] = 0;
                else if (i >= n)
                    nudos[i] = 1;
                else
                    nudos[i] = (double)(i - orden + 1) / (internos + 1);
            }

            return nudos;
        }

        private double FuncionBase(int i, int k, double t, double[] u)
        {
            if (k == 1)
                return (u[i] <= t && t < u[i + 1]) ? 1 : 0;

            double a = 0;
            double b = 0;
            double divisorA = u[i + k - 1] - u[i];
            double divisorB = u[i + k] - u[i + 1];

            if (divisorA > 0)
                a = (t - u[i]) / divisorA * FuncionBase(i, k - 1, t, u);

            if (divisorB > 0)
                b = (u[i + k] - t) / divisorB * FuncionBase(i + 1, k - 1, t, u);

            return a + b;
        }
    }
}
