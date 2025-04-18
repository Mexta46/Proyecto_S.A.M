using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Configuraciones
    {
        public void formConf(Form formulario)
        {
            formulario.FormClosing += new FormClosingEventHandler(formClosed);
            formulario.WindowState = FormWindowState.Maximized;
            formulario.FormBorderStyle = FormBorderStyle.None;
        }

        public void botonCircular(Button boton, int alto, int ancho)
        {
            boton.Size=new Size(ancho, alto);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.TextAlign = ContentAlignment.MiddleCenter;
            GraphicsPath path = new GraphicsPath();
            int radio = 20;

            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radio, radio), 180, 90); // Esquina superior izquierda
            path.AddLine(radio, 0, ancho - radio, 0);                // Lado superior
            path.AddArc(new Rectangle(ancho - radio, 0, radio, radio), 270, 90); // Sup. derecha
            path.AddLine(ancho, radio, ancho, alto - radio);         // Lado derecho
            path.AddArc(new Rectangle(ancho - radio, alto - radio, radio, radio), 0, 90); // Inf. derecha
            path.AddLine(ancho - radio, alto, radio, alto);          // Lado inferior
            path.AddArc(new Rectangle(0, alto - radio, radio, radio), 90, 90); // Inf. izquierda
            path.AddLine(0, alto - radio, 0, radio);                 // Lado izquierdo
            path.CloseFigure();

            boton.Region = new Region(path);
        }

        public void botonCuadrado(Button boton, int alto, int ancho)
        {
            boton.Size = new Size(ancho, alto);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            boton.TextAlign = ContentAlignment.MiddleCenter;
            GraphicsPath path = new GraphicsPath();
        }

        private void formClosed(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && Control.ModifierKeys == Keys.Alt)
            {
                e.Cancel = true;
                MessageBox.Show("No puedes cerrar la ventana con Alt + F4");
            }
        }

        ~Configuraciones() { }
    }
}
