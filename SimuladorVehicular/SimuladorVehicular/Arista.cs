namespace SimuladorVehicular
{
    internal class Arista
    {
        public int YInicio { get; set; }
        public int YFin { get; set; }
        public double X { get; set; }
        public double InversaPendiente { get; set; }

        public Arista(Vector2D a, Vector2D b)
        {
            Vector2D arriba = a.Y < b.Y ? a : b;
            Vector2D abajo = a.Y < b.Y ? b : a;

            InversaPendiente = (abajo.X - arriba.X) / (abajo.Y - arriba.Y);
            YInicio = (int)System.Math.Ceiling(arriba.Y);
            YFin = (int)System.Math.Ceiling(abajo.Y) - 1;
            X = arriba.X + (YInicio - arriba.Y) * InversaPendiente;
        }

        public bool EstaActiva(int y)
        {
            return y >= YInicio && y <= YFin;
        }

        public void Avanzar()
        {
            X = X + InversaPendiente;
        }
    }
}
