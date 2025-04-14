using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Configuraciones : Form
    {
        public void formConf(Form formulario)
        {
            formulario.FormClosing += new FormClosingEventHandler(formClosed);
            formulario.WindowState = FormWindowState.Maximized;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.TopMost = true;
        }

        public void botonConf(Button boton, int size)
        {
            boton.Size=new Size(size, size);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, boton.Width, boton.Height);
            boton.Region = new Region(path);
        }

        private void formClosed(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && ModifierKeys == Keys.Alt)
            {
                e.Cancel = true;
                MessageBox.Show("No puedes cerrar la ventana con Alt + F4");
            }
        }
    }
}
