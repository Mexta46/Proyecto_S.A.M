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
    public partial class ucInventario : UserControl
    {
        private DataTable tableOriginal;

        public ucInventario()
        {
            InitializeComponent();
        }

        private void ucInventario_Load(object sender, EventArgs e)
        {
            tableOriginal = new DataTable();
            tableOriginal.Columns.Add("Producto");
            tableOriginal.Columns.Add("Marca producto");
            tableOriginal.Columns.Add("Precio");
            tableOriginal.Columns.Add("Cantidad");
            tableOriginal.Columns.Add("Ubicacion");
            (string, string, decimal, int, string)[] datos = Conexion.singleton().inventario();
            MessageBox.Show(datos.Length.ToString());
            foreach (var item in datos)
            {
                try
                {
                    tableOriginal.Rows.Add(item.Item1, item.Item2, item.Item3, item.Item4, item.Item5);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            dgTabla.DataSource = tableOriginal;
            this.Resize += new EventHandler(ucInventario_Resize);
            central();
        }
        private void ucInventario_Resize(object sender, EventArgs e)
        {
            central();
        }
        public void central()
        {
            this.Height = this.Parent.Height;
            this.Width = this.Parent.Width;
            dgTabla.Width = this.Width / 2;
            dgTabla.Height = this.Height - ((this.Height / 8) + 30);
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 8);
            txtBuscador.Width = this.Width / 3;
            txtBuscador.Left = (this.Width / 2) - (txtBuscador.Width / 2);
            txtBuscador.Top = (dgTabla.Top) - (txtBuscador.Height + (txtBuscador.Height / 2));
            lblBuscador.Left = (txtBuscador.Left + (txtBuscador.Width / 2)) - (lblBuscador.Width / 2);
            lblBuscador.Top = (txtBuscador.Top) - lblBuscador.Height;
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
                vistaFiltrada.RowFilter = $"Producto LIKE '%{filtro}%'";
                dgTabla.DataSource = vistaFiltrada;
            }
        }
    }
}
