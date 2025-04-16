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
            configuraciones.botonCuadrado(btnClose, 30, 30);
            configuraciones.botonCuadrado(btnMinimizar, 30, 30);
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
            btnClose.Left = panel1.Width - 30;
            btnClose.Top = 0;
            btnMinimizar.Left = panel1.Width - 60;
            btnMinimizar.Top = 0;
            lblTituloPrincipal.Font = new Font("Comic Sans MS", this.Width / 130, FontStyle.Regular);
            lblTituloPrincipal.Left = (this.Width / 2) - (lblTituloPrincipal.Width / 2);
            lblTituloPrincipal.Top = (this.Height / 2) - (lblTituloPrincipal.Height / 2);
            lblNombreEmpresa.Font = new Font("MV Boli", this.Width / 50, FontStyle.Regular);
            lblNombreEmpresa.Left = (this.Width / 2) - (lblNombreEmpresa.Width / 2);
            lblNombreEmpresa.Top = (this.Height / 2) - (lblNombreEmpresa.Height / 2) - lblTituloPrincipal.Height;
            ptbImagen.Left = (this.Width / 2) - (ptbImagen.Width / 2) - (btnIngreso.Width / 2);
            ptbImagen.Top = (this.Height / 2) + (ptbImagen.Height / 4);
            btnIngreso.Font = new Font("Segoe UI", btnIngreso.Width / 30, FontStyle.Bold);
            btnIngreso.Left = (this.Width / 2) - (btnIngreso.Width / 2) + (ptbImagen.Width / 4);
            btnIngreso.Top = (this.Height / 2) + ((ptbImagen.Height / 2) + 4);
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
