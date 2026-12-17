using System;

namespace SimuladorVehicular
{
    internal class Matriz
    {
        private double[,] m;

        private Matriz()
        {
            m = new double[3, 3];
        }

        public static Matriz Identidad()
        {
            Matriz r = new Matriz();

            r.m[0, 0] = 1;
            r.m[1, 1] = 1;
            r.m[2, 2] = 1;

            return r;
        }

        public static Matriz Traslacion(double dx, double dy)
        {
            Matriz r = Identidad();

            r.m[0, 2] = dx;
            r.m[1, 2] = dy;

            return r;
        }

        public static Matriz Rotacion(double radianes)
        {
            Matriz r = Identidad();

            double c = Math.Cos(radianes);
            double s = Math.Sin(radianes);

            r.m[0, 0] = c;
            r.m[0, 1] = -s;
            r.m[1, 0] = s;
            r.m[1, 1] = c;

            return r;
        }

        public static Matriz Escalamiento(double sx, double sy)
        {
            Matriz r = Identidad();

            r.m[0, 0] = sx;
            r.m[1, 1] = sy;

            return r;
        }

        public Matriz Multiplicar(Matriz otra)
        {
            Matriz resultado = new Matriz();

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    resultado.m[i, j] = 0;

                    for (int k = 0; k < 3; k++)
                    {
                        resultado.m[i, j] += m[i, k] * otra.m[k, j];
                    }
                }
            }

            return resultado;
        }

        public Vector2D Transformar(Vector2D punto)
        {
            double x = m[0, 0] * punto.X + m[0, 1] * punto.Y + m[0, 2];
            double y = m[1, 0] * punto.X + m[1, 1] * punto.Y + m[1, 2];

            return new Vector2D(x, y);
        }
    }
}
