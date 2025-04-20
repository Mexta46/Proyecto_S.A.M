using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Sistema
{
    public partial class ucGanancias : UserControl
    {
        public ucGanancias()
        {
            InitializeComponent();
            Conexion.singleton().gananciaSemana();
        }

        private void ucGanancias_Load(object sender, EventArgs e)
        {
            this.Height = this.Parent.Height;
            this.Width = this.Parent.Width;
            this.Resize += new EventHandler(ucGanancias_Resize);
            centrar();
        }

        private void ucGanancias_Resize(object sender, EventArgs e)
        {
            centrar();
        }

        private void centrar()
        {
            // Grafica
            this.Controls.Clear();
            Chart grafico = new Chart();
            grafico.Width = this.Width / 4;
            grafico.Height = this.Height / 4;
            grafico.Location = new Point(this.Width / 6 - grafico.Width / 2, this.Height / 7 - grafico.Height / 2);

            // Area de grafico
            ChartArea area = new ChartArea();
            area.AxisX.Title = "Días de la semana";
            area.AxisY.Title = "Ganancias";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = false;
            grafico.ChartAreas.Add(area);

            //Titulo
            Title titulo = new Title("Ganancias semanales");
            titulo.Font = new Font("Arial", 12, FontStyle.Bold);
            grafico.Titles.Add(titulo);

            // Datos insertados
            Series dias = new Series();
            dias.ChartType = SeriesChartType.Column;
            dias.Color = Color.LightBlue;
            dias.IsValueShownAsLabel = true;

            int[] ganancias = Conexion.singleton().gananciaSemana();

            dias.Points.AddXY("Lunes", ganancias[0]);
            dias.Points.AddXY("Martes", ganancias[1]);
            dias.Points.AddXY("Miércoles", ganancias[2]);
            dias.Points.AddXY("Jueves", ganancias[3]);
            dias.Points.AddXY("Viernes", ganancias[4]);
            dias.Points.AddXY("Sábado", ganancias[5]);
            dias.Points.AddXY("Domingo", ganancias[6]);

            grafico.Series.Add(dias);
            this.Controls.Add(grafico);

            // Tablas

            // Tabla devoluciones
            // Crear el control DataGridView
            DataGridView tablaD = new DataGridView();
            tablaD.Width = this.Width / 4;
            tablaD.Height = this.Height / 4;
            tablaD.Location = new Point(this.Width - (tablaD.Width + tablaD.Width / 2), this.Height / 6 - tablaD.Height / 2);
            tablaD.BackgroundColor = Color.White;
            tablaD.BorderStyle = BorderStyle.Fixed3D;
            tablaD.ReadOnly = true;
            tablaD.RowHeadersVisible = false;

            // Titulo
            Label tituloTD = new Label();
            tituloTD.Text = "Devoluciones";
            tituloTD.Font = new Font("Arial", 12, FontStyle.Bold);
            tituloTD.AutoSize = true;
            tituloTD.Location = new Point(tablaD.Left + (tablaD.Width / 2) - (tituloTD.Width / 2), tablaD.Top - tituloTD.Height);

            // Agregar columnas
            tablaD.Columns.Add("Producto", "Producto");
            tablaD.Columns.Add("Perdida", "Perdida");
            tablaD.Columns.Add("CantP", "Cantidad de perdida");
            tablaD.Columns.Add("Fecha", "Fecha");

            // Datos de ejemplo
            var datos = Conexion.singleton().tablaDevoluciones();


            // Agregar filas
            foreach (var (producto, perdida, cantidad, fecha) in datos)
            {
                tablaD.Rows.Add(producto, perdida, cantidad, fecha);
            }

            this.Controls.Add(tituloTD);
            this.Controls.Add(tablaD);

            // Tabla registro ventas
            // Crear el control DataGridView
            DataGridView tablaR = new DataGridView();
            tablaR.Width = this.Width / 4;
            tablaR.Height = this.Height / 4;
            tablaR.Location = new Point((this.Width / 6) - (tablaR.Width / 2), this.Height - (tablaR.Height + (tablaR.Height / 4)));
            tablaR.BackgroundColor = Color.White;
            tablaR.BorderStyle = BorderStyle.Fixed3D;
            tablaR.ReadOnly = true;
            tablaR.RowHeadersVisible = false;

            // Titulo
            Label tituloTR = new Label();
            tituloTR.Text = "Registro de ventas";
            tituloTR.Font = new Font("Arial", 12, FontStyle.Bold);
            tituloTR.AutoSize = true;
            tituloTR.Location = new Point(tablaR.Left + (tablaR.Width / 2) - (tituloTR.Width / 2), tablaR.Top - tituloTR.Height);

            // Agregar columnas
            tablaR.Columns.Add("Producto", "Producto");
            tablaR.Columns.Add("Ganancia", "Ganancia");
            tablaR.Columns.Add("CantV", "Cantidad vendido");
            tablaR.Columns.Add("Fecha", "Fecha");

            // Datos de ejemplo
            datos = Conexion.singleton().tablaVentas();

            // Agregar filas
            foreach (var (producto, ganancia, cantidad, fecha) in datos)
            {
                tablaR.Rows.Add(producto, ganancia, cantidad, fecha);
            }

            this.Controls.Add(tituloTR);
            this.Controls.Add(tablaR);

            // Tabla ganancias
            // Crear el control DataGridView
            DataGridView tablaG = new DataGridView();
            tablaG.Width = this.Width / 4;
            tablaG.Height = this.Height / 4;
            tablaG.Location = new Point(this.Width - (tablaG.Width + tablaG.Width / 2), this.Height - (tablaG.Height + (tablaG.Height / 4)));
            tablaG.BackgroundColor = Color.White;
            tablaG.BorderStyle = BorderStyle.Fixed3D;
            tablaG.ReadOnly = true;
            tablaG.RowHeadersVisible = false;

            // Titulo
            Label tituloTG = new Label();
            tituloTG.Text = "Registro de ventas";
            tituloTG.Font = new Font("Arial", 12, FontStyle.Bold);
            tituloTG.AutoSize = true;
            tituloTG.Location = new Point(tablaG.Left + (tablaG.Width / 2) - (tituloTG.Width / 2), tablaG.Top - tituloTG.Height);

            // Agregar columnas
            tablaG.Columns.Add("Semana", "Semana");
            tablaG.Columns.Add("Ganancia", "Ganancia");
            tablaG.Columns.Add("Fecha", "Fecha");

            // Datos de ejemplo
            var datos2 = Conexion.singleton().tablaGananciasSemana();

            // Agregar filas
            foreach (var (semana, ganancia, fecha) in datos2)
            {
                tablaG.Rows.Add(semana, ganancia, fecha);
            }

            this.Controls.Add(tituloTG);
            this.Controls.Add(tablaG);
        }
    }
}
