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
    public partial class ucVentasD : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        private DataTable tableOriginal;
        private int seleccionado = 0;
        public ucVentasD()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnEliminar, 25, 85);
            configuraciones.botonCircular(btnEditar, 25, 85);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionado != 0)
            {
                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar esta venta?", "Confirmar eliminación", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    Conexion.singleton().eliminarVenta(seleccionado);
                    tableOriginal = new DataTable();
                    tableOriginal.Columns.Add("Venta");
                    tableOriginal.Columns.Add("Fecha");
                    tableOriginal.Columns.Add("Ganancia total");
                    var datos = Conexion.singleton().listaVentas();
                    foreach (var item in datos)
                    {
                        tableOriginal.Rows.Add(item.Item1, item.Item2, item.Item3);
                    }
                    dgTabla.DataSource = tableOriginal;
                }
            }
            else
                MessageBox.Show("Selecciona una venta para eliminarla");
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (seleccionado != 0)
            {
                frmEditarVenta editar = new frmEditarVenta(this.Width / 2, this.Height / 2, seleccionado);
                DialogResult result = editar.ShowDialog();
                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Venta editada");
                }
            }
            else
                MessageBox.Show("Selecciona una venta para editarla");
        }

        private void ucVentasD_Load(object sender, EventArgs e)
        {
            tableOriginal = new DataTable();
            tableOriginal.Columns.Add("Venta");
            tableOriginal.Columns.Add("Fecha");
            tableOriginal.Columns.Add("Ganancia total");
            var datos = Conexion.singleton().listaVentas();
            foreach (var item in datos)
            {
                tableOriginal.Rows.Add(item.Item1, item.Item2, item.Item3);
            }
            dgTabla.DataSource = tableOriginal;
            this.Resize += new EventHandler(ucVentasD_Resize);
            central();
        }
        private void ucVentasD_Resize(object sender, EventArgs e)
        {
            central();
        }
        private void central()
        {
            this.Width = this.Parent.Width;
            this.Height = this.Parent.Height;
            txtBuscador.Left = this.Width / 2 - txtBuscador.Width / 2;
            txtBuscador.Top = this.Height / 8 - txtBuscador.Height / 2;
            lblBuscador.Left = this.Width / 2 - lblBuscador.Width / 2;
            lblBuscador.Top = txtBuscador.Top - lblBuscador.Height;
            btnEditar.Left = (this.Width / 2) - (btnEditar.Width + (btnEditar.Width / 2));
            btnEditar.Top = (this.Height / 5) - btnEditar.Height;
            btnEliminar.Left = (this.Width / 2) + (btnEliminar.Width / 2);
            btnEliminar.Top = (this.Height / 5) - btnEliminar.Height;
            dgTabla.Left = this.Width / 2 - dgTabla.Width / 2;
            dgTabla.Top = this.Height / 2 - dgTabla.Height / 2;
        }

        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscador.Text.Trim().Replace("'", "''"); // evitar errores por comillas
            if (string.IsNullOrEmpty(filtro))
            {
                // Mostrar todos los datos
                dgTabla.DataSource = tableOriginal;
            }
            else
            {
                // Usar DataView para filtrar
                DataView vistaFiltrada = new DataView(tableOriginal);
                vistaFiltrada.RowFilter = $"Venta LIKE '%{filtro}%'";
                dgTabla.DataSource = vistaFiltrada;
            }
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgTabla.Rows[e.RowIndex];

                seleccionado = Convert.ToInt32(fila.Cells[0].Value.ToString());
            }
        }
    }
}
