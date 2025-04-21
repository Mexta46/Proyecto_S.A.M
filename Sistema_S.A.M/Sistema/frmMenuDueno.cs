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
    public partial class frmMenuDueno : Form
    {
        Configuraciones configuraciones = new Configuraciones();
        public frmMenuDueno()
        {
            InitializeComponent();
            configuraciones.formConf(this);
            configuraciones.botonCuadrado(btnMinimizar, 45, 45);
            configuraciones.botonCuadrado(btnClose, 45, 45);
            configuraciones.botonCircular(btnGanancias, 30, 90);
            configuraciones.botonCircular(btnEmpleados, 30, 90);
            configuraciones.botonCircular(btnRegistroDevoluciones, 50, 90);
            configuraciones.botonCircular(btnProductos, 30, 90);
            configuraciones.botonCircular(btnVentas, 30, 90);
            configuraciones.botonCircular(btnCamaras, 30, 90);
            configuraciones.botonCircular(btnSalida, 30, 90);
            configuraciones.botonCircular(btnProveedores, 30, 90);
        }

        private void frmMenuDueno_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(frmLogin_Resize);
            central();
        }

        private void frmLogin_Resize(object sender, EventArgs e)
        {
            central();
        }

        private void central()
        {
            panelSuperior.Width = this.Width;
            panelSuperior.Top = 0;
            panelSuperior.Left = 0;
            lblNavegador.Font = new Font("Imprint MT Shadow", panelSuperior.Height / 2, FontStyle.Regular);
            lblNavegador.Left = panelSuperior.Width / 90;
            lblNavegador.Top = panelSuperior.Height / 2 - lblNavegador.Height / 2;
            lblNavegador.Text = "Papelería/Dueño";
            btnClose.Left = panelSuperior.Width - 45;
            btnClose.Top = 0;
            btnMinimizar.Left = panelSuperior.Width - 90;
            btnMinimizar.Top = 0;
            panelOpciones.Left = 0;
            panelOpciones.Top = 39;
            panelOpciones.Height = this.Height - 39;
            panelPrincipal.Left = panelOpciones.Width;
            panelPrincipal.Top = 39;
            panelPrincipal.Width = this.Width - panelOpciones.Width;
            panelPrincipal.Height = this.Height - panelSuperior.Height;
            pbGoofy.Left = panelPrincipal.Width - pbGoofy.Width;
            pbGoofy.Top = panelPrincipal.Height - pbGoofy.Height;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGanancias_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = false;
            ucGanancias ganancias = new ucGanancias();
            ganancias.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(ganancias);
        }

        private void btnRegistroDevoluciones_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = false;
            ucRegistroDevoluciones devoluciones = new ucRegistroDevoluciones();
            devoluciones.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(devoluciones);
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = false;
            ucVentasD ventas = new ucVentasD();
            ventas.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(ventas);
        }

        private void btnCamaras_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = false;
            ucCamaras camaras = new ucCamaras();
            camaras.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(camaras);
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = false;
            ucEmpleados empleados = new ucEmpleados();
            empleados.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(empleados);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = false;
            ucProductos productos = new ucProductos();
            productos.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(productos);
        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            frmPrincipal principal = new frmPrincipal();
            this.Hide();
            principal.Show();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            ucProveedores proveedores = new ucProveedores();
            proveedores.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(proveedores);
        }
    }
}
