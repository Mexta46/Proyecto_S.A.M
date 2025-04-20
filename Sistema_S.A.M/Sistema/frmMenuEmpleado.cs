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
    public partial class frmMenuEmpleado : Form
    {
        private string empleado;
        Configuraciones configuraciones = new Configuraciones();
        public frmMenuEmpleado(string empleado)
        {
            InitializeComponent();
            this.empleado = empleado;
            configuraciones.formConf(this);
            configuraciones.botonCuadrado(btnMinimizar, 45, 45);
            configuraciones.botonCuadrado(btnClose, 45, 45);
            configuraciones.botonCircular(btnInventario, 30, 90);
            configuraciones.botonCircular(btnVentas, 30, 90);
            configuraciones.botonCircular(btnImpresiones, 30, 90);
            configuraciones.botonCircular(btnSalida, 30, 90);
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
            lblNavegador.Text = "Papelería/Empleado";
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

        private void frmMenuEmpleado_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(frmLogin_Resize);
            central();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = true;
            ucVentasE ventas = new ucVentasE(this.empleado);
            ventas.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(ventas);
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = true;
            ucInventario inventario = new ucInventario();
            inventario.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(inventario);
        }

        private void btnImpresiones_Click(object sender, EventArgs e)
        {
            pbGoofy.Visible = true;
            ucImpresiones impresiones = new ucImpresiones();
            impresiones.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Clear();
            panelPrincipal.Controls.Add(impresiones);
        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            frmPrincipal principal = new frmPrincipal();
            this.Hide();
            principal.Show();
        }
    }
}
