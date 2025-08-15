using System.Data;

namespace Sistema
{
    public partial class ucRegistroDevoluciones : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        private int selectDev = 0;
        private int selectProd = 0;
        private int selectVenta = 0;
        private decimal total = 0;
        public ucRegistroDevoluciones()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 80);
            configuraciones.botonCircular(btnEditar, 30, 80);
            configuraciones.botonCircular(btnEliminar, 30, 80);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCantidad.Text != "")
            {
                if (selectProd != 0 && selectVenta != 0)
                {
                    if (int.TryParse(txtCantidad.Text, out int cant))
                    {
                        if (cant > 0)
                        {
                            total = cant * total; // Asumiendo que el total es el precio por unidad
                            Conexion.singleton().agregarDevolucion(selectProd, selectVenta, cant, total);
                            actualizaTabla();
                        }
                        else
                        {
                            MessageBox.Show("La cantidad y el total deben ser mayores a cero.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("La cantidad y el total deben ser números válidos.");
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona una venta y una producto");
                }
            }
            else
            {
                MessageBox.Show("Por favor, completa todos los campos.");
            }
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (txtCantidad.Text != "" && txtCantidad.Text != "")
            {
                if (selectProd != 0 && selectVenta != 0)
                {
                    if (int.TryParse(txtCantidad.Text, out int cantidad))
                    {
                        if (cantidad > 0)
                        {
                            total = cantidad * total; // Asumiendo que el total es el precio por unidad
                            Conexion.singleton().editarDevolucion(selectDev, selectProd, selectVenta, cantidad, total);
                            actualizaTabla();
                        }
                        else
                        {
                            MessageBox.Show("La cantidad debe ser mayor a cero.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("La cantidad y el total deben ser números válidos.");
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un proveedor y una ubicacion");
                }
            }
            else
            {
                MessageBox.Show("Por favor, completa todos los campos.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (selectDev != 0)
            {
                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar esta devolución?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    Conexion.singleton().eliminarDevolucion(selectDev);
                    actualizaTabla();
                }
            }
            else
            {
                MessageBox.Show("Selecciona una devolución para eliminar.");
            }
        }

        private void actualizaTabla()
        {
            dgTabla.Rows.Clear();
            (int, int, int, string, int, decimal)[] devoluciones = Conexion.singleton().showDevoluciones();
            foreach (var devolucion in devoluciones)
            {
                dgTabla.Rows.Add(devolucion.Item1, devolucion.Item2, devolucion.Item3, devolucion.Item4, devolucion.Item5, devolucion.Item6);
            }
            cbProducto.Text = "";
            cbVenta.Text = "";
            txtCantidad.Text = "";
            //txtTotal.Text = "";
            selectDev = 0;
            selectProd = 0;
            selectVenta = 0;
        }

        private void ucRegistroDevoluciones_Load(object sender, EventArgs e)
        {
            //Conexion.singleton().CargarProductosEnComboBox(cbProducto);
            Conexion.singleton().CargarVentasEnComboBox(cbVenta);
            actualizaTabla();
            this.Resize += new EventHandler(ucRegistroDevoluciones_Resize);
            centrar();
        }

        private void ucRegistroDevoluciones_Resize(object sender, EventArgs e)
        {
            centrar();
        }

        private void centrar()
        {
            this.Width = this.Parent.Width;
            this.Height = this.Parent.Height;
            cbVenta.Left = (this.Width / 7) - (cbVenta.Width / 2);
            cbVenta.Top = (this.Height / 6) - (cbVenta.Height / 2);
            cbProducto.Left = (this.Width / 3) - (cbProducto.Width / 2);
            cbProducto.Top = (this.Height / 6) - (cbProducto.Height / 2);
            txtCantidad.Left = (this.Width / 2) - (txtCantidad.Width / 2);
            txtCantidad.Top = (this.Height / 6) - (txtCantidad.Height / 2);
            /*txtTotal.Left = txtCantidad.Left + (this.Width / 6);
            txtTotal.Top = (this.Height / 6) - (txtTotal.Height / 2);*/
            lblProducto.Left = cbProducto.Left + (lblProducto.Width / 2);
            lblProducto.Top = cbProducto.Top - lblProducto.Height;
            lblVenta.Left = cbVenta.Left + (lblVenta.Width / 2);
            lblVenta.Top = cbVenta.Top - lblVenta.Height;
            lblCantidad.Left = txtCantidad.Left + (lblCantidad.Width / 2);
            lblCantidad.Top = txtCantidad.Top - lblCantidad.Height;
            /*lblTotal.Left = txtTotal.Left + (lblTotal.Width / 2);
            lblTotal.Top = txtTotal.Top - lblTotal.Height;*/
            btnEditar.Left = (this.Width / 2) - (btnEditar.Width / 2);
            btnEditar.Top = (this.Height / 4) - (btnEditar.Height / 2);
            btnAgregar.Left = (btnEditar.Left) - (btnAgregar.Width * 2);
            btnAgregar.Top = (this.Height / 4) - (btnAgregar.Height / 2);
            btnEliminar.Left = (btnEditar.Left) + (btnAgregar.Width * 2);
            btnEliminar.Top = (this.Height / 4) - (btnEliminar.Height / 2);
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 2) - (dgTabla.Height / 2);
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgTabla.Rows[e.RowIndex];

                int idDevolucion = Convert.ToInt32(fila.Cells[0].Value);
                int idProducto = Convert.ToInt32(fila.Cells[1].Value);
                int idVenta = Convert.ToInt32(fila.Cells[2].Value);

                cbProducto.Enabled = true;
                txtCantidad.Enabled = true;

                selectDev = idDevolucion;
                selectProd = idProducto;
                selectVenta = idVenta;

                var datos = Conexion.singleton().showDevolucion(idDevolucion);
                if (datos != null)
                {
                    Conexion.singleton().CargarVentasEnComboBox(cbVenta);
                    cbVenta.SelectedValue = idVenta;
                    Conexion.singleton().CargarProductosEnComboBox(cbProducto, selectVenta);
                    cbProducto.SelectedValue = idProducto;
                    txtCantidad.Text = datos.Value.Item1.ToString();
                    total = datos.Value.Item2;
                }
            }
        }

        private void cbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProducto.SelectedValue != null && cbProducto.SelectedValue is int)
            {
                selectProd = (int)cbProducto.SelectedValue;
                if (cbProducto.SelectedItem is DataRowView fila)
                {
                    total = Convert.ToDecimal(fila["Precio_neto"]);
                }
            }
        }

        private void cbVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbVenta.SelectedValue != null && cbVenta.SelectedValue is int)
            {
                selectVenta = (int)cbVenta.SelectedValue;
                Conexion.singleton().CargarProductosEnComboBox(cbProducto, selectVenta);
                cbProducto.Enabled = true;
                txtCantidad.Enabled = true;
            }
        }
    }
}
