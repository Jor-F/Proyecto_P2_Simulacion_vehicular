using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SimuladorVehicular
{
    public partial class FrmHome : Form
    {
        private Lienzo lienzo;
        private Lienzo lienzoPerspectiva;
        private List<Pista> pistas;
        private List<Vector2D> verticesPoligono;
        private Vehiculo vehiculo;
        private Simulador simulador;
        private Perspectiva perspectiva;
        private Recortador recortador;
        private Vector2D puntoInicial;
        private Vector2D puntoActual;
        private bool arrastrando;
        private int indicePuntoEditado;
        private int indicePista;

        public FrmHome()
        {
            InitializeComponent();
        }

        private Pista PistaActual
        {
            get { return pistas[indicePista]; }
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {
            lienzo = new Lienzo(picLienzo.Width, picLienzo.Height);
            lienzoPerspectiva = new Lienzo(picPerspectiva.Width, picPerspectiva.Height);
            verticesPoligono = new List<Vector2D>();
            puntoInicial = new Vector2D(0, 0);
            puntoActual = new Vector2D(0, 0);
            indicePuntoEditado = -1;

            CargarPistas();

            vehiculo = new Vehiculo();
            indicePista = 4;
            simulador = new Simulador(vehiculo, pistas[indicePista]);
            perspectiva = new Perspectiva();
            recortador = new Recortador(new Vector2D(200, 150), new Vector2D(700, 480));

            cmbHerramienta.Items.Add("Pista línea");
            cmbHerramienta.Items.Add("Pista círculo");
            cmbHerramienta.Items.Add("Pista elipse");
            cmbHerramienta.Items.Add("Pista polígono");
            cmbHerramienta.Items.Add("Curva Bézier");
            cmbHerramienta.Items.Add("Curva B-Spline");
            cmbHerramienta.Items.Add("Mover puntos");
            cmbHerramienta.Items.Add("Ventana de recorte");
            cmbHerramienta.SelectedIndex = 4;

            simulador.Velocidad = trkVelocidad.Value;
            simulador.Reiniciar();

            tmrSimulacion.Start();
        }

        private void CargarPistas()
        {
            PistaLinea linea = new PistaLinea(Color.Gold);
            linea.PuntosControl.Add(new Vector2D(120, 560));
            linea.PuntosControl.Add(new Vector2D(800, 120));

            PistaCirculo circulo = new PistaCirculo(Color.Gold);
            circulo.PuntosControl.Add(new Vector2D(457, 326));
            circulo.PuntosControl.Add(new Vector2D(687, 326));

            PistaElipse elipse = new PistaElipse(Color.Gold);
            elipse.PuntosControl.Add(new Vector2D(457, 326));
            elipse.PuntosControl.Add(new Vector2D(797, 546));

            PistaPoligono poligono = new PistaPoligono(Color.LimeGreen);
            poligono.PuntosControl.Add(new Vector2D(150, 150));
            poligono.PuntosControl.Add(new Vector2D(500, 90));
            poligono.PuntosControl.Add(new Vector2D(800, 200));
            poligono.PuntosControl.Add(new Vector2D(760, 520));
            poligono.PuntosControl.Add(new Vector2D(420, 580));
            poligono.PuntosControl.Add(new Vector2D(130, 470));

            CurvaBezier bezier = new CurvaBezier(Color.Orange);
            bezier.PuntosControl.Add(new Vector2D(150, 470));
            bezier.PuntosControl.Add(new Vector2D(60, 110));
            bezier.PuntosControl.Add(new Vector2D(450, 15));
            bezier.PuntosControl.Add(new Vector2D(860, 110));
            bezier.PuntosControl.Add(new Vector2D(860, 560));
            bezier.PuntosControl.Add(new Vector2D(450, 640));
            bezier.PuntosControl.Add(new Vector2D(150, 470));

            CurvaBSpline bspline = new CurvaBSpline(Color.DeepSkyBlue);
            bspline.PuntosControl.Add(new Vector2D(250, 560));
            bspline.PuntosControl.Add(new Vector2D(120, 420));
            bspline.PuntosControl.Add(new Vector2D(250, 240));
            bspline.PuntosControl.Add(new Vector2D(450, 330));
            bspline.PuntosControl.Add(new Vector2D(600, 140));
            bspline.PuntosControl.Add(new Vector2D(800, 240));
            bspline.PuntosControl.Add(new Vector2D(750, 510));
            bspline.PuntosControl.Add(new Vector2D(500, 580));
            bspline.PuntosControl.Add(new Vector2D(250, 560));

            pistas = new List<Pista> { linea, circulo, elipse, poligono, bezier, bspline };
        }

        private void tmrSimulacion_Tick(object sender, EventArgs e)
        {
            simulador.Avanzar();
            Redibujar();
        }

        private void Redibujar()
        {
            lienzo.Limpiar(Color.FromArgb(241, 245, 249));
            DibujarCuadricula();

            if (chkRecorte.Checked)
                lienzo.Recorte = recortador;

            PistaActual.Dibujar(lienzo);

            if (PistaActual.EsValida())
                vehiculo.Dibujar(lienzo);

            lienzo.Recorte = null;

            PistaActual.DibujarControles(lienzo);
            DibujarPoligonoEnProceso();
            DibujarVistaPrevia();

            if (chkRecorte.Checked || cmbHerramienta.Text == "Ventana de recorte")
                DibujarVentana(recortador, Color.Blue);

            lienzo.Actualizar();
            picLienzo.Image = lienzo.Imagen;
            picLienzo.Invalidate();

            perspectiva.Dibujar(lienzoPerspectiva, PistaActual, vehiculo, simulador.T);
            lienzoPerspectiva.Actualizar();
            picPerspectiva.Image = lienzoPerspectiva.Imagen;
            picPerspectiva.Invalidate();

            ActualizarEstado();
        }

        private void DibujarCuadricula()
        {
            Color colorCuadricula = Color.FromArgb(226, 232, 240);

            for (int x = 0; x < lienzo.Ancho; x += 40)
            {
                Rasterizador.DibujarLinea(lienzo, x, 0, x, lienzo.Alto - 1, colorCuadricula);
            }

            for (int y = 0; y < lienzo.Alto; y += 40)
            {
                Rasterizador.DibujarLinea(lienzo, 0, y, lienzo.Ancho - 1, y, colorCuadricula);
            }
        }

        private void ActualizarEstado()
        {
            string estado = simulador.EnMarcha ? "En marcha" : "Detenido";
            double grados = vehiculo.Angulo * 180.0 / Math.PI;
            string posicion = "(" + vehiculo.Posicion.X.ToString("0") + ", " + vehiculo.Posicion.Y.ToString("0") + ")";
            string longitud = PistaActual.EsValida() ? PistaActual.Longitud().ToString("0") + " px" : "-";

            lblEstado.Text = "Estado: " + estado + "     |     Pista: " + cmbHerramienta.Items[indicePista] + "     |     Longitud: " + longitud + "     |     t = " + simulador.T.ToString("0.000") + "     |     Posición: " + posicion + "     |     Ángulo: " + grados.ToString("0.0") + "°";
        }

        private void DibujarPoligonoEnProceso()
        {
            if (verticesPoligono.Count == 0)
                return;

            for (int i = 1; i < verticesPoligono.Count; i++)
            {
                Rasterizador.DibujarLinea(lienzo, verticesPoligono[i - 1], verticesPoligono[i], Color.Black);
            }

            Rasterizador.DibujarLinea(lienzo, verticesPoligono[verticesPoligono.Count - 1], puntoActual, Color.Gray);

            foreach (Vector2D vertice in verticesPoligono)
            {
                Rasterizador.DibujarCirculo(lienzo, (int)vertice.X, (int)vertice.Y, 4, Color.Black, true);
            }
        }

        private void DibujarVistaPrevia()
        {
            if (!arrastrando)
                return;

            if (cmbHerramienta.Text == "Ventana de recorte")
            {
                DibujarVentana(new Recortador(puntoInicial, puntoActual), Color.Red);
                return;
            }

            Pista pista = ConstruirPista();

            if (pista != null)
                pista.Dibujar(lienzo);
        }

        private void DibujarVentana(Recortador ventana, Color color)
        {
            Vector2D a = new Vector2D(ventana.XMin, ventana.YMin);
            Vector2D b = new Vector2D(ventana.XMax, ventana.YMin);
            Vector2D c = new Vector2D(ventana.XMax, ventana.YMax);
            Vector2D d = new Vector2D(ventana.XMin, ventana.YMax);

            Rasterizador.DibujarLinea(lienzo, a, b, color);
            Rasterizador.DibujarLinea(lienzo, b, c, color);
            Rasterizador.DibujarLinea(lienzo, c, d, color);
            Rasterizador.DibujarLinea(lienzo, d, a, color);
        }

        private Pista ConstruirPista()
        {
            Pista pista;

            switch (cmbHerramienta.Text)
            {
                case "Pista línea":
                    pista = new PistaLinea(pistas[0].Color);
                    break;
                case "Pista círculo":
                    pista = new PistaCirculo(pistas[1].Color);
                    break;
                case "Pista elipse":
                    pista = new PistaElipse(pistas[2].Color);
                    break;
                default:
                    return null;
            }

            pista.PuntosControl.Add(puntoInicial);
            pista.PuntosControl.Add(puntoActual);

            return pista;
        }

        private void SeleccionarPista(int indice)
        {
            indicePista = indice;
            btnColor.BackColor = PistaActual.Color;
            simulador.Trayectoria = PistaActual;
            simulador.Reiniciar();
        }

        private void ReemplazarPista(int indice, Pista nueva)
        {
            pistas[indice] = nueva;
            SeleccionarPista(indice);
        }

        private void TerminarPoligono()
        {
            if (verticesPoligono.Count >= 3)
            {
                PistaPoligono poligono = new PistaPoligono(pistas[3].Color);
                poligono.PuntosControl.AddRange(verticesPoligono);
                ReemplazarPista(3, poligono);
            }

            verticesPoligono.Clear();
        }

        private void AgregarPuntoCurva(int indice, Vector2D punto)
        {
            pistas[indice].PuntosControl.Add(punto);
            simulador.ActualizarVehiculo();
        }

        private void picLienzo_MouseDown(object sender, MouseEventArgs e)
        {
            Vector2D punto = new Vector2D(e.X, e.Y);

            switch (cmbHerramienta.Text)
            {
                case "Pista polígono":
                    if (e.Button == MouseButtons.Left)
                        verticesPoligono.Add(punto);
                    else if (e.Button == MouseButtons.Right)
                        TerminarPoligono();
                    break;
                case "Curva Bézier":
                    AgregarPuntoCurva(4, punto);
                    break;
                case "Curva B-Spline":
                    AgregarPuntoCurva(5, punto);
                    break;
                case "Mover puntos":
                    indicePuntoEditado = PistaActual.BuscarPunto(punto);
                    break;
                default:
                    arrastrando = true;
                    puntoInicial = punto;
                    puntoActual = punto;
                    break;
            }
        }

        private void picLienzo_MouseMove(object sender, MouseEventArgs e)
        {
            puntoActual = new Vector2D(e.X, e.Y);

            if (indicePuntoEditado >= 0)
            {
                PistaActual.PuntosControl[indicePuntoEditado] = puntoActual;
                simulador.ActualizarVehiculo();
            }
        }

        private void picLienzo_MouseUp(object sender, MouseEventArgs e)
        {
            indicePuntoEditado = -1;

            if (!arrastrando)
                return;

            arrastrando = false;

            if (puntoInicial.DistanciaA(puntoActual) < 10)
                return;

            if (cmbHerramienta.Text == "Ventana de recorte")
            {
                recortador = new Recortador(puntoInicial, puntoActual);
                return;
            }

            Pista nueva = ConstruirPista();

            if (nueva != null)
                ReemplazarPista(cmbHerramienta.SelectedIndex, nueva);
        }

        private void cmbHerramienta_SelectedIndexChanged(object sender, EventArgs e)
        {
            verticesPoligono.Clear();
            lblAyuda.Text = ObtenerAyuda(cmbHerramienta.Text);

            if (cmbHerramienta.SelectedIndex <= 5)
                SeleccionarPista(cmbHerramienta.SelectedIndex);
        }

        private string ObtenerAyuda(string herramienta)
        {
            switch (herramienta)
            {
                case "Pista línea":
                    return "Arrastre con el clic izquierdo para crear una pista recta.";
                case "Pista círculo":
                    return "Haga clic en el centro y arrastre para definir el radio de la pista circular.";
                case "Pista elipse":
                    return "Haga clic en el centro y arrastre para definir los radios de la pista elíptica.";
                case "Pista polígono":
                    return "Clic izquierdo para agregar vértices. Clic derecho para cerrar la pista poligonal.";
                case "Curva Bézier":
                    return "Cada clic agrega un punto de control a la curva Bézier.";
                case "Curva B-Spline":
                    return "Cada clic agrega un punto de control a la curva B-Spline.";
                case "Mover puntos":
                    return "Arrastre los puntos de control de la última pista seleccionada para modificarla.";
                default:
                    return "Arrastre para definir la ventana de recorte y active la casilla 'Aplicar ventana de recorte'.";
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog dialogo = new ColorDialog();
            dialogo.Color = PistaActual.Color;

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                PistaActual.Color = dialogo.Color;
                btnColor.BackColor = dialogo.Color;
            }
        }

        private void btnLimpiarPista_Click(object sender, EventArgs e)
        {
            PistaActual.PuntosControl.Clear();
            verticesPoligono.Clear();
            simulador.Reiniciar();
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            CargarPistas();
            verticesPoligono.Clear();
            SeleccionarPista(indicePista);
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            simulador.Iniciar();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            simulador.Pausar();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            simulador.Reiniciar();
        }

        private void trkVelocidad_Scroll(object sender, EventArgs e)
        {
            simulador.Velocidad = trkVelocidad.Value;
            lblVelocidad.Text = "Velocidad: " + trkVelocidad.Value;
        }
    }
}
