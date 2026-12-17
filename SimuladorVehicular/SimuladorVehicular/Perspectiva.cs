using System;
using System.Collections.Generic;
using System.Drawing;

namespace SimuladorVehicular
{
    internal class Perspectiva
    {
        public double DistanciaFocal { get; set; }
        public double AlturaCamara { get; set; }
        public double DistanciaAtras { get; set; }
        public double Cercania { get; set; }

        public Perspectiva()
        {
            DistanciaFocal = 160;
            AlturaCamara = 30;
            DistanciaAtras = 90;
            Cercania = 10;
        }

        public Vector2D Proyectar(Vector3D punto, Lienzo lienzo)
        {
            Matriz4x4 matriz = Matriz4x4.Perspectiva(DistanciaFocal);
            Vector3D respectoCamara = new Vector3D(punto.X, punto.Y - AlturaCamara, punto.Z);
            Vector2D proyectado = matriz.Proyectar(respectoCamara);

            double x = lienzo.Ancho / 2.0 + proyectado.X;
            double y = Horizonte(lienzo) - proyectado.Y;

            return new Vector2D(x, y);
        }

        public void Dibujar(Lienzo lienzo, Pista curva, Vehiculo vehiculo, double t)
        {
            lienzo.Limpiar(Color.SkyBlue);

            double horizonte = Horizonte(lienzo);
            List<Vector2D> suelo = new List<Vector2D> { new Vector2D(0, horizonte), new Vector2D(lienzo.Ancho, horizonte), new Vector2D(lienzo.Ancho, lienzo.Alto), new Vector2D(0, lienzo.Alto) };
            Rasterizador.RellenarPoligono(lienzo, suelo, Color.ForestGreen);

            if (curva.EsValida())
                DibujarVia(lienzo, curva, vehiculo, t);

            DibujarVehiculo(lienzo);
        }

        private double Horizonte(Lienzo lienzo)
        {
            return lienzo.Alto * 0.4;
        }

        private Vector3D ACamara(Vector2D punto, Vehiculo vehiculo)
        {
            double dx = punto.X - vehiculo.Posicion.X;
            double dy = punto.Y - vehiculo.Posicion.Y;
            double c = Math.Cos(vehiculo.Angulo);
            double s = Math.Sin(vehiculo.Angulo);

            double adelante = dx * c + dy * s;
            double lateral = -dx * s + dy * c;

            return new Vector3D(lateral, 0, adelante + DistanciaAtras);
        }

        private void DibujarVia(Lienzo lienzo, Pista curva, Vehiculo vehiculo, double t)
        {
            double longitud = curva.Longitud();

            if (longitud < 1)
                return;

            double paso = 6 / longitud;
            double inicio = Math.Max(0, t - DistanciaAtras / longitud);
            double fin = Math.Min(1, t + 700 / longitud);

            List<Vector3D> izquierda = new List<Vector3D>();
            List<Vector3D> derecha = new List<Vector3D>();
            List<Vector3D> centro = new List<Vector3D>();

            for (double actual = inicio; actual <= fin; actual += paso)
            {
                Vector2D punto = curva.Evaluar(actual);
                Vector2D desplazamiento = curva.Normal(actual).Multiplicar(curva.AnchoVia / 2);

                izquierda.Add(ACamara(punto.Restar(desplazamiento), vehiculo));
                derecha.Add(ACamara(punto.Sumar(desplazamiento), vehiculo));
                centro.Add(ACamara(punto, vehiculo));
            }

            for (int i = izquierda.Count - 2; i >= 0; i--)
            {
                if (izquierda[i].Z < Cercania || derecha[i].Z < Cercania || izquierda[i + 1].Z < Cercania || derecha[i + 1].Z < Cercania)
                    continue;

                Vector2D a = Proyectar(izquierda[i], lienzo);
                Vector2D b = Proyectar(izquierda[i + 1], lienzo);
                Vector2D c = Proyectar(derecha[i + 1], lienzo);
                Vector2D d = Proyectar(derecha[i], lienzo);

                Color colorTramo = (i / 3) % 2 == 0 ? Color.DimGray : Color.Gray;
                Rasterizador.RellenarPoligono(lienzo, new List<Vector2D> { a, b, c, d }, colorTramo);
                Rasterizador.DibujarLinea(lienzo, a, b, Color.White);
                Rasterizador.DibujarLinea(lienzo, d, c, Color.White);

                if (i % 4 < 2)
                    Rasterizador.DibujarLinea(lienzo, Proyectar(centro[i], lienzo), Proyectar(centro[i + 1], lienzo), Color.Yellow);
            }
        }

        private void DibujarVehiculo(Lienzo lienzo)
        {
            double atras = DistanciaAtras - 20;
            double frente = DistanciaAtras + 20;
            double alto = 14;

            Vector2D a = Proyectar(new Vector3D(-10, 0, atras), lienzo);
            Vector2D b = Proyectar(new Vector3D(10, 0, atras), lienzo);
            Vector2D c = Proyectar(new Vector3D(10, alto, atras), lienzo);
            Vector2D d = Proyectar(new Vector3D(-10, alto, atras), lienzo);
            Vector2D e = Proyectar(new Vector3D(-10, alto, frente), lienzo);
            Vector2D f = Proyectar(new Vector3D(10, alto, frente), lienzo);

            Vector2D ruedaA = Proyectar(new Vector3D(-11, 0, atras), lienzo);
            Vector2D ruedaB = Proyectar(new Vector3D(-6, 5, atras), lienzo);
            Vector2D ruedaC = Proyectar(new Vector3D(6, 0, atras), lienzo);
            Vector2D ruedaD = Proyectar(new Vector3D(11, 5, atras), lienzo);

            Rasterizador.RellenarPoligono(lienzo, new List<Vector2D> { d, c, f, e }, Color.DarkRed);
            Rasterizador.RellenarPoligono(lienzo, new List<Vector2D> { a, b, c, d }, Color.Red);
            Rasterizador.RellenarPoligono(lienzo, Rectangulo(ruedaA, ruedaB), Color.Black);
            Rasterizador.RellenarPoligono(lienzo, Rectangulo(ruedaC, ruedaD), Color.Black);

            Rasterizador.DibujarLinea(lienzo, a, b, Color.Black);
            Rasterizador.DibujarLinea(lienzo, b, c, Color.Black);
            Rasterizador.DibujarLinea(lienzo, c, d, Color.Black);
            Rasterizador.DibujarLinea(lienzo, d, a, Color.Black);
            Rasterizador.DibujarLinea(lienzo, d, e, Color.Black);
            Rasterizador.DibujarLinea(lienzo, e, f, Color.Black);
            Rasterizador.DibujarLinea(lienzo, f, c, Color.Black);

            Vector2D luzIzquierda = Proyectar(new Vector3D(-7, 9, atras), lienzo);
            Vector2D luzDerecha = Proyectar(new Vector3D(7, 9, atras), lienzo);
            Rasterizador.DibujarCirculo(lienzo, (int)luzIzquierda.X, (int)luzIzquierda.Y, 3, Color.Orange, true);
            Rasterizador.DibujarCirculo(lienzo, (int)luzDerecha.X, (int)luzDerecha.Y, 3, Color.Orange, true);
        }

        private List<Vector2D> Rectangulo(Vector2D esquinaA, Vector2D esquinaB)
        {
            return new List<Vector2D> { new Vector2D(esquinaA.X, esquinaA.Y), new Vector2D(esquinaB.X, esquinaA.Y), new Vector2D(esquinaB.X, esquinaB.Y), new Vector2D(esquinaA.X, esquinaB.Y) };
        }
    }
}
