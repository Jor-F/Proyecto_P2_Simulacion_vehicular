using System.Drawing;

namespace SimuladorVehicular
{
    internal class PistaLinea : Pista
    {
        public PistaLinea(Color color) : base(color)
        {
        }

        public override bool EsCerrada
        {
            get { return false; }
        }

        public override Vector2D Evaluar(double t)
        {
            Vector2D inicio = PuntosControl[0];
            Vector2D fin = PuntosControl[1];

            return inicio.Sumar(fin.Restar(inicio).Multiplicar(t));
        }

        public override Vector2D Tangente(double t)
        {
            return PuntosControl[1].Restar(PuntosControl[0]);
        }
    }
}
