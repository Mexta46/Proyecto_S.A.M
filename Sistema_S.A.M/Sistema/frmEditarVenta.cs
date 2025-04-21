using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sistema
{
    public partial class frmEditarVenta : Form
    {
        Configuraciones configuraciones = new Configuraciones();
        private int idVenta = 0;
        private int seleccionP = 0;
        private int seleccionV = 0;
        public frmEditarVenta()
        {
            InitializeComponent();
        }

        public frmEditarVenta(int ancho, int alto, int venta)
        {
            InitializeComponent();
            idVenta = venta;
            this.Width = ancho;
            this.Height = alto;
            this.FormBorderStyle = FormBorderStyle.None;
            configuraciones.botonCircular(btnAceptar, 25, 85);
            configuraciones.botonCircular(btnCancelar, 25, 85);
            configuraciones.botonCircular(btnEliminar, 25, 85);
            configuraciones.botonCircular(btnEditar, 25, 85);
        }

        private void frmEditarVenta_Load_1(object sender, EventArgs e)
        {
            Conexion.singleton().CargarProductosEnComboBox(cbProducto);
            actualizarTabla();
            this.Resize += new EventHandler(frmEditarVenta_Resize);
            central();
        }

        private void frmEditarVenta_Resize(object sender, EventArgs e)
        {
            central();
        }

        private void central()
        {
            cbProducto.Width = this.Width / 7;
            txtCantidad.Width = this.Width / 6;
            dgTabla.Width = this.Width / 2;
            dgTabla.Height = this.Height / 2;
            cbProducto.Left = (this.Width / 2) - (cbProducto.Width + (cbProducto.Width / 2));
            cbProducto.Top = (this.Height / 7) - (cbProducto.Height / 2);
            txtCantidad.Left = (this.Width / 2) + (txtCantidad.Width / 2);
            txtCantidad.Top = (this.Height / 7) - (txtCantidad.Height / 2);
            lblProducto.Left = cbProducto.Left + (cbProducto.Width / 2) - (lblProducto.Width / 2);
            lblProducto.Top = cbProducto.Top - lblProducto.Height;
            lblCantidad.Left = txtCantidad.Left + (txtCantidad.Width / 2) - (lblCantidad.Width / 2);
            lblCantidad.Top = txtCantidad.Top - lblCantidad.Height;
            btnAceptar.Left = (this.Width / 2) - (btnAceptar.Width + (btnAceptar.Width / 2));
            btnAceptar.Top = this.Height - (btnAceptar.Height * 2);
            btnCancelar.Left = (this.Width / 2) + (btnCancelar.Width / 2);
            btnCancelar.Top = this.Height - (btnCancelar.Height * 2);
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 2) - (dgTabla.Height / 2);
            btnEditar.Left = dgTabla.Left + dgTabla.Width + (btnEditar.Width / 2);
            btnEditar.Top = dgTabla.Top;
            btnEliminar.Left = dgTabla.Left + (btnEliminar.Width / 2) + dgTabla.Width;
            btnEliminar.Top = btnEditar.Top + (btnEliminar.Height * 2);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProducto.SelectedValue != null && cbProducto.SelectedValue is int)
            {
                seleccionP = (int)cbProducto.SelectedValue;
            }
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgTabla.Rows[e.RowIndex];

                int idProducto = Convert.ToInt32(fila.Cells[1].Value);
                int idVenta = Convert.ToInt32(fila.Cells[0].Value);

                cbProducto.SelectedValue = idProducto;
                seleccionP = idProducto;
                seleccionV = idVenta;
                txtCantidad.Text = fila.Cells[4].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (seleccionV != 0)
            {
                if (int.TryParse(txtCantidad.Text, out int cantidad))
                {
                    Conexion.singleton().editarDetalleVenta(seleccionV, seleccionP, cantidad);
                    actualizarTabla();
                }
                else
                {
                    MessageBox.Show("La cantidad no es un numero valido");
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ningun producto");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionV != 0)
            {
                DialogResult resultado = MessageBox.Show("¿Estas seguro de eliminar el producto?", "Eliminar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    Conexion.singleton().eliminarDetalleVenta(seleccionV);
                    actualizarTabla();
                    seleccionV = 0;
                }
            }
            else
            {
                MessageBox.Show("No se ha seleccionado ningun producto");
            }
        }

        private void actualizarTabla()
        {
            dgTabla.Rows.Clear();
            (int, int, string, string, int, decimal)[] productos = Conexion.singleton().detalleVenta(idVenta);
            foreach (var producto in productos)
            {
                dgTabla.Rows.Add(producto.Item1, producto.Item2, producto.Item3, producto.Item4, producto.Item5, producto.Item6);
            }
        }

        private void cbProducto_TextChanged(object sender, EventArgs e)
        {
            string texto = cbProducto.Text.Trim();
            DataTable productos = (DataTable)cbProducto.DataSource;

            // Buscar por código de barras
            DataRow[] coincidencias = productos.Select($"Codigo = '{texto}'");

            if (coincidencias.Length > 0)
            {
                cbProducto.SelectedValue = coincidencias[0]["Clave_producto"];
            }
        }
    }
}
