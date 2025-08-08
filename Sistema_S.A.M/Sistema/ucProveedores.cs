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

                int idProveedor = Convert.ToInt32(fila.Cells[0].Value);

                seleccionP = idProveedor;
                var datos = Conexion.singleton().showProveedor(idProveedor);
                if (datos != null)
                {
                    txtNombre.Text = datos.Value.Item1;
                    txtDireccion.Text = datos.Value.Item2;
                    txtNumeroT.Text = datos.Value.Item3;
                    txtCorreo.Text = datos.Value.Item4;
                }
                else
                    MessageBox.Show("No se encontraron datos para el proveedor seleccionado.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                if (txtNumeroT.TextLength == 10 || txtNumeroT.TextLength == 0)
                {
                    Conexion.singleton().agregarProveedor(txtNombre.Text, txtDireccion.Text, txtNumeroT.Text, txtCorreo.Text);
                    actualizarTabla();
                }
                else
                {
                    MessageBox.Show("El numero de telefono debe tener 10");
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
                    if (txtNumeroT.TextLength == 10 || txtNumeroT.TextLength == 0)
                    {
                        Conexion.singleton().editarProveedor(seleccionP, txtNombre.Text, txtDireccion.Text, txtNumeroT.Text, txtCorreo.Text);
                        actualizarTabla();
                    }
                    else
                    {
                        MessageBox.Show("El numero de telefono debe tener 10");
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

        private void txtNumeroT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                MessageBox.Show("solo se permiten numeros de cimal");
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '.')
            {
                MessageBox.Show("no se permite un punto decimal");
                e.Handled = true;
                return;
            }
        }
    }
}
