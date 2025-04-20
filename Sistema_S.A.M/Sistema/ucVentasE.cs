using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema
{
    public partial class ucVentasE : UserControl
    {
        private string empleado;
        Configuraciones conf = new Configuraciones();
        public ucVentasE(string empleado)
        {
            InitializeComponent();
            this.empleado = empleado;
            conf.botonCircular(btnEliminar, 25, 75);
            conf.botonCircular(btnBorrarT, 30, 90);
            conf.botonCircular(btnRealizarC, 30, 120);
        }

        private void ucVentasE_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(ucVentasE_Resize);
            central();
        }

        private void ucVentasE_Resize(object sender, EventArgs e)
        {
            central();
        }
        private void central()
        {
            cbBuscador.Width = this.Width /2;
            cbBuscador.Left = (this.Width / 2) - (cbBuscador.Width / 2);
            cbBuscador.Top = (this.Height / 6) - (cbBuscador.Height / 2);
            dgLista.Width = (this.Width / 3);
            dgLista.Height = (this.Height / 2);
            dgLista.Left = (this.Width / 2) - (dgLista.Width / 2);
            dgLista.Top = (this.Height / 2) - (dgLista.Height / 2);
            lblProducto.Top = cbBuscador.Top - lblProducto.Height;
            lblProducto.Left = (cbBuscador.Left + (cbBuscador.Width / 2)) - (lblProducto.Width / 2);
            lblLista.Left = dgLista.Left;
            lblLista.Top = dgLista.Top - lblLista.Height;
            btnEliminar.Top = dgLista.Top;
            btnEliminar.Left = dgLista.Right + (btnEliminar.Width + (btnEliminar.Width / 2));
            txtTotal.Top = dgLista.Bottom + (txtTotal.Height / 2);
            txtTotal.Left = dgLista.Right - txtTotal.Width;
            lblTotal.Left = txtTotal.Left - lblTotal.Width;
            lblTotal.Top = txtTotal.Top;
            btnRealizarC.Left = btnEliminar.Right - btnRealizarC.Width;
            btnRealizarC.Top = txtTotal.Bottom + txtTotal.Height;
            btnBorrarT.Left = btnRealizarC.Left - (btnBorrarT.Width + (btnBorrarT.Width / 2));
            btnBorrarT.Top = btnRealizarC.Top;
        }
    }
}
