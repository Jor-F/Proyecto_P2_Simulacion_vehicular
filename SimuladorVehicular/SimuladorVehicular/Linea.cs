using System.Drawing;

namespace SimuladorVehicular
{
    internal class Linea : Figura
    {
        public Vector2D Inicio { get; set; }
        public Vector2D Fin { get; set; }

        public Linea(Vector2D inicio, Vector2D fin, Color color) : base(color, false)
        {
            Inicio = inicio;
            Fin = fin;
        }

        public override void Dibujar(Lienzo lienzo)
        {
            Vector2D a = Inicio;
            Vector2D b = Fin;

            if (lienzo.Recorte != null)
            {
                bool visible = lienzo.Recorte.RecortarLinea(Inicio, Fin, out a, out b);

                if (!visible)
                    return;
            }

            Rasterizador.DibujarLinea(lienzo, a, b, Color);
        }
    }
}
