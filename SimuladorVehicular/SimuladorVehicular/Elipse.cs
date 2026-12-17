using System;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class Elipse : Figura
    {
        public Vector2D Centro { get; set; }
        public double RadioX { get; set; }
        public double RadioY { get; set; }

        public Elipse(Vector2D centro, double radioX, double radioY, Color color, bool relleno) : base(color, relleno)
        {
            Centro = centro;
            RadioX = radioX;
            RadioY = radioY;
        }

        public override void Dibujar(Lienzo lienzo)
        {
            int x = (int)Math.Round(Centro.X);
            int y = (int)Math.Round(Centro.Y);
            int rx = (int)Math.Round(RadioX);
            int ry = (int)Math.Round(RadioY);

            Rasterizador.DibujarElipse(lienzo, x, y, rx, ry, Color, Relleno);
        }
    }
}
