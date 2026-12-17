using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace SimuladorVehicular
{
    internal class Lienzo
    {
        private int[] pixeles;

        public int Ancho { get; private set; }
        public int Alto { get; private set; }
        public Bitmap Imagen { get; private set; }
        public Recortador Recorte { get; set; }

        public Lienzo(int ancho, int alto)
        {
            Ancho = ancho;
            Alto = alto;
            pixeles = new int[ancho * alto];
            Imagen = new Bitmap(ancho, alto, PixelFormat.Format32bppArgb);
        }

        public void Limpiar(Color color)
        {
            int valor = color.ToArgb();

            for (int i = 0; i < pixeles.Length; i++)
            {
                pixeles[i] = valor;
            }
        }

        public void PonerPixel(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= Ancho || y >= Alto)
                return;

            if (Recorte != null && !Recorte.Contiene(x, y))
                return;

            pixeles[y * Ancho + x] = color.ToArgb();
        }

        public void Actualizar()
        {
            Rectangle area = new Rectangle(0, 0, Ancho, Alto);
            BitmapData datos = Imagen.LockBits(area, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            Marshal.Copy(pixeles, 0, datos.Scan0, pixeles.Length);

            Imagen.UnlockBits(datos);
        }
    }
}
