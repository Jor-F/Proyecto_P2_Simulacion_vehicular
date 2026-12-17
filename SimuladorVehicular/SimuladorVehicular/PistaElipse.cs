using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class PistaElipse : Pista
    {
        public PistaElipse(Color color) : base(color)
        {
        }

        public Vector2D Centro
        {
            get { return PuntosControl[0]; }
        }

        public double RadioX
        {
            get { return Math.Abs(PuntosControl[1].X - PuntosControl[0].X); }
        }

        public double RadioY
        {
            get { return Math.Abs(PuntosControl[1].Y - PuntosControl[0].Y); }
        }

        public override bool EsCerrada
        {
            get { return true; }
        }

        public override Vector2D Evaluar(double t)
        {
            double angulo = 2 * Math.PI * t;

            return new Vector2D(Centro.X + RadioX * Math.Cos(angulo), Centro.Y + RadioY * Math.Sin(angulo));
        }

        public override Vector2D Tangente(double t)
        {
            double angulo = 2 * Math.PI * t;

            return new Vector2D(-RadioX * Math.Sin(angulo), RadioY * Math.Cos(angulo));
        }

        protected override void CalcularBordes(List<Vector2D> centros, List<Vector2D> izquierda, List<Vector2D> derecha)
        {
            double mitad = AnchoVia / 2;

            for (int i = 0; i < centros.Count; i++)
            {
                double angulo = 2 * Math.PI * i / centros.Count;

                izquierda.Add(PuntoEnElipse(angulo, Math.Max(1, RadioX - mitad), Math.Max(1, RadioY - mitad)));
                derecha.Add(PuntoEnElipse(angulo, RadioX + mitad, RadioY + mitad));
            }
        }

        protected override void DibujarBordes(Lienzo lienzo, List<Vector2D> izquierda, List<Vector2D> derecha, Color colorBorde)
        {
            double mitad = AnchoVia / 2;

            new Elipse(Centro, Math.Max(1, RadioX - mitad), Math.Max(1, RadioY - mitad), colorBorde, false).Dibujar(lienzo);
            new Elipse(Centro, RadioX + mitad, RadioY + mitad, colorBorde, false).Dibujar(lienzo);
        }

        private Vector2D PuntoEnElipse(double angulo, double rx, double ry)
        {
            return new Vector2D(Centro.X + rx * Math.Cos(angulo), Centro.Y + ry * Math.Sin(angulo));
        }
    }
}
