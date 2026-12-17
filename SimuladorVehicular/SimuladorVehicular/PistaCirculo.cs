using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class PistaCirculo : Pista
    {
        public PistaCirculo(Color color) : base(color)
        {
        }

        public Vector2D Centro
        {
            get { return PuntosControl[0]; }
        }

        public double Radio
        {
            get { return PuntosControl[0].DistanciaA(PuntosControl[1]); }
        }

        public override bool EsCerrada
        {
            get { return true; }
        }

        public override Vector2D Evaluar(double t)
        {
            double angulo = 2 * Math.PI * t;

            return new Vector2D(Centro.X + Radio * Math.Cos(angulo), Centro.Y + Radio * Math.Sin(angulo));
        }

        public override Vector2D Tangente(double t)
        {
            double angulo = 2 * Math.PI * t;

            return new Vector2D(-Radio * Math.Sin(angulo), Radio * Math.Cos(angulo));
        }

        protected override void DibujarBordes(Lienzo lienzo, List<Vector2D> izquierda, List<Vector2D> derecha, Color colorBorde)
        {
            double interior = Math.Max(1, Radio - AnchoVia / 2);
            double exterior = Radio + AnchoVia / 2;

            new Circulo(Centro, interior, colorBorde, false).Dibujar(lienzo);
            new Circulo(Centro, exterior, colorBorde, false).Dibujar(lienzo);
        }
    }
}
