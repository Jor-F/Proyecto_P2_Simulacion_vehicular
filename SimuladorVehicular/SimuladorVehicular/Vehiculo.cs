using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class Vehiculo
    {
        private List<Poligono> piezas;
        private List<Circulo> luces;

        public Vector2D Posicion { get; set; }
        public double Angulo { get; set; }
        public double Escala { get; set; }

        public Vehiculo()
        {
            Posicion = new Vector2D(0, 0);
            Angulo = 0;
            Escala = 1.2;
            piezas = new List<Poligono>();
            luces = new List<Circulo>();

            piezas.Add(CrearRectangulo(-15, -12, -5, -8, Color.Black));
            piezas.Add(CrearRectangulo(-15, 8, -5, 12, Color.Black));
            piezas.Add(CrearRectangulo(6, -12, 16, -8, Color.Black));
            piezas.Add(CrearRectangulo(6, 8, 16, 12, Color.Black));

            List<Vector2D> carroceria = new List<Vector2D> { new Vector2D(-20, -9), new Vector2D(14, -9), new Vector2D(20, -5), new Vector2D(20, 5), new Vector2D(14, 9), new Vector2D(-20, 9) };
            Poligono chasis = new Poligono(carroceria, Color.Red, true);
            chasis.ColorBorde = Color.Black;
            piezas.Add(chasis);

            List<Vector2D> techo = new List<Vector2D> { new Vector2D(-10, -7), new Vector2D(4, -7), new Vector2D(9, -4), new Vector2D(9, 4), new Vector2D(4, 7), new Vector2D(-10, 7) };
            Poligono cabina = new Poligono(techo, Color.LightSkyBlue, true);
            cabina.ColorBorde = Color.Black;
            piezas.Add(cabina);

            luces.Add(new Circulo(new Vector2D(18, -5), 2, Color.Yellow, true));
            luces.Add(new Circulo(new Vector2D(18, 5), 2, Color.Yellow, true));
        }

        public void Dibujar(Lienzo lienzo)
        {
            Matriz matriz = Matriz.Traslacion(Posicion.X, Posicion.Y).Multiplicar(Matriz.Rotacion(Angulo)).Multiplicar(Matriz.Escalamiento(Escala, Escala));

            foreach (Poligono pieza in piezas)
            {
                pieza.Transformado(matriz).Dibujar(lienzo);
            }

            foreach (Circulo luz in luces)
            {
                luz.Transformado(matriz, Escala).Dibujar(lienzo);
            }
        }

        private Poligono CrearRectangulo(double x1, double y1, double x2, double y2, Color color)
        {
            List<Vector2D> vertices = new List<Vector2D> { new Vector2D(x1, y1), new Vector2D(x2, y1), new Vector2D(x2, y2), new Vector2D(x1, y2) };

            return new Poligono(vertices, color, true);
        }
    }
}
