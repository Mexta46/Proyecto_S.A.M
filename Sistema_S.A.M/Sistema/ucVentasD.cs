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
    public partial class ucVentasD : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        public ucVentasD()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnEliminar, 25, 85);
            configuraciones.botonCircular(btnEditar, 25, 85);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            frmEditarVenta editar = new frmEditarVenta(this.Width / 2, this.Height / 2);
            DialogResult result = editar.ShowDialog();
            if (result == DialogResult.OK)
            {
                MessageBox.Show("Venta editada");
            }
        }

        private void ucVentasD_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(ucVentasD_Resize);
            central();
        }
        private void ucVentasD_Resize(object sender, EventArgs e)
        {
            central();
        }
        private void central()
        {
            this.Width = this.Parent.Width;
            this.Height = this.Parent.Height;
            cbBuscador.Left = this.Width /2 - cbBuscador.Width/2;
            cbBuscador.Top = this.Height / 8 - cbBuscador.Height / 2;
            lblBuscador.Left = this.Width / 2 - lblBuscador.Width / 2;
            lblBuscador.Top = cbBuscador.Top - lblBuscador.Height;
            btnEditar.Left = (this.Width / 2) - (btnEditar.Width + (btnEditar.Width / 2));
            btnEditar.Top = (this.Height / 5) - btnEditar.Height;
            btnEliminar.Left = (this.Width / 2) + (btnEliminar.Width / 2);
            btnEliminar.Top = (this.Height / 5) - btnEliminar.Height;
            dgTabla.Left = this.Width / 2 - dgTabla.Width / 2;
            dgTabla.Top = this.Height / 2 - dgTabla.Height / 2;
        }
    }
}
