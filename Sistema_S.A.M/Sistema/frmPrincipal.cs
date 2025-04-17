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
    public partial class frmPrincipal : Form
    {
        private Configuraciones configuraciones = new Configuraciones();

        public frmPrincipal()
        {
            InitializeComponent();
            configuraciones.formConf(this);
            configuraciones.botonCircular(btnIngreso, 50, this.Width / 2);
            configuraciones.botonCuadrado(btnClose, 45, 45);
            configuraciones.botonCuadrado(btnMinimizar, 45, 45);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(frmPrincipal_Resize);
            central();
        }

        private void frmPrincipal_Resize(object sender, EventArgs e)
        {
            central();
        }

        private void central()
        {
            panel1.Width = this.Width;
            panel1.Top = 0;
            panel1.Left = 0;
            btnClose.Left = panel1.Width - 45;
            btnClose.Top = 0;
            btnMinimizar.Left = panel1.Width - 90;
            btnMinimizar.Top = 0;
            lblTituloPrincipal.Font = new Font("Comic Sans MS", this.Width / 130, FontStyle.Regular);
            lblTituloPrincipal.Left = (this.Width / 2) - (lblTituloPrincipal.Width / 2);
            lblTituloPrincipal.Top = (this.Height / 2) - (lblTituloPrincipal.Height / 2);
            lblNombreEmpresa.Font = new Font("MV Boli", this.Width / 50, FontStyle.Regular);
            lblNombreEmpresa.Left = (this.Width / 2) - (lblNombreEmpresa.Width / 2);
            lblNombreEmpresa.Top = (this.Height / 2) - (lblNombreEmpresa.Height / 2) - lblTituloPrincipal.Height;
            pbImagen.Left = (this.Width / 2) - (pbImagen.Width / 2) - (btnIngreso.Width / 2);
            pbImagen.Top = (this.Height / 2) + (pbImagen.Height / 4);
            btnIngreso.Font = new Font("Segoe UI", btnIngreso.Width / 30, FontStyle.Bold);
            btnIngreso.Left = (this.Width / 2) - (btnIngreso.Width / 2) + (pbImagen.Width / 4);
            btnIngreso.Top = (this.Height / 2) + ((pbImagen.Height / 2) + 4);
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnIngreso_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            this.Hide();
            login.Show();
        }
    }
}
