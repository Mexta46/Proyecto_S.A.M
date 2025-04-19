using System;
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
    public partial class ucRegistroDevoluciones : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        public ucRegistroDevoluciones()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 80);
            configuraciones.botonCircular(btnEditar, 30, 80);
            configuraciones.botonCircular(btnEliminar, 30, 80);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }
        private void btnEditar_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void ucRegistroDevoluciones_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(ucRegistroDevoluciones_Resize);
            centrar();
        }

        private void ucRegistroDevoluciones_Resize(object sender, EventArgs e)
        {
            centrar();
        }

        private void centrar()
        {
            this.Width = this.Parent.Width;
            this.Height = this.Parent.Height;
            cbProducto.Left = (this.Width / 7) - (cbProducto.Width / 2);
            cbProducto.Top = (this.Height / 6) - (cbProducto.Height / 2);
            cbVenta.Left = (this.Width / 3) - (cbVenta.Width / 2);
            cbVenta.Top = (this.Height / 6) - (cbVenta.Height / 2);
            txtCantidad.Left = (this.Width / 2) - (txtCantidad.Width / 2);
            txtCantidad.Top = (this.Height / 6) - (txtCantidad.Height / 2);
            txtTotal.Left = txtCantidad.Left + (this.Width / 6);
            txtTotal.Top = (this.Height / 6) - (txtTotal.Height / 2);
            lblProducto.Left = cbProducto.Left + (lblProducto.Width / 2);
            lblProducto.Top = cbProducto.Top - lblProducto.Height;
            lblVenta.Left = cbVenta.Left + (lblVenta.Width / 2);
            lblVenta.Top = cbVenta.Top - lblVenta.Height;
            lblCantidad.Left = txtCantidad.Left + (lblCantidad.Width / 2);
            lblCantidad.Top = txtCantidad.Top - lblCantidad.Height;
            lblTotal.Left = txtTotal.Left + (lblTotal.Width / 2);
            lblTotal.Top = txtTotal.Top - lblTotal.Height;
            btnEditar.Left = (this.Width / 2) - (btnEditar.Width / 2);
            btnEditar.Top = (this.Height / 4) - (btnEditar.Height / 2);
            btnAgregar.Left = (btnEditar.Left) - (btnAgregar.Width * 2);
            btnAgregar.Top = (this.Height / 4) - (btnAgregar.Height / 2);
            btnEliminar.Left = (btnEditar.Left) + (btnAgregar.Width * 2);
            btnEliminar.Top = (this.Height / 4) - (btnEliminar.Height / 2);
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 2) - (dgTabla.Height / 2);
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
