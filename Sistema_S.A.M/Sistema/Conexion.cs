using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sistema
{
    internal class Conexion
    {
        private static Conexion instancia = null;
        private string server = "192.168.1.80";
        private string port = "3306";
        private string data = "papeleria";
        private string u = "root";
        private string pas = "admin";
        private string cadena;

        public static Conexion singleton()
        {
            if (instancia == null)
            {
                instancia = new Conexion();
            }
            return instancia;
        }

        private Conexion()
        {
            cadena = $"Server={server};Port={port};Database={data};User Id={u};Password={pas};";

        }

        public (bool, string) checarUsuario(string user, string con)
        {
            try
            {
                bool existe = false;
                string mensaje = "";

                using (MySqlConnection conection = new MySqlConnection(cadena))
                {
                    conection.Open();
                    string consulta = "SELECT * FROM Usuarios WHERE Primer_nombre = @user AND Contrasena = @con";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        com.Parameters.AddWithValue("@user", user);
                        com.Parameters.AddWithValue("@con", con);

                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                existe = true;
                                mensaje = reader.GetValue(6).ToString();
                            }
                            else
                            {
                                mensaje = "Acceso denegado";
                            }
                        }
                    }
                }
                return (existe, mensaje);
            }
            catch (MySqlException)
            {
                return (false, "Error en la conexion de la base de datos");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public int[] gananciaSemana()
        {
            try
            {
                int[] semana = new int[7];
                using (MySqlConnection conecction = new MySqlConnection(cadena))
                {
                    conecction.Open();
                    string consulta = "SELECT Ganancias FROM Semana_ganancias WHERE Semana = (SELECT MAX(Semana) FROM Semana_ganancias) ORDER BY Clave_dia ASC";
                    using(MySqlCommand com = new MySqlCommand(consulta, conecction))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            for (int i = 0; i < 7; i++)
                            {
                                if (reader.Read())
                                {
                                    semana[i] = reader.GetInt32(0);
                                }
                                else
                                {
                                    semana[i] = 0;
                                }
                            }
                        }
                    }
                }
                return semana;
            }
            catch (MySqlException)
            {
                return new int[] { 0, 0, 0, 0, 0, 0, 0 };
            }
            catch (Exception ex)
            {
                return new int[] { 0, 0, 0, 0, 0, 0, 0 };
            }
        }

        public List<(string, decimal, int, DateTime)> tablaDevoluciones()
        {
            try
            {
                List<(string, decimal, int, DateTime)> devoluciones = new List<(string, decimal, int, DateTime)>();
                using (MySqlConnection conection = new MySqlConnection(cadena))
                {
                    conection.Open();
                    string consulta = "SELECT Productos.Nombre_producto, Devoluciones.Total, Devoluciones.Cantidad, Ventas.Fecha_venta FROM Devoluciones INNER JOIN Productos ON Devoluciones.Clave_producto = Productos.Clave_producto INNER JOIN Ventas ON Devoluciones.Clave_venta = Ventas.Clave_venta";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                devoluciones.Add((reader.GetString(0), reader.GetDecimal(1), reader.GetInt32(2), reader.GetDateTime(3)));
                            }
                        }
                    }
                }
                return devoluciones;
            }
            catch (MySqlException)
            {
                return new List<(string, decimal, int, DateTime)>();
            }
            catch (Exception ex)
            {
                return new List<(string, decimal, int, DateTime)>();
            }
        }
        
        public List<(string, decimal, int, DateTime)> tablaVentas()
        {
            try
            {
                List<(string, decimal, int, DateTime)> devoluciones = new List<(string, decimal, int, DateTime)>();
                using (MySqlConnection conection = new MySqlConnection(cadena))
                {
                    conection.Open();
                    string consulta = "SELECT Productos.Nombre_producto, Detalle_ventas.Total, Detalle_ventas.Cantidad, Ventas.Fecha_venta FROM Detalle_ventas INNER JOIN Productos ON Detalle_ventas.Clave_producto = Productos.Clave_producto INNER JOIN Ventas ON Detalle_ventas.Clave_venta = Ventas.Clave_venta";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                devoluciones.Add((reader.GetString(0), reader.GetDecimal(1), reader.GetInt32(2), reader.GetDateTime(3)));
                            }
                        }
                    }
                }
                return devoluciones;
            }
            catch (MySqlException)
            {
                return new List<(string, decimal, int, DateTime)>();
            }
            catch (Exception ex)
            {
                return new List<(string, decimal, int, DateTime)>();
            }
        }

        public List<(int, decimal, DateTime)> tablaGananciasSemana()
        {
            try
            {
                List<(int, decimal, DateTime)> acumulaciones = new List<(int, decimal, DateTime)>();
                List<(int, decimal, DateTime)> ganancias = new List<(int, decimal, DateTime)>();
                using (MySqlConnection connection=new MySqlConnection(cadena))
                {
                    connection.Open();
                    string consulta = "SELECT * FROM Semana_ganancias ORDER BY Semana ASC";
                    using (MySqlCommand com = new MySqlCommand(consulta, connection))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                acumulaciones.Add((reader.GetInt32(0), reader.GetDecimal(2), reader.GetDateTime(3)));
                            }
                        }
                    }
                }
                var agrupados = acumulaciones.GroupBy(x => x.Item1);

                foreach (var grupo in agrupados)
                {
                    int clave = grupo.Key;
                    decimal suma = grupo.Sum(x => x.Item2);
                    DateTime ultimaFecha = grupo.Max(x => x.Item3);

                    ganancias.Add((clave, suma, ultimaFecha));
                }
                return ganancias;
            }
            catch (MySqlException)
            {
                return new List<(int, decimal, DateTime)>();
            }
            catch (Exception ex)
            {
                return new List<(int, decimal, DateTime)>();
            }
        }

        public List<(int, DateTime, decimal)> listaVentas()
        {
            try
            {
                using (MySqlConnection conecction = new MySqlConnection(cadena))
                {
                    conecction.Open();
                    string consulta = "SELECT * FROM Ventas";
                    using (MySqlCommand com = new MySqlCommand(consulta, conecction))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            List<(int, DateTime, decimal)> ventas = new List<(int, DateTime, decimal)>();
                            while (reader.Read())
                            {
                                ventas.Add((reader.GetInt32(0), reader.GetDateTime(1), reader.GetDecimal(2)));
                            }
                            return ventas;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new List<(int, DateTime, decimal)>();
            }
            catch (Exception ex)
            {
                return new List<(int, DateTime, decimal)>();
            }
        }

        public (int, int, string, string, int, decimal)[] detalleVenta(int venta)
        {
            try
            {
                using (MySqlConnection conection = new MySqlConnection(cadena))
                {
                    conection.Open();
                    int totalFilas;
                    using (MySqlCommand com1 = new MySqlCommand("SELECT COUNT(*) FROM Detalle_ventas", conection))
                    {
                        totalFilas = Convert.ToInt32(com1.ExecuteScalar());
                    }
                    (int, int, string, string, int, decimal)[] ventas = new (int, int, string, string, int, decimal)[totalFilas];
                    string consulta = "SELECT Detalle_ventas.Clave_detallev, Detalle_ventas.Clave_producto, Productos.Nombre_producto, Productos.Marca_producto, Detalle_ventas.Cantidad, Detalle_ventas.Total FROM Detalle_ventas INNER JOIN Productos ON Detalle_ventas.Clave_producto = Productos.Clave_producto WHERE Detalle_ventas.Clave_venta = @venta";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        com.Parameters.AddWithValue("@venta", venta);
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                ventas[i] = ((reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetString(3), reader.GetInt32(4), reader.GetDecimal(5)));
                                i++;
                            }
                            return ventas;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new (int, int, string, string, int, decimal)[0];
            }
            catch (Exception ex)
            {
                return new (int, int, string, string, int, decimal)[0];
            }
        }

        public void editarDetalleVenta(int venta, int producto, int cantidad)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    decimal Nuevototal = 0;
                    using (MySqlCommand cm=new MySqlCommand("SELECT Precio_neto FROM Productos WHERE Clave_producto = @clave", conexion))
                    {
                        cm.Parameters.AddWithValue("@clave", producto);
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Nuevototal = reader.GetDecimal(0) * cantidad;
                            }
                        }
                    }
                    string consulta = "UPDATE Detalle_ventas SET Clave_producto = @producto,Cantidad = @cantidad,Total= @total WHERE Clave_detallev = @venta";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@venta", venta);
                        cm.Parameters.AddWithValue("@producto", producto);
                        cm.Parameters.AddWithValue("@cantidad", cantidad);
                        cm.Parameters.AddWithValue("@total", Nuevototal);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Venta editada");
                    }
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexion de la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void eliminarDetalleVenta(int venta)
        {
            try
            {

            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexion de la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public (string, string, decimal, int, string)[] inventario()
        {
            try
            {
                using (MySqlConnection conection = new MySqlConnection(cadena))
                {
                    int totalFilas;
                    conection.Open();
                    using (MySqlCommand com1 = new MySqlCommand("SELECT COUNT(*) FROM Inventario"))
                    {
                        com1.Connection = conection;
                        totalFilas = Convert.ToInt32(com1.ExecuteScalar());
                    }
                    (string, string, decimal, int, string)[] inventario = new (string, string, decimal, int, string)[totalFilas];
                    string consulta = "SELECT Productos.Nombre_producto, Productos.Marca_producto, Productos.Precio_neto, Inventario.Cantidad, Ubicacion.Letra_seccion, Ubicacion.Numero_seccion FROM Inventario INNER JOIN Productos ON Inventario.Clave_producto=Productos.Clave_producto INNER JOIN Ubicacion ON Inventario.Clave_ubicacion = Ubicacion.Clave_ubicacion";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                inventario[i] = ((reader.GetString(1), reader.GetString(2), reader.GetDecimal(3), reader.GetInt32(4), reader.GetString(5)));
                                i++;
                            }
                            return inventario;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new (string, string, decimal, int, string)[0];
            }
            catch (Exception ex)
            {
                return new (string, string, decimal, int, string)[0];
            }
        }

        public void eliminarVenta(int seleccionado)
        {
            try
            {
                using (MySqlConnection conection = new MySqlConnection(cadena))
                {
                    conection.Open();
                    string consulta = "DELETE FROM Ventas WHERE Clave_venta = @clave";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        com.Parameters.AddWithValue("@clave", seleccionado);
                        com.ExecuteNonQuery();
                        MessageBox.Show("Venta eliminada");
                    }
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexion de la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void CargarProductosEnComboBox(ComboBox comboBox1)
        {
            string consulta = "SELECT Clave_producto, Nombre_producto, Marca_producto, Codigo FROM Productos ORDER BY Nombre_producto";
            DataTable tablaProductos = new DataTable();

            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                adaptador.Fill(tablaProductos);

                // Columna para mostrar: Nombre + Marca
                tablaProductos.Columns.Add("NombreCompleto", typeof(string), "Nombre_producto + ' ' + Marca_producto");

                // Asignar fuente al ComboBox
                comboBox1.DataSource = tablaProductos;
                comboBox1.DisplayMember = "NombreCompleto";
                comboBox1.ValueMember = "Clave_producto"; // El ID real que usarás internamente

                // Autocompletado por nombre + marca o por código de barras
                AutoCompleteStringCollection autocompletado = new AutoCompleteStringCollection();
                foreach (DataRow fila in tablaProductos.Rows)
                {
                    string nombreCompleto = fila["NombreCompleto"].ToString();
                    string codigoBarras = fila["Codigo"].ToString();

                    autocompletado.Add(nombreCompleto);   // Buscar por nombre
                    autocompletado.Add(codigoBarras);     // Buscar por código de barras
                }

                comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox1.AutoCompleteCustomSource = autocompletado;
            }
        }


    }
}
