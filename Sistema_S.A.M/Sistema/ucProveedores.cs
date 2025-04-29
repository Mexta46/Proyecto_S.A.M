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
    public partial class ucProveedores : UserControl
    {

        Configuraciones configuraciones = new Configuraciones();
        private int seleccionP = 0;
        public ucProveedores()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 90);
            configuraciones.botonCircular(btnEditar, 30, 90);
            configuraciones.botonCircular(btnEliminar, 30, 90);
        }

        private void ucProveedores_Load(object sender, EventArgs e)
        {
            actualizarTabla();
            this.Resize += new EventHandler(ucEmpleados_Resize);
            central();
        }

        private void actualizarTabla()
        {
            dgTabla.Rows.Clear();
            (int, string, string, string, string)[] empleados = Conexion.singleton().showProveedores();
            foreach (var empleado in empleados)
            {
                dgTabla.Rows.Add(empleado.Item1, empleado.Item2, empleado.Item3, empleado.Item4, empleado.Item5);
            }
            txtNombre.Text = "";
            txtDireccion.Text = "";
            txtCorreo.Text = "";
            txtNumeroT.Text = "";
            seleccionP = 0;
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
            txtNombre.Left = (this.Width / 5) - (txtNombre.Width / 2);
            txtNombre.Top = (this.Height / 7) - (txtNombre.Height / 2);
            txtDireccion.Left = txtNombre.Left + (this.Width / 5) - (txtDireccion.Width / 2);
            txtDireccion.Top = (this.Height / 7) - (txtDireccion.Height / 2);
            txtNumeroT.Left = txtDireccion.Left + (this.Width / 5) - (txtNumeroT.Width / 2);
            txtNumeroT.Top = (this.Height / 7) - (txtNumeroT.Height / 2);
            txtCorreo.Left = txtNumeroT.Left + (this.Width / 5) - (txtCorreo.Width / 2);
            txtCorreo.Top = (this.Height / 7) - (txtCorreo.Height / 2);
            lblNombre.Left = txtNombre.Left + (txtNombre.Width / 2) - (lblNombre.Width / 2);
            lblNombre.Top = txtNombre.Top - lblNombre.Height;
            lblDireccion.Left = txtDireccion.Left + (txtDireccion.Width / 2) - (lblDireccion.Width / 2);
            lblDireccion.Top = txtDireccion.Top - lblDireccion.Height;
            lblNumeroT.Left = txtNumeroT.Left + (txtNumeroT.Width / 2) - (lblNumeroT.Width / 2);
            lblNumeroT.Top = txtNumeroT.Top - lblNumeroT.Height;
            lblCorreo.Left = txtCorreo.Left + (txtCorreo.Width / 2) - (lblCorreo.Width / 2);
            lblCorreo.Top = txtCorreo.Top - lblCorreo.Height;
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgTabla.Rows[e.RowIndex];

                int idEmpleado = Convert.ToInt32(fila.Cells[0].Value);

                seleccionP = idEmpleado;
                var datos = Conexion.singleton().showProveedor(idEmpleado);
                foreach (var dato in datos)
                {
                    txtNombre.Text = dato.Item1;
                    txtDireccion.Text = dato.Item2;
                    txtNumeroT.Text = dato.Item3;
                    txtCorreo.Text = dato.Item4;
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                if(int.TryParse(txtNumeroT.Text, out int numero))
                {
                    Conexion.singleton().agregarProveedor(txtNombre.Text, txtDireccion.Text, numero + "", txtCorreo.Text);
                    actualizarTabla();
                }
                else
                {
                    MessageBox.Show("El numero de telefono debe de ser un numero");
                }
            }
            else
            {
                MessageBox.Show("Debe de ingresar su nombre");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (seleccionP != 0)
            {
                if (txtNombre.Text != "")
                {
                    if (int.TryParse(txtNumeroT.Text, out int numero))
                    {
                        Conexion.singleton().editarProveedor(seleccionP, txtNombre.Text, txtDireccion.Text, numero + "", txtCorreo.Text);
                        actualizarTabla();
                    }
                    else
                    {
                        MessageBox.Show("El numero de telefono debe de ser un numero");
                    }
                }
                else
                {
                    MessageBox.Show("Debe de ingresar su nombre");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un proveedor");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionP != 0)
            {
                if (txtNombre.Text != "")
                {
                    Conexion.singleton().eliminarProveedor(seleccionP);
                    actualizarTabla();
                }
                else
                {
                    MessageBox.Show("Selecciona un proveedor");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un proveedor");
            }
        }
    }
}
