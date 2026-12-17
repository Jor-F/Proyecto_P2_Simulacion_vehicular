using System;
using System.Collections.Generic;

namespace SimuladorVehicular
{
    internal class Recortador
    {
        private const int IZQUIERDA = 1;
        private const int DERECHA = 2;
        private const int ABAJO = 4;
        private const int ARRIBA = 8;

        public double XMin { get; private set; }
        public double YMin { get; private set; }
        public double XMax { get; private set; }
        public double YMax { get; private set; }

        public Recortador(Vector2D a, Vector2D b)
        {
            XMin = Math.Min(a.X, b.X);
            YMin = Math.Min(a.Y, b.Y);
            XMax = Math.Max(a.X, b.X);
            YMax = Math.Max(a.Y, b.Y);
        }

        public bool Contiene(double x, double y)
        {
            return x >= XMin && x <= XMax && y >= YMin && y <= YMax;
        }

        public bool RecortarLinea(Vector2D inicio, Vector2D fin, out Vector2D a, out Vector2D b)
        {
            a = new Vector2D(inicio.X, inicio.Y);
            b = new Vector2D(fin.X, fin.Y);

            int codigoA = CalcularCodigo(a);
            int codigoB = CalcularCodigo(b);

            while (true)
            {
                if ((codigoA | codigoB) == 0)
                    return true;

                if ((codigoA & codigoB) != 0)
                    return false;

                if (codigoA != 0)
                {
                    a = Interseccion(a, b, codigoA);
                    codigoA = CalcularCodigo(a);
                }
                else
                {
                    b = Interseccion(a, b, codigoB);
                    codigoB = CalcularCodigo(b);
                }
            }
        }

        public List<Vector2D> RecortarPoligono(List<Vector2D> vertices)
        {
            List<Vector2D> resultado = RecortarContraBorde(vertices, IZQUIERDA);

            resultado = RecortarContraBorde(resultado, DERECHA);
            resultado = RecortarContraBorde(resultado, ABAJO);
            resultado = RecortarContraBorde(resultado, ARRIBA);

            return resultado;
        }

        private int CalcularCodigo(Vector2D p)
        {
            int codigo = 0;

            if (p.X < XMin)
                codigo |= IZQUIERDA;
            if (p.X > XMax)
                codigo |= DERECHA;
            if (p.Y < YMin)
                codigo |= ABAJO;
            if (p.Y > YMax)
                codigo |= ARRIBA;

            return codigo;
        }

        private Vector2D Interseccion(Vector2D a, Vector2D b, int borde)
        {
            double m = (b.Y - a.Y) / (b.X - a.X);

            if ((borde & ARRIBA) != 0)
                return new Vector2D(a.X + (YMax - a.Y) / m, YMax);

            if ((borde & ABAJO) != 0)
                return new Vector2D(a.X + (YMin - a.Y) / m, YMin);

            if ((borde & DERECHA) != 0)
                return new Vector2D(XMax, a.Y + m * (XMax - a.X));

            return new Vector2D(XMin, a.Y + m * (XMin - a.X));
        }

        private bool EstaDentro(Vector2D p, int borde)
        {
            if (borde == IZQUIERDA)
                return p.X >= XMin;

            if (borde == DERECHA)
                return p.X <= XMax;

            if (borde == ABAJO)
                return p.Y >= YMin;

            return p.Y <= YMax;
        }

        private List<Vector2D> RecortarContraBorde(List<Vector2D> entrada, int borde)
        {
            List<Vector2D> salida = new List<Vector2D>();

            if (entrada.Count == 0)
                return salida;

            Vector2D s = entrada[entrada.Count - 1];

            foreach (Vector2D p in entrada)
            {
                bool sDentro = EstaDentro(s, borde);
                bool pDentro = EstaDentro(p, borde);

                if (sDentro && pDentro)
                {
                    salida.Add(p);
                }
                else if (sDentro && !pDentro)
                {
                    salida.Add(Interseccion(s, p, borde));
                }
                else if (!sDentro && pDentro)
                {
                    salida.Add(Interseccion(s, p, borde));
                    salida.Add(p);
                }

                s = p;
            }

            return salida;
        }
    }
}
