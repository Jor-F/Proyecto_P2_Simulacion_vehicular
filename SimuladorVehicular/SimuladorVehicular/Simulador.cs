using System;

namespace SimuladorVehicular
{
    internal class Simulador
    {
        public Vehiculo Vehiculo { get; private set; }
        public Pista Trayectoria { get; set; }
        public double T { get; private set; }
        public double Velocidad { get; set; }
        public bool EnMarcha { get; private set; }

        public Simulador(Vehiculo vehiculo, Pista trayectoria)
        {
            Vehiculo = vehiculo;
            Trayectoria = trayectoria;
            Velocidad = 3;
            T = 0;
            EnMarcha = false;
        }

        public void Iniciar()
        {
            EnMarcha = true;
        }

        public void Pausar()
        {
            EnMarcha = false;
        }

        public void Reiniciar()
        {
            EnMarcha = false;
            T = 0;
            ActualizarVehiculo();
        }

        public void Avanzar()
        {
            if (!EnMarcha || !Trayectoria.EsValida())
                return;

            double longitud = Trayectoria.Longitud();

            if (longitud < 1)
                return;

            T = T + Velocidad / longitud;

            if (T > 1)
                T = T - 1;

            ActualizarVehiculo();
        }

        public void ActualizarVehiculo()
        {
            if (!Trayectoria.EsValida())
                return;

            Vehiculo.Posicion = Trayectoria.Evaluar(T);

            Vector2D tangente = Trayectoria.Tangente(T);

            if (tangente.Longitud() > 0)
                Vehiculo.Angulo = Math.Atan2(tangente.Y, tangente.X);
        }
    }
}
