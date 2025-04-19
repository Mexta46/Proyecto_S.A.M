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
    public partial class ucProductos : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        public ucProductos()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 90);
            configuraciones.botonCircular(btnEditar, 30, 90);
            configuraciones.botonCircular(btnEliminar, 30, 90);
        }

        private void ucProductos_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(ucProductos_Resize);
            central();
        }
        private void ucProductos_Resize(object sender, EventArgs e)
        {
            central();
        }
        private void central() 
        {
            this.Height = this.Parent.Height;
            this.Width = this.Parent.Width;
            dgTabla.Width = this.Width / 2;
            dgTabla.Height = this.Height / 4;
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 2);
            btnEditar.Left = (this.Width / 2) - (btnEditar.Width / 2);
            btnEditar.Top = (this.Height / 2) - (btnEditar.Height + (btnEditar.Height / 2));
            btnAgregar.Left = (this.Width / 2) - (btnAgregar.Width * 2);
            btnAgregar.Top = (this.Height / 2) - (btnAgregar.Height + (btnAgregar.Height / 2));
            btnEliminar.Left = (this.Width / 2) + btnEliminar.Width;
            btnEliminar.Top = (this.Height / 2) - (btnEliminar.Height + (btnEliminar.Height / 2));
            txtNombreP.Left = (this.Width / 5) - (txtNombreP.Width / 2);
            txtNombreP.Top = (this.Height / 7) - (txtNombreP.Height / 2);
            txtNombreM.Left = txtNombreP.Left + (this.Width / 5) - (txtNombreM.Width / 2);
            txtNombreM.Top = (this.Height / 7) - (txtNombreM.Height / 2);
            txtCodigoB.Left = txtNombreM.Left + (this.Width / 5) - (txtCodigoB.Width / 2);
            txtCodigoB.Top = (this.Height / 7) - (txtCodigoB.Height / 2);
            txtPrecioB.Left = txtCodigoB.Left + (this.Width / 5) - (txtPrecioB.Width / 2);
            txtPrecioB.Top = (this.Height / 7) - (txtPrecioB.Height / 2);
            txtPrecioN.Left = (this.Width / 5) - (txtPrecioN.Width / 2);
            txtPrecioN.Top = (this.Height / 5) - (txtPrecioN.Height / 2);
            txtProveedor.Left = txtPrecioN.Left + (this.Width / 5) - (txtProveedor.Width / 2);
            txtProveedor.Top = (this.Height / 5) - (txtProveedor.Height / 2);
            txtCantidad.Left = txtProveedor.Left + (this.Width / 5) - (txtCantidad.Width / 2);
            txtCantidad.Top = (this.Height / 5) - (txtCantidad.Height / 2);
            txtUbicacion.Left = txtCantidad.Left + (this.Width / 5) - (txtUbicacion.Width / 2);
            txtUbicacion.Top = (this.Height / 5) - (txtUbicacion.Height / 2);
            lblProducto.Left = txtNombreP.Left + (txtNombreP.Width / 2) - (lblProducto.Width / 2);
            lblProducto.Top = txtNombreP.Top - lblProducto.Height;
            lblMarca.Left = txtNombreM.Left + (txtNombreM.Width / 2) - (lblMarca.Width / 2);
            lblMarca.Top = txtNombreP.Top - lblMarca.Height;
            lblCodigo.Left = txtCodigoB.Left + (txtCodigoB.Width / 2) - (lblCodigo.Width / 2);
            lblCodigo.Top = txtCodigoB.Top - lblCodigo.Height;
            lblPrecioBruto.Left = txtPrecioB.Left + (txtPrecioB.Width / 2) - (lblPrecioBruto.Width / 2);
            lblPrecioBruto.Top = txtPrecioB.Top - lblPrecioBruto.Height;
            lblPrecioNeto.Left = txtPrecioN.Left + (txtPrecioN.Width / 2) - (lblPrecioNeto.Width / 2);
            lblPrecioNeto.Top = txtPrecioN.Top - lblPrecioNeto.Height;
            lblProveedor.Left = txtProveedor.Left + (txtProveedor.Width / 2) - (lblProveedor.Width / 2);
            lblProveedor.Top = txtProveedor.Top - lblProveedor.Height;
            lblCantidad.Left = txtCantidad.Left + (txtCantidad.Width / 2) - (lblCantidad.Width / 2);
            lblCantidad.Top = txtCantidad.Top - lblCantidad.Height;
            lblUbicacion.Left = txtUbicacion.Left + (txtUbicacion.Width / 2) - (lblUbicacion.Width / 2);
            lblUbicacion.Top = txtUbicacion.Top - lblUbicacion.Height;
        }
    }
}
