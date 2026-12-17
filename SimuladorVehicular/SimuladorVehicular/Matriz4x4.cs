namespace SimuladorVehicular
{
    internal class Matriz4x4
    {
        private double[,] m;

        private Matriz4x4()
        {
            m = new double[4, 4];
        }

        public static Matriz4x4 Perspectiva(double distanciaFocal)
        {
            Matriz4x4 r = new Matriz4x4();

            r.m[0, 0] = 1;
            r.m[1, 1] = 1;
            r.m[2, 2] = 1;
            r.m[3, 2] = 1 / distanciaFocal;

            return r;
        }

        public Vector2D Proyectar(Vector3D punto)
        {
            double x = m[0, 0] * punto.X + m[0, 1] * punto.Y + m[0, 2] * punto.Z + m[0, 3];
            double y = m[1, 0] * punto.X + m[1, 1] * punto.Y + m[1, 2] * punto.Z + m[1, 3];
            double w = m[3, 0] * punto.X + m[3, 1] * punto.Y + m[3, 2] * punto.Z + m[3, 3];

            return new Vector2D(x / w, y / w);
        }
    }
}
