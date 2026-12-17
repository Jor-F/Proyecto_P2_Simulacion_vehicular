using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class Poligono : Figura
    {
        public List<Vector2D> Vertices { get; set; }
        public Color ColorBorde { get; set; }

        public Poligono(List<Vector2D> vertices, Color color, bool relleno) : base(color, relleno)
        {
            Vertices = vertices;
            ColorBorde = color;
        }

        public Poligono Transformado(Matriz matriz)
        {
            List<Vector2D> nuevos = new List<Vector2D>();

            foreach (Vector2D v in Vertices)
            {
                nuevos.Add(matriz.Transformar(v));
            }

            Poligono resultado = new Poligono(nuevos, Color, Relleno);
            resultado.ColorBorde = ColorBorde;

            return resultado;
        }

        public override void Dibujar(Lienzo lienzo)
        {
            List<Vector2D> puntos = Vertices;

            if (lienzo.Recorte != null)
                puntos = lienzo.Recorte.RecortarPoligono(Vertices);

            if (puntos.Count < 2)
                return;

            if (Relleno)
                Rasterizador.RellenarPoligono(lienzo, puntos, Color);

            for (int i = 0; i < puntos.Count; i++)
            {
                Vector2D a = puntos[i];
                Vector2D b = puntos[(i + 1) % puntos.Count];

                Rasterizador.DibujarLinea(lienzo, a, b, ColorBorde);
            }
        }
    }
}
