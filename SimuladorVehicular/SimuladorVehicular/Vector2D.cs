using System;

namespace SimuladorVehicular
{
    internal class Vector2D
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vector2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public Vector2D Sumar(Vector2D otro)
        {
            return new Vector2D(X + otro.X, Y + otro.Y);
        }

        public Vector2D Restar(Vector2D otro)
        {
            return new Vector2D(X - otro.X, Y - otro.Y);
        }

        public Vector2D Multiplicar(double factor)
        {
            return new Vector2D(X * factor, Y * factor);
        }

        public double Longitud()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public Vector2D Normalizar()
        {
            double longitud = Longitud();

            if (longitud == 0)
                return new Vector2D(0, 0);

            return new Vector2D(X / longitud, Y / longitud);
        }

        public double DistanciaA(Vector2D otro)
        {
            return Restar(otro).Longitud();
        }
    }
}
