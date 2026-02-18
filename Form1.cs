using System.Drawing.Drawing2D;
using System.Reflection.Metadata;
using Timer = System.Windows.Forms.Timer;

namespace BarcoAnimacion
{
    public partial class Form1 : Form
    {

        private float posicionBarcoX;    // Posición horizontal del barco.
        private float velocidadBarcoX;   // Velocidad horizontal del barco.

        private float faseFlotacion;     // Controla el “sube y baja” del barco.
        private float faseOlas;          // Controla el movimiento de las olas.

        private float inicioMarY;        // Coordenada Y donde empieza ek mar
        public Form1()
        {
            InitializeComponent();
            
            this.DoubleBuffered = true;     // Evita parpadeo al redibujar.

            posicionBarcoX = -240f;        // El barco inicia fuera de la pantalla (lado izquierdo).
            velocidadBarcoX = 1.6f;        // Velocidad del barco (puedes cambiarla).
            faseFlotacion = 0f;            // Comienza en 0 la fase del movimiento vertical.
            faseOlas = 0f;                 // Comienza en 0 la fase del movimiento del mar.
            inicioMarY = 260f;             // Valor inicial del mar (luego se ajusta con el tamaño).

            timer1 = new Timer();    // Se crea el temporizador.
            timer1.Interval = 16;    // 16 ms ≈ 60 FPS (animación fluida).
            timer1.Tick += timer1_Tick; // Evento que se ejecuta cada “tick”.
            timer1.Start();          // Inicia la animación.

            //this.Paint += Form1_Paint;     // Evento Paint: aquí se dibuja todo.
            //this.Resize += (s,e) => this.Invalidate(); // Al redimensionar, vuelve a dibujar.

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            posicionBarcoX += velocidadBarcoX; // Mueve el barco hacia la derecha.

            if (posicionBarcoX > this.ClientSize.Width + 260) // Si ya salió por la derecha…
            {
                posicionBarcoX = -260f; // Vuelve a aparecer por la izquierda.
            }

            faseFlotacion += 0.08f;     // Aumenta fase de flotación (sube/baja).
            faseOlas += 0.06f;          // Aumenta fase de olas (movimiento del mar).

            if (faseFlotacion > MathF.PI * 2) faseFlotacion -= MathF.PI * 2; // Mantiene fase en rango.
            if (faseOlas > MathF.PI * 2) faseOlas -= MathF.PI * 2;           // Mantiene fase en rango.

            this.Invalidate();          // Obliga a redibujar el formulario.
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;                    // Objeto Graphics para dibujar.
            g.SmoothingMode = SmoothingMode.AntiAlias; // Suaviza bordes (mejor calidad visual).

            inicioMarY = MathF.Min(this.ClientSize.Height * 0.55f, this.ClientSize.Height - 180); // Ajusta mar.

            DibujarCielo(g);            // Dibuja el cielo (fondo).
            DibujarNubes(g);            // Dibuja las nubes.
            DibujarMar(g);              // Dibuja el mar con olas animadas.
           

            float flotacion = MathF.Sin(faseFlotacion) * 6f;  // Movimiento vertical del barco.
            float posicionBarcoY = inicioMarY - 70f + flotacion; // Posición Y del barco (flotando).


            DibujarBarco(g, posicionBarcoX, posicionBarcoY);  // Dibuja el barco en la posición actual.


        }

        private void DibujarCielo(Graphics g)
        {
            using (SolidBrush brochaCielo = new SolidBrush(Color.FromArgb(170, 220, 245))) // Color cielo.
            {
                g.FillRectangle(brochaCielo, 0, 0, this.ClientSize.Width, this.ClientSize.Height); // Rellena.
            }
        }

