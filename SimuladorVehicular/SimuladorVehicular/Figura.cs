using System.Drawing;

namespace SimuladorVehicular
{
    internal abstract class Figura
    {
        public Color Color { get; set; }
        public bool Relleno { get; set; }

        protected Figura(Color color, bool relleno)
        {
            Color = color;
            Relleno = relleno;
        }

        public abstract void Dibujar(Lienzo lienzo);
    }
}
