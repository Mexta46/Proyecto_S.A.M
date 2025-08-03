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
    public partial class ucProductos : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        private int selectProv = 0;
        private int selectProd = 0;
        public ucProductos()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 90);
            configuraciones.botonCircular(btnEditar, 30, 90);
            configuraciones.botonCircular(btnEliminar, 30, 90);
        }

        private void ucProductos_Load(object sender, EventArgs e)
        {
            Conexion.singleton().CargarProveedoresEnComboBox(cbProveedor);
            cbProveedor.Text = "";
            actualizarTabla();
            this.Resize += new EventHandler(ucProductos_Resize);
            central();
        }
        private void actualizarTabla()
        {
            dgTabla.Rows.Clear();
            (int, int, string, string, string, decimal, decimal, string, int)[] productos = Conexion.singleton().showProductos();
            foreach (var producto in productos)
            {
                dgTabla.Rows.Add(producto.Item1, producto.Item2, producto.Item3, producto.Item4, producto.Item5, producto.Item6, producto.Item7, producto.Item8, producto.Item9);
            }
            txtCantidad.Text = "";
            txtCodigoB.Text = "";
            txtNombreM.Text = "";
            txtNombreP.Text = "";
            txtPrecioB.Text = "";
            txtPrecioNeto.Text = "";
            txtPorcentaje.Text = "";
            cbProveedor.Text = "";
            selectProd = 0;
            selectProv = 0;
        }
        private void ucProductos_Resize(object sender, EventArgs e)
        {
            central();
        }
        private void central()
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
            txtNombreP.Left = (this.Width / 5) - (txtNombreP.Width / 2);
            txtNombreP.Top = (this.Height / 7) - (txtNombreP.Height / 2);
            txtNombreM.Left = txtNombreP.Left + (this.Width / 5) - (txtNombreM.Width / 2);
            txtNombreM.Top = (this.Height / 7) - (txtNombreM.Height / 2);
            txtCodigoB.Left = txtNombreM.Left + (this.Width / 5) - (txtCodigoB.Width / 2);
            txtCodigoB.Top = (this.Height / 7) - (txtCodigoB.Height / 2);
            txtPrecioB.Left = txtCodigoB.Left + (this.Width / 5) - (txtPrecioB.Width / 2);
            txtPrecioB.Top = (this.Height / 7) - (txtPrecioB.Height / 2);
            txtPorcentaje.Left = (this.Width / 5) - (txtPorcentaje.Width / 2);
            txtPorcentaje.Top = (this.Height / 5) - (txtPorcentaje.Height / 2);
            txtPrecioNeto.Left = txtPorcentaje.Left + (this.Width / 5) - (txtPrecioNeto.Width / 2);
            txtPrecioNeto.Top = (this.Height / 5) - (txtPrecioNeto.Height / 2);
            cbProveedor.Left = txtPrecioNeto.Left + (this.Width / 5) - (cbProveedor.Width / 2);
            cbProveedor.Top = (this.Height / 5) - (cbProveedor.Height / 2);
            txtCantidad.Left = cbProveedor.Left + (this.Width / 5) - (txtCantidad.Width / 2);
            txtCantidad.Top = (this.Height / 5) - (txtCantidad.Height / 2);
            lblProducto.Left = txtNombreP.Left + (txtNombreP.Width / 2) - (lblProducto.Width / 2);
            lblProducto.Top = txtNombreP.Top - lblProducto.Height;
            lblMarca.Left = txtNombreM.Left + (txtNombreM.Width / 2) - (lblMarca.Width / 2);
            lblMarca.Top = txtNombreP.Top - lblMarca.Height;
            lblCodigo.Left = txtCodigoB.Left + (txtCodigoB.Width / 2) - (lblCodigo.Width / 2);
            lblCodigo.Top = txtCodigoB.Top - lblCodigo.Height;
            lblPrecioBruto.Left = txtPrecioB.Left + (txtPrecioB.Width / 2) - (lblPrecioBruto.Width / 2);
            lblPrecioBruto.Top = txtPrecioB.Top - lblPrecioBruto.Height;
            lblPrecioNeto.Left = txtPrecioNeto.Left + (txtPrecioNeto.Width / 2) - (lblPrecioNeto.Width / 2);
            lblPrecioNeto.Top = txtPrecioNeto.Top - lblPrecioNeto.Height;
            lblPorcentaje.Left = txtPorcentaje.Left + (txtPorcentaje.Width / 2) - (lblPorcentaje.Width / 2);
            lblPorcentaje.Top = txtPorcentaje.Top - lblPorcentaje.Height;
            lblProveedor.Left = cbProveedor.Left + (cbProveedor.Width / 2) - (lblProveedor.Width / 2);
            lblProveedor.Top = cbProveedor.Top - lblProveedor.Height;
            lblCantidad.Left = txtCantidad.Left + (txtCantidad.Width / 2) - (lblCantidad.Width / 2);
            lblCantidad.Top = txtCantidad.Top - lblCantidad.Height;
        }



        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombreM.Text != "" && txtNombreP.Text != "" && txtPrecioB.Text != "" && txtPorcentaje.Text != "" && txtCantidad.Text != "")
            {
                if (selectProv != 0 && cbProveedor.SelectedIndex > -1)
                {
                    if (decimal.TryParse(txtPrecioB.Text, out decimal precioB) && decimal.TryParse(txtPorcentaje.Text, out decimal porcentaje) && decimal.TryParse(txtPrecioNeto.Text, out decimal precioN))
                    {
                        if (int.TryParse(txtCantidad.Text, out int cantidad))
                        {
                            Conexion.singleton().agregarProducto(txtNombreP.Text, txtNombreM.Text, txtCodigoB.Text, precioB, precioN, porcentaje, cantidad, selectProv);
                            actualizarTabla();
                        }
                        else
                        {
                            MessageBox.Show("La cantidad debe ser un numero entero");
                        }
                    }
                    else
                    {
                        MessageBox.Show("El precio bruto y el porcentaje deben ser numeros decimales");
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un proveedor y una ubicacion");
                }
            }
            else
            {
                MessageBox.Show("Completa todos los campos");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (selectProd != 0 && txtNombreM.Text != "" && txtNombreP.Text != "" && txtPrecioB.Text != "" && txtPorcentaje.Text != "" && txtCantidad.Text != "")
            {
                if (selectProv != 0 && cbProveedor.SelectedIndex > -1)
                {
                    if (decimal.TryParse(txtPrecioB.Text, out decimal precioB) && decimal.TryParse(txtPorcentaje.Text, out decimal porcentaje) && decimal.TryParse(txtPrecioNeto.Text, out decimal precioN))
                    {
                        if (int.TryParse(txtCantidad.Text, out int cantidad))
                        {
                            Conexion.singleton().editarProducto(selectProd, txtNombreP.Text, txtNombreM.Text, txtCodigoB.Text, precioB, precioN, porcentaje, cantidad, selectProv);
                            actualizarTabla();
                        }
                        else
                        {
                            MessageBox.Show("La cantidad debe ser un numero entero");
                        }
                    }
                    else
                    {
                        MessageBox.Show("El precio bruto y el porcentaje deben ser numeros decimales");
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un proveedor y una ubicacion");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto a editar");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (selectProd != 0)
            {
                Conexion.singleton().eliminarProducto(selectProd);
                actualizarTabla();
            }
            else
            {
                MessageBox.Show("Selecciona un producto a eliminar");
            }
        }

        private void cbProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProveedor.SelectedValue != null && cbProveedor.SelectedValue is int)
            {
                selectProv = (int)cbProveedor.SelectedValue;
            }
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgTabla.Rows[e.RowIndex];

                int idProducto = Convert.ToInt32(fila.Cells[0].Value);
                int idProveedor = Convert.ToInt32(fila.Cells[1].Value);

                selectProd = idProducto;
                selectProv = idProveedor;
                (int, int, string, string, string, decimal, decimal, decimal, string, int)[] datos = Conexion.singleton().showProducto(idProducto);
                foreach (var dato in datos)
                {
                    txtNombreP.Text = dato.Item3;
                    txtNombreM.Text = dato.Item4;
                    txtCodigoB.Text = dato.Item5;
                    txtPrecioB.Text = dato.Item6.ToString();
                    txtPrecioNeto.Text = dato.Item7.ToString();
                    txtPorcentaje.Text = dato.Item8.ToString();
                    txtCantidad.Text = dato.Item10.ToString();
                    cbProveedor.SelectedValue = idProveedor;
                }
            }
        }


        private void txtPorcentaje_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                MessageBox.Show("solo se permiten numeros de cimal");
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '.' && txtPorcentaje.Text.Contains('.'))
            {
                MessageBox.Show("solo se permite un punto decimal");
                e.Handled = true;
                return;
            }
        }

        private void txtPorcentaje_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtPorcentaje.Text != "")
            {
                decimal neto = Convert.ToDecimal(txtPrecioB.Text) * (1 + (Convert.ToDecimal(txtPorcentaje.Text) / 100));
                txtPrecioNeto.Text = neto + "";
            }
            else
            {
                txtPrecioNeto.Text = txtPrecioB.Text;
            }
        }

        private void txtPrecioB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                MessageBox.Show("solo se permiten numeros de cimal");
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '.' && txtPorcentaje.Text.Contains('.'))
            {
                MessageBox.Show("solo se permite un punto decimal");
                e.Handled = true;
                return;
            }
        }

        private void txtPrecioNeto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                MessageBox.Show("solo se permiten numeros de cimal");
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '.' && txtPorcentaje.Text.Contains('.'))
            {
                MessageBox.Show("solo se permite un punto decimal");
                e.Handled = true;
                return;
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                MessageBox.Show("solo se permiten numeros de cimal");
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '.' && txtPorcentaje.Text.Contains('.'))
            {
                MessageBox.Show("solo se permite un punto decimal");
                e.Handled = true;
                return;
            }
        }
    }
}
