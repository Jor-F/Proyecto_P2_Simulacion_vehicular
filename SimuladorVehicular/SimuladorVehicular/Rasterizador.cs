using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal static class Rasterizador
    {
        public static void DibujarLinea(Lienzo lienzo, Vector2D a, Vector2D b, Color color)
        {
            DibujarLinea(lienzo, (int)Math.Round(a.X), (int)Math.Round(a.Y), (int)Math.Round(b.X), (int)Math.Round(b.Y), color);
        }

        public static void DibujarLinea(Lienzo lienzo, int x0, int y0, int x1, int y1, Color color)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            bool intercambio = false;

            if (dy > dx)
            {
                int temporal = dx;
                dx = dy;
                dy = temporal;
                intercambio = true;
            }

            int p = 2 * dy - dx;
            int x = x0;
            int y = y0;

            for (int i = 0; i <= dx; i++)
            {
                lienzo.PonerPixel(x, y, color);

                if (p >= 0)
                {
                    if (intercambio)
                        x += sx;
                    else
                        y += sy;

                    p -= 2 * dx;
                }

                if (intercambio)
                    y += sy;
                else
                    x += sx;

                p += 2 * dy;
            }
        }

        public static void DibujarLineaHorizontal(Lienzo lienzo, int xInicio, int xFin, int y, Color color)
        {
            if (y < 0 || y >= lienzo.Alto)
                return;

            int desde = Math.Max(0, Math.Min(xInicio, xFin));
            int hasta = Math.Min(lienzo.Ancho - 1, Math.Max(xInicio, xFin));

            for (int x = desde; x <= hasta; x++)
            {
                lienzo.PonerPixel(x, y, color);
            }
        }

        public static void DibujarCirculo(Lienzo lienzo, int xc, int yc, int r, Color color, bool relleno)
        {
            int x = 0;
            int y = r;
            int p = 1 - r;

            while (x <= y)
            {
                if (relleno)
                    RellenarSimetricos(lienzo, xc, yc, x, y, color, true);
                else
                    PuntosSimetricos(lienzo, xc, yc, x, y, color, true);

                x++;

                if (p < 0)
                {
                    p += 2 * x + 1;
                }
                else
                {
                    y--;
                    p += 2 * (x - y) + 1;
                }
            }
        }

        public static void DibujarElipse(Lienzo lienzo, int xc, int yc, int rx, int ry, Color color, bool relleno)
        {
            double rx2 = rx * rx;
            double ry2 = ry * ry;
            double x = 0;
            double y = ry;
            double dx = 0;
            double dy = 2 * rx2 * y;
            double p1 = ry2 - rx2 * ry + 0.25 * rx2;

            while (dx < dy)
            {
                PintarElipse(lienzo, xc, yc, (int)x, (int)y, color, relleno);

                x++;
                dx += 2 * ry2;

                if (p1 < 0)
                {
                    p1 += dx + ry2;
                }
                else
                {
                    y--;
                    dy -= 2 * rx2;
                    p1 += dx - dy + ry2;
                }
            }

            double p2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2;

            while (y >= 0)
            {
                PintarElipse(lienzo, xc, yc, (int)x, (int)y, color, relleno);

                y--;
                dy -= 2 * rx2;

                if (p2 > 0)
                {
                    p2 += rx2 - dy;
                }
                else
                {
                    x++;
                    dx += 2 * ry2;
                    p2 += dx - dy + rx2;
                }
            }
        }

        public static void RellenarPoligono(Lienzo lienzo, List<Vector2D> vertices, Color color)
        {
            if (vertices.Count < 3)
                return;

            List<Arista> aristas = new List<Arista>();
            double yMinimo = double.MaxValue;
            double yMaximo = double.MinValue;

            for (int i = 0; i < vertices.Count; i++)
            {
                Vector2D a = vertices[i];
                Vector2D b = vertices[(i + 1) % vertices.Count];

                yMinimo = Math.Min(yMinimo, a.Y);
                yMaximo = Math.Max(yMaximo, a.Y);

                if (a.Y != b.Y)
                    aristas.Add(new Arista(a, b));
            }

            int desde = Math.Max(0, (int)Math.Ceiling(yMinimo));
            int hasta = Math.Min(lienzo.Alto - 1, (int)Math.Floor(yMaximo));

            foreach (Arista arista in aristas)
            {
                while (arista.YInicio < desde && arista.YInicio <= arista.YFin)
                {
                    arista.Avanzar();
                    arista.YInicio++;
                }
            }

            for (int y = desde; y <= hasta; y++)
            {
                List<double> intersecciones = new List<double>();

                foreach (Arista arista in aristas)
                {
                    if (arista.EstaActiva(y))
                    {
                        intersecciones.Add(arista.X);
                        arista.Avanzar();
                    }
                }

                intersecciones.Sort();

                for (int j = 0; j + 1 < intersecciones.Count; j += 2)
                {
                    int xInicio = (int)Math.Ceiling(intersecciones[j]);
                    int xFin = (int)Math.Floor(intersecciones[j + 1]);

                    if (xInicio <= xFin)
                        DibujarLineaHorizontal(lienzo, xInicio, xFin, y, color);
                }
            }
        }

        private static void PintarElipse(Lienzo lienzo, int xc, int yc, int x, int y, Color color, bool relleno)
        {
            if (relleno)
                RellenarSimetricos(lienzo, xc, yc, x, y, color, false);
            else
                PuntosSimetricos(lienzo, xc, yc, x, y, color, false);
        }

        private static void PuntosSimetricos(Lienzo lienzo, int xc, int yc, int x, int y, Color color, bool ochoVias)
        {
            lienzo.PonerPixel(xc + x, yc + y, color);
            lienzo.PonerPixel(xc - x, yc + y, color);
            lienzo.PonerPixel(xc + x, yc - y, color);
            lienzo.PonerPixel(xc - x, yc - y, color);

            if (!ochoVias)
                return;

            lienzo.PonerPixel(xc + y, yc + x, color);
            lienzo.PonerPixel(xc - y, yc + x, color);
            lienzo.PonerPixel(xc + y, yc - x, color);
            lienzo.PonerPixel(xc - y, yc - x, color);
        }

        private static void RellenarSimetricos(Lienzo lienzo, int xc, int yc, int x, int y, Color color, bool ochoVias)
        {
            DibujarLineaHorizontal(lienzo, xc - x, xc + x, yc + y, color);
            DibujarLineaHorizontal(lienzo, xc - x, xc + x, yc - y, color);

            if (!ochoVias)
                return;

            DibujarLineaHorizontal(lienzo, xc - y, xc + y, yc + x, color);
            DibujarLineaHorizontal(lienzo, xc - y, xc + y, yc - x, color);
        }
    }
}
