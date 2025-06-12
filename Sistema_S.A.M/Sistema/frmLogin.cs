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
    public partial class frmLogin : Form
    {
        Configuraciones Configuraciones = new Configuraciones();
        public frmLogin()
        {
            InitializeComponent();
            Configuraciones.formConf(this);
            Configuraciones.botonCuadrado(btnClose, 45, 45);
            Configuraciones.botonCuadrado(btnMinimizar, 45, 45);
            Configuraciones.botonCircular(btnEntrar, 25, panelControles.Width / 2);
        }

        private void frmLogin_Load(object sender, EventArgs e)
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
            panelOpciones.Width = this.Width;
            panelOpciones.Top = 0;
            panelOpciones.Left = 0;
            btnClose.Left = panelOpciones.Width - 45;
            btnClose.Top = 0;
            btnMinimizar.Left = panelOpciones.Width - 90;
            btnMinimizar.Top = 0;
            lblTitulo.Font = new Font("Tw Cen MT", this.Width / 80, FontStyle.Italic);
            lblTitulo.Left = (this.Width / 2) - (lblTitulo.Width / 2);
            lblTitulo.Top = (this.Height / 2) - (panelControles.Height + (pbImagenPrincipal.Height / 2));
            pbImagenPrincipal.Left = (this.Width / 2) - (pbImagenPrincipal.Width / 2);
            pbImagenPrincipal.Top = (this.Height / 2) - (panelControles.Height + (pbImagenPrincipal.Height / 8));
            panelControles.Left = (this.Width / 2) - (panelControles.Width / 2);
            panelControles.Top = (this.Height / 2) - (panelControles.Height / 2);
            btnEntrar.Left = (panelControles.Width / 2) - (btnEntrar.Width / 2);
            btnEntrar.Top = panelControles.Height - (panelControles.Height / 4);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            var checador = Conexion.singleton().checarUsuario(txtUsuario.Text, txtContrasena.Text);
            if (checador.Item1)
            {
                if (checador.Item2 == "Administrador")
                {
                    this.Hide();
                    frmMenuDueno menuDueno = new frmMenuDueno();
                    menuDueno.Show();
                }
                else if (checador.Item2 == "Empleado")
                {
                    this.Hide();
                    frmMenuEmpleado menuEmpleado = new frmMenuEmpleado(checador.Item3);
                    menuEmpleado.Show();
                }
                else
                {
                    MessageBox.Show("Usuario no reconocido");
                }
            }
            else
            {
                MessageBox.Show(checador.Item2);
            }
        }

        private void txtContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnEntrar.PerformClick();
            }
        }
    }
}
