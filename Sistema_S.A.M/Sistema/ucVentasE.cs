using System;
using System.CodeDom;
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
    public partial class ucVentasE : UserControl
    {
        private int empleado;
        Configuraciones conf = new Configuraciones();
        private int seleccionP = 0;
        private int seleccionCelda = 0;
        public ucVentasE(int empleado)
        {
            InitializeComponent();
            this.empleado = empleado;
            conf.botonCircular(btnEliminar, 25, 75);
            conf.botonCircular(btnBorrarT, 30, 90);
            conf.botonCircular(btnRealizarC, 30, 120);
        }

        private void ucVentasE_Load(object sender, EventArgs e)
        {
            Conexion.singleton().CargarProductosEnComboBox(cbBuscador);
            cbBuscador.Text = "";
            cbBuscador.Focus();
            this.Resize += new EventHandler(ucVentasE_Resize);
            central();
        }

        private void ucVentasE_Resize(object sender, EventArgs e)
        {
            central();
        }
        private void central()
        {
            cbBuscador.Width = this.Width / 2;
            cbBuscador.Left = (this.Width / 2) - (cbBuscador.Width / 2);
            cbBuscador.Top = (this.Height / 6) - (cbBuscador.Height / 2);
            dgLista.Width = (this.Width / 3);
            dgLista.Height = (this.Height / 2);
            dgLista.Left = (this.Width / 2) - (dgLista.Width / 2);
            dgLista.Top = (this.Height / 2) - (dgLista.Height / 2);
            lblProducto.Top = cbBuscador.Top - lblProducto.Height;
            lblProducto.Left = (cbBuscador.Left + (cbBuscador.Width / 2)) - (lblProducto.Width / 2);
            lblLista.Left = dgLista.Left;
            lblLista.Top = dgLista.Top - lblLista.Height;
            btnEliminar.Top = dgLista.Top;
            btnEliminar.Left = dgLista.Right + (btnEliminar.Width + (btnEliminar.Width / 2));
            txtTotal.Top = dgLista.Bottom + (txtTotal.Height / 2);
            txtTotal.Left = dgLista.Right - txtTotal.Width;
            lblTotal.Left = txtTotal.Left - lblTotal.Width;
            lblTotal.Top = txtTotal.Top;
            btnRealizarC.Left = btnEliminar.Right - btnRealizarC.Width;
            btnRealizarC.Top = txtTotal.Bottom + txtTotal.Height;
            btnBorrarT.Left = btnRealizarC.Left - (btnBorrarT.Width + (btnBorrarT.Width / 2));
            btnBorrarT.Top = btnRealizarC.Top;
            pbGoofy.Left = (this.Width / 9) - (pbGoofy.Width / 2);
            pbGoofy.Top = (this.Height) - (pbGoofy.Height + (pbGoofy.Height));
        }

        private void cbBuscador_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbBuscador.SelectedValue != null && cbBuscador.SelectedValue is int)
            {
                int seleccionado = (int)cbBuscador.SelectedValue;
                (int, string, decimal)[] producto = Conexion.singleton().buscarProductoClave(seleccionado);

                foreach (var i in producto)
                {
                    int claveProducto = i.Item1;
                    string nombreProducto = i.Item2;
                    decimal precio = i.Item3;

                    bool existe = false;

                    foreach (DataGridViewRow fila in dgLista.Rows)
                    {
                        if (!fila.IsNewRow && Convert.ToInt32(fila.Cells[0].Value) == claveProducto)
                        {
                            int cantidad = Convert.ToInt32(fila.Cells[3].Value);
                            cantidad++;
                            fila.Cells[3].Value = cantidad;
                            fila.Cells[4].Value = cantidad * precio;
                            existe = true;
                            break;
                        }
                    }

                    if (!existe)
                    {
                        dgLista.Rows.Add(claveProducto, nombreProducto, precio, 1, precio);
                    }

                    // Recalcular el total
                    decimal total = 0;
                    foreach (DataGridViewRow fila in dgLista.Rows)
                    {
                        if (!fila.IsNewRow)
                        {
                            total += Convert.ToDecimal(fila.Cells[4].Value);
                        }
                    }
                    txtTotal.Text = total.ToString("0.00");
                }
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionCelda != 0)
            {
                foreach (DataGridViewRow fila in dgLista.Rows)
                {
                    if (!fila.IsNewRow && Convert.ToInt32(fila.Cells[0].Value) == seleccionCelda)
                    {
                        dgLista.Rows.Remove(fila);
                        break;
                    }
                }
                // Recalcular el total
                decimal total = 0;
                foreach (DataGridViewRow fila in dgLista.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        total += Convert.ToDecimal(fila.Cells[4].Value);
                    }
                }
                txtTotal.Text = total.ToString("0.00");
                cbBuscador.Text = "";
                cbBuscador.Focus();
            }
            else
            {
                MessageBox.Show("Selecciona un producto para eliminarlo.");
                cbBuscador.Text = "";
                cbBuscador.Focus();
            }
        }


        private void dgLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow fila = dgLista.Rows[e.RowIndex];

            int idProducto = Convert.ToInt32(fila.Cells[0].Value);
            seleccionCelda = idProducto;
        }

        private void btnBorrarT_Click(object sender, EventArgs e)
        {
            dgLista.Rows.Clear();
            txtTotal.Text = "0.00";
            cbBuscador.Text = "";
            cbBuscador.Focus();
        }


        private void btnRealizarC_Click(object sender, EventArgs e)
        {
            if (dgLista.Rows.Count <= 0) // Solo la fila nueva
            {
                MessageBox.Show("No hay productos en la lista para registrar.");
                cbBuscador.Text = "";
                cbBuscador.Focus();
                return;
            }

            decimal totalVenta = 0;
            foreach (DataGridViewRow fila in dgLista.Rows)
            {
                if (!fila.IsNewRow)
                    totalVenta += Convert.ToDecimal(fila.Cells[4].Value);
            }

            Conexion.singleton().AgregarVenta(dgLista, (decimal)totalVenta, this.empleado);

            // Limpiar la lista después de registrar
            dgLista.Rows.Clear();
            txtTotal.Text = "0.00";
            cbBuscador.Text = "";
            cbBuscador.Focus();
        }


        private void cbBuscador_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (cbBuscador.Text != "")
                {
                    var producto = Conexion.singleton().buscarProductoCodigo(cbBuscador.Text);

                    if (producto.Length > 0)
                    {
                        int clave = producto[0].Item1;
                        string nombre = producto[0].Item2;
                        decimal precio = producto[0].Item3;
                        bool encontrado = false;

                        foreach (DataGridViewRow fila in dgLista.Rows)
                        {
                            if (!fila.IsNewRow && Convert.ToInt32(fila.Cells[0].Value) == clave)
                            {
                                // Producto ya existe, solo actualizamos cantidad y total
                                int cantidadActual = Convert.ToInt32(fila.Cells[3].Value);
                                fila.Cells[3].Value = cantidadActual + 1;
                                fila.Cells[4].Value = (cantidadActual + 1) * precio;
                                encontrado = true;
                                break;
                            }
                        }

                        if (!encontrado)
                        {
                            // Nuevo producto
                            dgLista.Rows.Add(clave, nombre, precio, 1, precio);
                        }

                        // Actualizar total general
                        decimal totalGeneral = 0;
                        foreach (DataGridViewRow fila in dgLista.Rows)
                        {
                            if (!fila.IsNewRow)
                                totalGeneral += Convert.ToDecimal(fila.Cells[4].Value);
                        }
                        txtTotal.Text = totalGeneral.ToString("0.00");

                        cbBuscador.Text = ""; // Limpiar campo de búsqueda
                    }
                    cbBuscador.Text = "";
                    cbBuscador.Focus();
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un producto para buscar.");
                    cbBuscador.Text = "";
                    cbBuscador.Focus();
                }
            }
        }

        private void dgLista_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3) // Columna de Cantidad
            {
                var fila = dgLista.Rows[e.RowIndex];

                int cantidad = 1;
                decimal precio = 0;

                // Validar cantidad
                if (fila.Cells[3].Value != null && int.TryParse(fila.Cells[3].Value.ToString(), out cantidad))
                {
                    if (cantidad < 1)
                    {
                        cantidad = 1;
                        fila.Cells[3].Value = 1;
                    }
                }
                else
                {
                    cantidad = 1;
                    fila.Cells[3].Value = 1;
                }

                // Obtener precio
                if (fila.Cells[2].Value != null)
                {
                    precio = Convert.ToDecimal(fila.Cells[2].Value);
                }

                // Calcular nuevo total
                fila.Cells[4].Value = (cantidad * precio).ToString("0.00");

                // Recalcular total general
                decimal totalGeneral = 0;
                foreach (DataGridViewRow row in dgLista.Rows)
                {
                    if (!row.IsNewRow && row.Cells[4].Value != null)
                    {
                        totalGeneral += Convert.ToDecimal(row.Cells[4].Value);
                    }
                }
                txtTotal.Text = totalGeneral.ToString("0.00");
                cbBuscador.Text = "";
                cbBuscador.Focus();
            }
        }
    }
}
