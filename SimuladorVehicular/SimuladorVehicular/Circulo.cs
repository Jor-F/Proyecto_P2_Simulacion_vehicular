using System;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class Circulo : Figura
    {
        public Vector2D Centro { get; set; }
        public double Radio { get; set; }

        public Circulo(Vector2D centro, double radio, Color color, bool relleno) : base(color, relleno)
        {
            Centro = centro;
            Radio = radio;
        }

        public Circulo Transformado(Matriz matriz, double escala)
        {
            return new Circulo(matriz.Transformar(Centro), Radio * escala, Color, Relleno);
        }

        public override void Dibujar(Lienzo lienzo)
        {
            int x = (int)Math.Round(Centro.X);
            int y = (int)Math.Round(Centro.Y);
            int r = (int)Math.Round(Radio);

            Rasterizador.DibujarCirculo(lienzo, x, y, r, Color, Relleno);
        }
    }
}
