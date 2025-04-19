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
    public partial class ucEmpleados : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        public ucEmpleados()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 90);
            configuraciones.botonCircular(btnEditar, 30, 90);
            configuraciones.botonCircular(btnEliminar, 30, 90);
        }

        private void ucEmpleados_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(ucEmpleados_Resize);
            central();
        }

        private void ucEmpleados_Resize(object sender, EventArgs e)
        {
            central();
        }

        public void central()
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
            txtPrimerNombre.Left = (this.Width / 5) - (txtPrimerNombre.Width / 2);
            txtPrimerNombre.Top = (this.Height / 7) - (txtPrimerNombre.Height / 2);
            txtSegundoNombre.Left = txtPrimerNombre.Left + (this.Width / 5) - (txtSegundoNombre.Width / 2);
            txtSegundoNombre.Top = (this.Height / 7) - (txtSegundoNombre.Height / 2);
            txtTercerNombre.Left = txtSegundoNombre.Left + (this.Width / 5) - (txtTercerNombre.Width / 2);
            txtTercerNombre.Top = (this.Height / 7) - (txtTercerNombre.Height / 2);
            txtApellidoP.Left = txtTercerNombre.Left + (this.Width / 5) - (txtApellidoP.Width / 2);
            txtApellidoP.Top = (this.Height / 7) - (txtApellidoP.Height / 2);
            txtApellidoM.Left = (this.Width / 5) - (txtApellidoM.Width / 2);
            txtApellidoM.Top = (this.Height / 5) - (txtApellidoM.Height / 2);
            txtContra.Left = txtApellidoM.Left + (this.Width / 5) - (txtContra.Width / 2);
            txtContra.Top = (this.Height / 5) - (txtContra.Height / 2);
            txtNumeroT.Left = txtContra.Left + (this.Width / 5) - (txtNumeroT.Width / 2);
            txtNumeroT.Top = (this.Height / 5) - (txtNumeroT.Height / 2);
            lblPrimerN.Left = txtPrimerNombre.Left + (txtPrimerNombre.Width / 2) - (lblPrimerN.Width / 2);
            lblPrimerN.Top = txtPrimerNombre.Top - lblPrimerN.Height;
            lblSegundoN.Left = txtSegundoNombre.Left + (txtSegundoNombre.Width / 2) - (lblSegundoN.Width / 2);
            lblSegundoN.Top = txtSegundoNombre.Top - lblSegundoN.Height;
            lblTercerN.Left = txtTercerNombre.Left + (txtTercerNombre.Width / 2) - (lblTercerN.Width / 2);
            lblTercerN.Top = txtTercerNombre.Top - lblTercerN.Height;
            lblApellidoP.Left = txtApellidoP.Left + (txtApellidoP.Width / 2) - (lblApellidoP.Width / 2);
            lblApellidoP.Top = txtApellidoP.Top - lblApellidoP.Height;
            lblApellidoM.Left = txtApellidoM.Left + (txtApellidoM.Width / 2) - (lblApellidoM.Width / 2);
            lblApellidoM.Top = txtApellidoM.Top - lblApellidoM.Height;
            lblContra.Left = txtContra.Left + (txtContra.Width / 2) - (lblContra.Width / 2);
            lblContra.Top = txtContra.Top - lblContra.Height;
            lblTelefono.Left = txtNumeroT.Left + (txtNumeroT.Width / 2) - (lblTelefono.Width / 2);
            lblTelefono.Top = txtNumeroT.Top - lblTelefono.Height;
        }
    }
}
