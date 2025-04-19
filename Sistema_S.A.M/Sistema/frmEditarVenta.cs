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
    public partial class frmEditarVenta : Form
    {
        Configuraciones configuraciones = new Configuraciones();
        public frmEditarVenta()
        {
            InitializeComponent();
        }

        public frmEditarVenta(int ancho, int alto)
        {
            InitializeComponent();
            this.Width = ancho;
            this.Height = alto;
            this.FormBorderStyle = FormBorderStyle.None;
            configuraciones.botonCircular(btnGuardar, 25, 85);
            configuraciones.botonCircular(btnCancelar, 25, 85);
            configuraciones.botonCircular(btnEliminar, 25, 85);
            configuraciones.botonCircular(btnEditar, 25, 85);
        }

        private void frmEditarVenta_Load_1(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(frmEditarVenta_Resize);
            central();
        }

        private void frmEditarVenta_Resize(object sender, EventArgs e)
        {
            central();
        }

        private void central()
        {
            cbProducto.Width = this.Width / 7;
            txtCantidad.Width = this.Width / 6;
            dgTabla.Width = this.Width /2;
            dgTabla.Height = this.Height / 2;
            cbProducto.Left = (this.Width / 2) - (cbProducto.Width + (cbProducto.Width / 2));
            cbProducto.Top = (this.Height / 7) - (cbProducto.Height / 2);
            txtCantidad.Left = (this.Width / 2) + (txtCantidad.Width / 2);
            txtCantidad.Top = (this.Height / 7) - (txtCantidad.Height / 2);
            lblProducto.Left = cbProducto.Left + (cbProducto.Width / 2) - (lblProducto.Width / 2);
            lblProducto.Top = cbProducto.Top - lblProducto.Height;
            lblCantidad.Left = txtCantidad.Left + (txtCantidad.Width / 2) - (lblCantidad.Width / 2);
            lblCantidad.Top = txtCantidad.Top - lblCantidad.Height;
            btnGuardar.Left = (this.Width / 2) - (btnGuardar.Width + (btnGuardar.Width / 2));
            btnGuardar.Top = this.Height - (btnGuardar.Height * 2);
            btnCancelar.Left = (this.Width / 2) + (btnCancelar.Width / 2);
            btnCancelar.Top = this.Height - (btnCancelar.Height * 2);
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 2) - (dgTabla.Height / 2);
            btnEditar.Left = dgTabla.Left + dgTabla.Width + (btnEditar.Width / 2);
            btnEditar.Top = dgTabla.Top;
            btnEliminar.Left = dgTabla.Left + (btnEliminar.Width / 2) + dgTabla.Width;
            btnEliminar.Top = btnEditar.Top + (btnEliminar.Height * 2);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