        private void DibujarNubes(Graphics g)
        {
            using (Pen lapizBorde = new Pen(Color.Black, 3))      // Borde negro.
            using (SolidBrush brochaNube = new SolidBrush(Color.White)) // Relleno blanco.
            {
                Rectangle nubeIzquierda = new Rectangle(80, 60, 220, 120); // Tamaño/posición nube 1.
                DibujarNubeSimple(g, nubeIzquierda, brochaNube, lapizBorde); // Dibuja nube 1.

                Rectangle nubeDerecha = new Rectangle(this.ClientSize.Width - 320, 70, 240, 120); // Nube 2.
                DibujarNubeSimple(g, nubeDerecha, brochaNube, lapizBorde); // Dibuja nube 2.
            }
        }

        private void DibujarNubeSimple(Graphics g, Rectangle area, Brush relleno, Pen borde) // Nube con elipses.
        {
            int x = area.X;              // X base de la nube.
            int y = area.Y;              // Y base de la nube.
            int w = area.Width;          // Ancho de la nube.
            int h = area.Height;         // Alto de la nube.

            Rectangle e1 = new Rectangle(x + (int)(0.05f * w), y + (int)(0.35f * h), (int)(0.40f * w), (int)(0.50f * h)); // Elipse 1.
            Rectangle e2 = new Rectangle(x + (int)(0.25f * w), y + (int)(0.10f * h), (int)(0.35f * w), (int)(0.60f * h)); // Elipse 2.
            Rectangle e3 = new Rectangle(x + (int)(0.45f * w), y + (int)(0.25f * h), (int)(0.45f * w), (int)(0.55f * h)); // Elipse 3.
            Rectangle e4 = new Rectangle(x + (int)(0.15f * w), y + (int)(0.35f * h), (int)(0.75f * w), (int)(0.55f * h)); // Elipse 4.

            g.FillEllipse(relleno, e1);  // Rellena elipse 1.
            g.FillEllipse(relleno, e2);  // Rellena elipse 2.
            g.FillEllipse(relleno, e3);  // Rellena elipse 3.
            g.FillEllipse(relleno, e4);  // Rellena elipse 4.

            g.DrawEllipse(borde, e1);    // Dibuja borde elipse 1.
            g.DrawEllipse(borde, e2);    // Dibuja borde elipse 2.
            g.DrawEllipse(borde, e3);    // Dibuja borde elipse 3.
            g.DrawEllipse(borde, e4);    // Dibuja borde elipse 4.
        }


        private void DibujarMar(Graphics g)
        {
            // Mar (bloque)
            using (SolidBrush brochaMar = new SolidBrush(Color.FromArgb(120, 170, 220))) // Color del mar.
            {
                g.FillRectangle(brochaMar, 0, inicioMarY, this.ClientSize.Width, this.ClientSize.Height - inicioMarY); // Mar.
            }

            using (Pen lapizOla = new Pen(Color.Black, 3)) // Lapiz para olas.
            {
                float baseOlas = inicioMarY + 40f; // Altura inicial de las olas.
                float amplitud = 10f;              // Tamaño del movimiento vertical de olas.

                for (int fila = 0; fila < 3; fila++) // Tres filas de olas.
                {
                    float y = baseOlas + fila * 45f; // Y de cada fila.
                    float ampFila = amplitud * (1f - fila * 0.15f); // Amplitud un poco menor abajo.
                    float faseFila = faseOlas + fila * 0.7f;        // Desfase para que no se vean iguales.

                    DibujarOlas(g, lapizOla, y, ampFila, faseFila); // Dibuja la fila de olas.
                }
            }
        }
        private void DibujarOlas(Graphics g, Pen lapiz, float y, float amplitud, float fase) // Olas con DrawCurve.
        {
            int paso = 40;                            // Distancia entre puntos.
            int ancho = this.ClientSize.Width;        // Ancho del formulario.

            int cantidadPuntos = (ancho / paso) + 3;  // Calcula cuántos puntos se necesitan.
            PointF[] puntos = new PointF[cantidadPuntos]; // Arreglo de puntos para la curva.

            int indice = 0;                           // Índice para llenar el arreglo.

            for (int x = -paso; x <= ancho + paso; x += paso) // Recorre el ancho con margen.
            {
                float yy = y + MathF.Sin((x * 0.03f) + fase) * amplitud; // Calcula la altura de ola.
                puntos[indice++] = new PointF(x, yy);                    // Guarda el punto.
            }

            g.DrawCurve(lapiz, puntos, 0.5f);         // Dibuja la curva.
             
        }

