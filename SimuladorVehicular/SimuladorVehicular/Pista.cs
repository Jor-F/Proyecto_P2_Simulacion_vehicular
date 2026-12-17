using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal abstract class Pista
    {
        protected const int SEGMENTOS = 150;

        public List<Vector2D> PuntosControl { get; private set; }
        public Color Color { get; set; }
        public double AnchoVia { get; set; }

        protected Pista(Color color)
        {
            PuntosControl = new List<Vector2D>();
            Color = color;
            AnchoVia = 30;
        }

        public abstract bool EsCerrada { get; }

        public abstract Vector2D Evaluar(double t);

        public abstract Vector2D Tangente(double t);

        public virtual bool EsValida()
        {
            return PuntosControl.Count >= 2;
        }

        public Vector2D Normal(double t)
        {
            Vector2D tangente = Tangente(t).Normalizar();

            return new Vector2D(-tangente.Y, tangente.X);
        }

        public double Longitud()
        {
            List<Vector2D> muestras = ObtenerMuestras();
            int tramos = EsCerrada ? muestras.Count : muestras.Count - 1;
            double total = 0;

            for (int i = 0; i < tramos; i++)
            {
                total += muestras[i].DistanciaA(muestras[(i + 1) % muestras.Count]);
            }

            return total;
        }

        public void Dibujar(Lienzo lienzo)
        {
            if (!EsValida())
                return;

            List<Vector2D> centros = ObtenerMuestras();
            List<Vector2D> izquierda = new List<Vector2D>();
            List<Vector2D> derecha = new List<Vector2D>();
            int tramos = EsCerrada ? centros.Count : centros.Count - 1;

            CalcularBordes(centros, izquierda, derecha);

            for (int i = 0; i < tramos; i++)
            {
                int j = (i + 1) % centros.Count;
                List<Vector2D> tramo = new List<Vector2D> { izquierda[i], izquierda[j], derecha[j], derecha[i] };
                new Poligono(tramo, Color.FromArgb(90, 90, 90), true).Dibujar(lienzo);
            }

            DibujarBordes(lienzo, izquierda, derecha, Color.FromArgb(30, 41, 59));

            for (int i = 0; i < tramos; i++)
            {
                if (i % 4 < 2)
                    new Linea(centros[i], centros[(i + 1) % centros.Count], Color).Dibujar(lienzo);
            }
        }

        public void DibujarControles(Lienzo lienzo)
        {
            for (int i = 0; i < PuntosControl.Count; i++)
            {
                Vector2D punto = PuntosControl[i];

                if (i > 0)
                    Rasterizador.DibujarLinea(lienzo, PuntosControl[i - 1], punto, Color.Silver);

                Rasterizador.DibujarCirculo(lienzo, (int)punto.X, (int)punto.Y, 5, Color, true);
                Rasterizador.DibujarCirculo(lienzo, (int)punto.X, (int)punto.Y, 5, Color.Black, false);
            }
        }

        public int BuscarPunto(Vector2D posicion)
        {
            for (int i = 0; i < PuntosControl.Count; i++)
            {
                if (PuntosControl[i].DistanciaA(posicion) <= 8)
                    return i;
            }

            return -1;
        }

        protected virtual List<Vector2D> ObtenerMuestras()
        {
            List<Vector2D> muestras = new List<Vector2D>();
            int total = EsCerrada ? SEGMENTOS : SEGMENTOS + 1;

            for (int i = 0; i < total; i++)
            {
                muestras.Add(Evaluar((double)i / SEGMENTOS));
            }

            return muestras;
        }

        protected virtual void CalcularBordes(List<Vector2D> centros, List<Vector2D> izquierda, List<Vector2D> derecha)
        {
            for (int i = 0; i < centros.Count; i++)
            {
                Vector2D anterior = ObtenerVecino(centros, i, -1);
                Vector2D siguiente = ObtenerVecino(centros, i, 1);
                Vector2D normalA = NormalDeSegmento(anterior, centros[i]);
                Vector2D normalB = NormalDeSegmento(centros[i], siguiente);
                Vector2D direccion = normalA.Sumar(normalB).Normalizar();

                double coseno = direccion.X * normalB.X + direccion.Y * normalB.Y;

                if (normalB.Longitud() == 0)
                    coseno = direccion.X * normalA.X + direccion.Y * normalA.Y;

                double distancia = AnchoVia / 2 / Math.Max(coseno, 0.25);
                Vector2D desplazamiento = direccion.Multiplicar(distancia);

                izquierda.Add(centros[i].Restar(desplazamiento));
                derecha.Add(centros[i].Sumar(desplazamiento));
            }
        }

        protected virtual void DibujarBordes(Lienzo lienzo, List<Vector2D> izquierda, List<Vector2D> derecha, Color colorBorde)
        {
            int tramos = EsCerrada ? izquierda.Count : izquierda.Count - 1;

            for (int i = 0; i < tramos; i++)
            {
                int j = (i + 1) % izquierda.Count;

                new Linea(izquierda[i], izquierda[j], colorBorde).Dibujar(lienzo);
                new Linea(derecha[i], derecha[j], colorBorde).Dibujar(lienzo);
            }
        }

        private Vector2D ObtenerVecino(List<Vector2D> puntos, int indice, int paso)
        {
            int vecino = indice + paso;

            if (EsCerrada)
                return puntos[(vecino + puntos.Count) % puntos.Count];

            if (vecino < 0 || vecino >= puntos.Count)
                return puntos[indice];

            return puntos[vecino];
        }

        private Vector2D NormalDeSegmento(Vector2D a, Vector2D b)
        {
            Vector2D direccion = b.Restar(a).Normalizar();

            return new Vector2D(-direccion.Y, direccion.X);
        }
    }
}
