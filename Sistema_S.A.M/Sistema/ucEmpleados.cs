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
    public partial class ucEmpleados : UserControl
    {
        Configuraciones configuraciones = new Configuraciones();
        private int seleccionE = 0;
        public ucEmpleados()
        {
            InitializeComponent();
            configuraciones.botonCircular(btnAgregar, 30, 90);
            configuraciones.botonCircular(btnEditar, 30, 90);
            configuraciones.botonCircular(btnEliminar, 30, 90);
        }

        private void ucEmpleados_Load(object sender, EventArgs e)
        {
            actualizarTabla();
            this.Resize += new EventHandler(ucEmpleados_Resize);
            central();
        }

        private void actualizarTabla()
        {
            dgTabla.Rows.Clear();
            (int, string, decimal, decimal, string, string)[] empleados = Conexion.singleton().showEmpleados();
            foreach (var empleado in empleados)
            {
                dgTabla.Rows.Add(empleado.Item1, empleado.Item2, empleado.Item3, empleado.Item4, empleado.Item5, empleado.Item6);
            }
            txtPrimerNombre.Text = "";
            txtSegundoNombre.Text = "";
            txtTercerNombre.Text = "";
            txtApellidoP.Text = "";
            txtApellidoM.Text = "";
            txtContra.Text = "";
            txtNumeroT.Text = "";
            seleccionE = 0;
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
            txtPrimerNombre.Left = (this.Width / 5) - (txtPrimerNombre.Width / 2);
            txtPrimerNombre.Top = (this.Height / 7) - (txtPrimerNombre.Height / 2);
            txtSegundoNombre.Left = txtPrimerNombre.Left + (this.Width / 5) - (txtSegundoNombre.Width / 2);
            txtSegundoNombre.Top = (this.Height / 7) - (txtSegundoNombre.Height / 2);
            txtTercerNombre.Left = txtSegundoNombre.Left + (this.Width / 5) - (txtTercerNombre.Width / 2);
            txtTercerNombre.Top = (this.Height / 7) - (txtTercerNombre.Height / 2);
            txtApellidoP.Left = txtTercerNombre.Left + (this.Width / 5) - (txtApellidoP.Width / 2);
            txtApellidoP.Top = (this.Height / 7) - (txtApellidoP.Height / 2);
            txtApellidoM.Left = (this.Width / 5) - (txtApellidoM.Width / 2);
            txtApellidoM.Top = (this.Height / 5) - (txtApellidoM.Height / 2);
            txtContra.Left = txtApellidoM.Left + (this.Width / 5) - (txtContra.Width / 2);
            txtContra.Top = (this.Height / 5) - (txtContra.Height / 2);
            txtNumeroT.Left = txtContra.Left + (this.Width / 5) - (txtNumeroT.Width / 2);
            txtNumeroT.Top = (this.Height / 5) - (txtNumeroT.Height / 2);
            lblPrimerN.Left = txtPrimerNombre.Left + (txtPrimerNombre.Width / 2) - (lblPrimerN.Width / 2);
            lblPrimerN.Top = txtPrimerNombre.Top - lblPrimerN.Height;
            lblSegundoN.Left = txtSegundoNombre.Left + (txtSegundoNombre.Width / 2) - (lblSegundoN.Width / 2);
            lblSegundoN.Top = txtSegundoNombre.Top - lblSegundoN.Height;
            lblTercerN.Left = txtTercerNombre.Left + (txtTercerNombre.Width / 2) - (lblTercerN.Width / 2);
            lblTercerN.Top = txtTercerNombre.Top - lblTercerN.Height;
            lblApellidoP.Left = txtApellidoP.Left + (txtApellidoP.Width / 2) - (lblApellidoP.Width / 2);
            lblApellidoP.Top = txtApellidoP.Top - lblApellidoP.Height;
            lblApellidoM.Left = txtApellidoM.Left + (txtApellidoM.Width / 2) - (lblApellidoM.Width / 2);
            lblApellidoM.Top = txtApellidoM.Top - lblApellidoM.Height;
            lblContra.Left = txtContra.Left + (txtContra.Width / 2) - (lblContra.Width / 2);
            lblContra.Top = txtContra.Top - lblContra.Height;
            lblTelefono.Left = txtNumeroT.Left + (txtNumeroT.Width / 2) - (lblTelefono.Width / 2);
            lblTelefono.Top = txtNumeroT.Top - lblTelefono.Height;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtPrimerNombre.Text != "" && txtContra.Text != "")
            {
                if (txtNumeroT.Text.Length >= 10)
                {
                    Conexion.singleton().agregarEmpleado(txtPrimerNombre.Text, txtSegundoNombre.Text, txtTercerNombre.Text, txtApellidoP.Text, txtApellidoM.Text, txtContra.Text, txtNumeroT.Text);
                    actualizarTabla();
                }
                else
                {
                    MessageBox.Show("El número de teléfono debe tener más o 10 dígitos");
                }
            }
            else
            {
                MessageBox.Show("Rellena todos los campos");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (seleccionE != 0)
            {
                if (txtPrimerNombre.Text != "" && txtContra.Text != "")
                {
                    if( txtNumeroT.Text.Length >= 10)
                    {
                        Conexion.singleton().editarEmpleado(seleccionE, txtPrimerNombre.Text, txtSegundoNombre.Text, txtTercerNombre.Text, txtApellidoP.Text, txtApellidoM.Text, txtContra.Text, txtNumeroT.Text);
                        actualizarTabla();
                    }
                    else
                    {
                        MessageBox.Show("El número de teléfono debe tener más o 10 dígitos");
                    }
                }
                else
                {
                    MessageBox.Show("Rellena todos los campos");
                }
            }
            else
            {
                MessageBox.Show("Selecciona un empleado");
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionE != 0)
            {
                DialogResult result = MessageBox.Show("¿Estás seguro de que deseas eliminar este empleado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    Conexion.singleton().eliminarEmpleado(seleccionE);
                    actualizarTabla();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un empleado");
            }
        }

        private void dgTabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgTabla.Rows[e.RowIndex];

                int idEmpleado = Convert.ToInt32(fila.Cells[0].Value);

                seleccionE = idEmpleado;
                var datos = Conexion.singleton().showEmpleado(idEmpleado);
                foreach (var dato in datos)
                {
                    txtPrimerNombre.Text = dato.Item1;
                    txtSegundoNombre.Text = dato.Item2;
                    txtTercerNombre.Text = dato.Item3;
                    txtApellidoP.Text = dato.Item4;
                    txtApellidoM.Text = dato.Item5;
                    txtContra.Text = dato.Item6;
                    txtNumeroT.Text = dato.Item7;
                }
            }
        }

        private void dgTabla_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && (e.ColumnIndex == 2 || e.ColumnIndex == 3) && e.Value != null)
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);

                // Leer el valor decimal
                if (decimal.TryParse(e.Value.ToString(), out decimal valor))
                {
                    // Define el rango máximo (ajusta según tus datos)
                    decimal max = 10000m;
                    int barraAncho = (int)((e.CellBounds.Width - 6) * (valor / max));
                    barraAncho = Math.Min(barraAncho, e.CellBounds.Width - 6); // evita desbordes

                    Rectangle rect = new Rectangle(e.CellBounds.X + 3, e.CellBounds.Y + 3, barraAncho, e.CellBounds.Height - 6);

                    // Color dependiendo si es ganancia o pérdida
                    Color colorBarra = e.ColumnIndex == 2 ? Color.SeaGreen : Color.IndianRed;

                    using (Brush brush = new SolidBrush(colorBarra))
                    {
                        e.Graphics.FillRectangle(brush, rect);
                    }

                    // Dibujar texto encima
                    TextRenderer.DrawText(e.Graphics, valor.ToString("C2"), e.CellStyle.Font, e.CellBounds,
                        e.CellStyle.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        private void txtNumeroT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