        private void DibujarBarco(Graphics g, float x, float y)
        {
            // El barco se dibuja en un "sistema local" (x,y)
            // y es la parte superior del casco aproximadamente
            using (Pen lapizBorde = new Pen(Color.Black, 3))                     // Bordes negros.
            using (SolidBrush brochaCasco = new SolidBrush(Color.FromArgb(205, 120, 60))) // Color casco.
            using (SolidBrush brochaVela = new SolidBrush(Color.White))          // Velas blancas.
            using (SolidBrush brochaMastil = new SolidBrush(Color.FromArgb(205, 120, 60))) // Mástil café.
            {
                PointF[] casco =                                                   // Puntos del casco.
                {
                    new PointF(x + 20,  y + 60),                                   // Punto 1.
                    new PointF(x + 220, y + 60),                                   // Punto 2.
                    new PointF(x + 205, y + 110),                                  // Punto 3.
                    new PointF(x + 35,  y + 110),                                  // Punto 4.
                };

                g.FillPolygon(brochaCasco, casco);                                 // Rellena casco.
                g.DrawPolygon(lapizBorde, casco);                                  // Dibuja borde casco.

                g.DrawLine(lapizBorde, x + 35, y + 110, x + 205, y + 110);         // Línea inferior casco.

                RectangleF mastil = new RectangleF(x + 118, y - 70, 14, 140);      // Rectángulo del mástil.
                g.FillRectangle(brochaMastil, mastil);                             // Rellena mástil.
                g.DrawRectangle(lapizBorde, mastil.X, mastil.Y, mastil.Width, mastil.Height); // Borde mástil.

                PointF[] velaIzquierda =                                           // Triángulo vela izquierda.
                {
                    new PointF(x + 118, y - 55),                                   // Punto arriba (mástil).
                    new PointF(x + 118, y + 10),                                   // Punto abajo (mástil).
                    new PointF(x + 55,  y + 10),                                   // Punto hacia la izquierda.
                };

                g.FillPolygon(brochaVela, velaIzquierda);                          // Rellena vela izquierda.
                g.DrawPolygon(lapizBorde, velaIzquierda);                          // Borde vela izquierda.

                PointF[] velaDerecha =                                             // Triángulo vela derecha.
                {
                    new PointF(x + 132, y - 55),                                   // Punto arriba (mástil).
                    new PointF(x + 132, y + 10),                                   // Punto abajo (mástil).
                    new PointF(x + 195, y + 10),                                   // Punto hacia la derecha.
                };

                g.FillPolygon(brochaVela, velaDerecha);                            // Rellena vela derecha.
                g.DrawPolygon(lapizBorde, velaDerecha);                            // Borde vela derecha.

                g.DrawLine(lapizBorde, x + 20, y + 60, x + 220, y + 60);           // Línea superior del casco.

                PointF[] curvaInferior =                                           // Curva decorativa inferior.
                {
                    new PointF(x + 40,  y + 110),                                  // Punto 1.
                    new PointF(x + 85,  y + 118),                                  // Punto 2.
                    new PointF(x + 130, y + 112),                                  // Punto 3.
                    new PointF(x + 175, y + 120),                                  // Punto 4.
                    new PointF(x + 200, y + 110),                                  // Punto 5.
                };

                g.DrawCurve(lapizBorde, curvaInferior, 0.5f);                      // Dibuja curva inferior.
            }
        }

    }
}
