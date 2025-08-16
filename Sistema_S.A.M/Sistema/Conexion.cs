using MySql.Data.MySqlClient;
using System.Data;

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

        public (bool, string, int) checarUsuario(string user, string con)
        {
            try
            {
                bool existe = false;
                string mensaje = "";
                int claveuser = 0;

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
                                mensaje = reader.GetString(6);
                                claveuser = reader.GetInt32(0);
                            }
                            else
                            {
                                mensaje = "Acceso denegado";
                            }
                        }
                    }
                }
                return (existe, mensaje, claveuser);
            }
            catch (MySqlException)
            {
                return (false, "Error en la conexion de la base de datos", 0);
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}", 0);
            }
        }

        public int[] gananciaSemana()
        {
            try
            {
                int[] semana = new int[7];

                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();

                    int semanaActual = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                        DateTime.Now,
                        System.Globalization.CalendarWeekRule.FirstDay,
                        DayOfWeek.Monday);

                    string consulta = @"
                SELECT Clave_dia, Ganancias 
                FROM Semana_ganancias 
                WHERE Semana = @semana 
                ORDER BY Clave_dia ASC";

                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@semana", semanaActual);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int claveDia = reader.GetInt32(0); // 1 (Lunes) a 7 (Domingo)
                                decimal ganancia = reader.GetDecimal(1);
                                if (claveDia >= 1 && claveDia <= 7)
                                {
                                    semana[claveDia - 1] = (int)ganancia;
                                }
                            }
                        }
                    }
                }

                return semana;
            }
            catch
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
                using (MySqlConnection connection = new MySqlConnection(cadena))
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
                    string consulta = "SELECT * FROM Ventas WHERE Objetos_vendidos > 0";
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
                    using (MySqlCommand cm = new MySqlCommand("SELECT Precio_neto FROM Productos WHERE Clave_producto = @clave", conexion))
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
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "DELETE FROM Detalle_ventas WHERE Clave_detallev = @venta";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@venta", venta);
                        cm.ExecuteNonQuery();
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

        public (string, string, decimal, int)[] inventario()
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
                    (string, string, decimal, int)[] inventario = new (string, string, decimal, int)[totalFilas];
                    string consulta = "SELECT Productos.Nombre_producto, Productos.Marca_producto, Productos.Precio_neto, Inventario.Cantidad FROM Inventario INNER JOIN Productos ON Inventario.Clave_producto=Productos.Clave_producto";
                    using (MySqlCommand com = new MySqlCommand(consulta, conection))
                    {
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                inventario[i] = (reader.GetString(0), reader.GetString(1), reader.GetDecimal(2), reader.GetInt32(3));
                                i++;
                            }
                            return inventario;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new (string, string, decimal, int)[0];
            }
            catch (Exception ex)
            {
                return new (string, string, decimal, int)[0];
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
            try
            {
                string consulta = "SELECT Clave_producto, Nombre_producto, Marca_producto, Codigo FROM Productos ORDER BY Nombre_producto";
                DataTable tablaProductos = new DataTable();

                using (MySqlConnection conexion = new MySqlConnection(cadena)) // Usa tu cadena de conexión a MySQL
                {
                    conexion.Open();

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion))
                    {
                        adaptador.Fill(tablaProductos);
                    }

                    // Crear columna para mostrar el nombre + marca
                    tablaProductos.Columns.Add("NombreCompleto", typeof(string), "Nombre_producto + ' ' + Marca_producto");

                    // Configurar ComboBox
                    comboBox1.DataSource = tablaProductos;
                    comboBox1.DisplayMember = "NombreCompleto";
                    comboBox1.ValueMember = "Clave_producto"; // ID del producto (interno)

                    // Autocompletado con nombre+marca y código de barras
                    AutoCompleteStringCollection autocompletado = new AutoCompleteStringCollection();
                    foreach (DataRow fila in tablaProductos.Rows)
                    {
                        string nombreCompleto = fila["NombreCompleto"].ToString();
                        string codigoBarras = fila["Codigo"].ToString();

                        autocompletado.Add(nombreCompleto);
                        autocompletado.Add(codigoBarras);
                    }

                    comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    comboBox1.AutoCompleteCustomSource = autocompletado;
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

        public void CargarProductosEnComboBox(ComboBox comboBox1, int selectV)
        {
            try
            {
                string consulta = "SELECT Productos.Clave_producto, Productos.Nombre_producto, Productos.Marca_producto, Productos.Codigo, Productos.Precio_neto FROM Productos INNER JOIN Detalle_ventas ON Detalle_ventas.Clave_producto = Productos.Clave_producto WHERE Detalle_ventas.Clave_venta = @seleccionado";
                DataTable tablaProductos = new DataTable();

                using (MySqlConnection conexion = new MySqlConnection(cadena)) // Usa tu cadena de conexión a MySQL
                {
                    conexion.Open();

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion))
                    {
                        adaptador.SelectCommand.Parameters.AddWithValue("@seleccionado", selectV);
                        adaptador.Fill(tablaProductos);
                    }

                    // Crear columna para mostrar el nombre + marca
                    tablaProductos.Columns.Add("NombreCompleto", typeof(string), "Nombre_producto + ' ' + Marca_producto");

                    // Configurar ComboBox
                    comboBox1.DataSource = tablaProductos;
                    comboBox1.DisplayMember = "NombreCompleto";
                    comboBox1.ValueMember = "Clave_producto"; // ID del producto (interno)

                    // Autocompletado con nombre+marca y código de barras
                    AutoCompleteStringCollection autocompletado = new AutoCompleteStringCollection();
                    foreach (DataRow fila in tablaProductos.Rows)
                    {
                        string nombreCompleto = fila["NombreCompleto"].ToString();
                        string codigoBarras = fila["Codigo"].ToString();

                        autocompletado.Add(nombreCompleto);
                        autocompletado.Add(codigoBarras);
                    }

                    comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    comboBox1.AutoCompleteCustomSource = autocompletado;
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

        public (int, string, decimal, decimal, string, string)[] showEmpleados()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    int cantidad;
                    using (MySqlCommand cm = new MySqlCommand("SELECT COUNT(*) FROM Usuarios WHERE Tipo_usuario = 'Empleado'", conexion))
                    {
                        cantidad = Convert.ToInt32(cm.ExecuteScalar());
                    }
                    (int, string, decimal, decimal, string, string)[] empleados = new (int, string, decimal, decimal, string, string)[cantidad];
                    string consulta = "SELECT Usuarios.Clave_usuario, Usuarios.Primer_nombre, Usuarios.Segundo_nombre, Usuarios.Tercer_nombre, Usuarios.Apellido_paterno, Usuarios.Apellido_materno, Ganancias_usuario.Ganancias, Ganancias_usuario.Perdidas, Usuarios.Contrasena, Usuarios.Telefono FROM Usuarios INNER JOIN Ganancias_usuario ON Usuarios.Clave_usuario=Ganancias_usuario.Clave_usuario WHERE Tipo_usuario = 'Empleado'";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                empleados[i] = ((reader.GetInt32(0), (reader.GetString(1) + " ") + (!reader.IsDBNull(2) ? (reader.GetString(2) + " ") : "") + (!reader.IsDBNull(3) ? (reader.GetString(3) + " ") : "") + (!reader.IsDBNull(4) ? (reader.GetString(4) + " ") : "") + (!reader.IsDBNull(5) ? (reader.GetString(5) + " ") : ""), reader.GetDecimal(6), reader.GetDecimal(7), reader.GetString(8), (!reader.IsDBNull(9) ? reader.GetString(9) : "")));
                                i++;
                            }
                            return empleados;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new (int, string, decimal, decimal, string, string)[0];
            }
            catch (Exception ex)
            {
                return new (int, string, decimal, decimal, string, string)[0];
            }
        }

        public List<(string, string, string, string, string, string, string)> showEmpleado(int idempleado)
        {
            List<(string, string, string, string, string, string, string)> empleados = new List<(string, string, string, string, string, string, string)>();

            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = @"SELECT Primer_nombre, Segundo_nombre, Tercer_nombre, Apellido_paterno, Apellido_materno, Contrasena, Telefono FROM Usuarios WHERE Clave_usuario = @usuario";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@usuario", idempleado);
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                empleados.Add((
                                    reader.GetString(0),
                                    !reader.IsDBNull(1) ? reader.GetString(1) : "",
                                    !reader.IsDBNull(2) ? reader.GetString(2) : "",
                                    !reader.IsDBNull(3) ? reader.GetString(3) : "",
                                    !reader.IsDBNull(4) ? reader.GetString(4) : "",
                                    reader.GetString(5),
                                    !reader.IsDBNull(6) ? reader.GetString(6) : ""
                                ));
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error en base de datos: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general: " + ex.Message);
            }

            return empleados;
        }


        public void editarEmpleado(int idempleado, string Pnombre, string Snombre, string Tnombre, string apellidoP, string apellidoM, string contra, string numero)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "UPDATE Usuarios SET Primer_nombre = @Pnombre, Segundo_nombre = @Snombre, Tercer_nombre = @Tnombre, Apellido_paterno = @apellidoP, Apellido_materno = @apellidoM, Contrasena = @contra, Telefono = @numero WHERE Clave_usuario = @usuario";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@usuario", idempleado);
                        cm.Parameters.AddWithValue("@Pnombre", Pnombre);
                        cm.Parameters.AddWithValue("@Snombre", Snombre);
                        cm.Parameters.AddWithValue("@Tnombre", Tnombre);
                        cm.Parameters.AddWithValue("@apellidoP", apellidoP);
                        cm.Parameters.AddWithValue("@apellidoM", apellidoM);
                        cm.Parameters.AddWithValue("@contra", contra);
                        cm.Parameters.AddWithValue("@numero", numero);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Empleado editado");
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

        public void eliminarEmpleado(int idempleado)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "DELETE FROM Usuarios WHERE Clave_usuario = @usuario";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@usuario", idempleado);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Empleado eliminado");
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

        public void agregarEmpleado(string Pnombre, string Snombre, string Tnombre, string apellidoP, string apellidoM, string contra, string numero)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadena))
            {
                conexion.Open();

                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        string consulta1 = "INSERT INTO Usuarios (Primer_nombre, Segundo_nombre, Tercer_nombre, Apellido_paterno, Apellido_materno, Contrasena, Telefono, Tipo_usuario) " +
                                           "VALUES (@Pnombre, @Snombre, @Tnombre, @apellidoP, @apellidoM, @contra, @numero, 'Empleado')";

                        using (MySqlCommand cm1 = new MySqlCommand(consulta1, conexion, transaccion))
                        {
                            cm1.Parameters.AddWithValue("@Pnombre", Pnombre);
                            cm1.Parameters.AddWithValue("@Snombre", Snombre);
                            cm1.Parameters.AddWithValue("@Tnombre", Tnombre);
                            cm1.Parameters.AddWithValue("@apellidoP", apellidoP);
                            cm1.Parameters.AddWithValue("@apellidoM", apellidoM);
                            cm1.Parameters.AddWithValue("@contra", contra);
                            cm1.Parameters.AddWithValue("@numero", numero);
                            cm1.ExecuteNonQuery();
                        }

                        string consulta2 = "INSERT INTO Ganancias_usuario (Clave_usuario, Ganancias, Perdidas) VALUES (LAST_INSERT_ID(), 0, 0)";
                        using (MySqlCommand cm2 = new MySqlCommand(consulta2, conexion, transaccion))
                        {
                            cm2.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        MessageBox.Show("Empleado agregado correctamente.");
                    }
                    catch (MySqlException)
                    {
                        transaccion.Rollback();
                        MessageBox.Show("Error en la conexion a la base de datos");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MessageBox.Show($"Error: {ex.Message}");
                    }
                }
            }
        }

        public void agregarProveedor(string nombre, string direccion, string telefono, string correo)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta1 = "INSERT INTO Proveedores (Nombre, Direccion, Telefono, Correo_electronico) VALUES (@nombre, @direccion, @telefono, @correo)";
                    using (MySqlCommand cm1 = new MySqlCommand(consulta1, conexion))
                    {
                        cm1.Parameters.AddWithValue("@nombre", nombre);
                        cm1.Parameters.AddWithValue("@direccion", direccion);
                        cm1.Parameters.AddWithValue("@telefono", telefono);
                        cm1.Parameters.AddWithValue("@correo", correo);
                        cm1.ExecuteNonQuery();
                    }
                    MessageBox.Show("Proveedor agregado correctamente.");
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexion a la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public (int, string, string, string, string)[] showProveedores()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    int cantidad;
                    using (MySqlCommand cm = new MySqlCommand("SELECT COUNT(*) FROM Proveedores", conexion))
                    {
                        cantidad = Convert.ToInt32(cm.ExecuteScalar());
                    }
                    (int, string, string, string, string)[] proveedores = new (int, string, string, string, string)[cantidad];
                    string consulta = "SELECT Clave_proveedor, Nombre, Direccion, Telefono, Correo_electronico FROM Proveedores";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                proveedores[i] = (reader.GetInt32(0), reader.GetString(1), (!reader.IsDBNull(2) ? reader.GetString(2) : ""), (!reader.IsDBNull(3) ? reader.GetString(3) : ""), (!reader.IsDBNull(4) ? reader.GetString(4) : ""));
                                i++;
                            }
                            return proveedores;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new (int, string, string, string, string)[0];
            }
            catch (Exception ex)
            {
                return new (int, string, string, string, string)[0];
            }
        }

        public void eliminarProveedor(int idproveedor)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "DELETE FROM Proveedores WHERE Clave_proveedor = @proveedor";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@proveedor", idproveedor);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Proveedor eliminado");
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

        public (string, string, string, string)? showProveedor(int idproveedor)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "SELECT Nombre, Direccion, Telefono, Correo_electronico FROM Proveedores WHERE  Clave_proveedor = @proveedor";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@proveedor", idproveedor);
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return (reader.GetString(0), (!reader.IsDBNull(1) ? reader.GetString(1) : ""), (!reader.IsDBNull(2) ? reader.GetString(2) : ""), (!reader.IsDBNull(3) ? reader.GetString(3) : ""));
                            }
                            return null;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void editarProveedor(int idproveedor, string nombre, string direccion, string telefono, string correo)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "UPDATE Proveedores SET Nombre = @nombre, Direccion = @direccion, Telefono = @telefono, Correo_electronico = @correo WHERE Clave_proveedor = @proveedor";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@proveedor", idproveedor);
                        cm.Parameters.AddWithValue("@nombre", nombre);
                        cm.Parameters.AddWithValue("@direccion", direccion);
                        cm.Parameters.AddWithValue("@telefono", telefono);
                        cm.Parameters.AddWithValue("@correo", correo);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Proveedor editado");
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

        public void CargarProveedoresEnComboBox(ComboBox comboBoxProveedores)
        {
            try
            {
                string consulta = "SELECT Clave_proveedor, Nombre FROM Proveedores";
                DataTable tablaProveedores = new DataTable();

                using (MySqlConnection conexion = new MySqlConnection(cadena)) // Usa tu cadena de conexión a MySQL
                {
                    conexion.Open();

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion))
                    {
                        adaptador.Fill(tablaProveedores);
                    }

                    // Configurar ComboBox
                    comboBoxProveedores.DataSource = tablaProveedores;
                    comboBoxProveedores.DisplayMember = "Nombre"; // Mostrar solo el nombre
                    comboBoxProveedores.ValueMember = "Clave_proveedor";     // Internamente usar la clave


                    // Autocompletado con nombres de proveedores
                    AutoCompleteStringCollection autocompletado = new AutoCompleteStringCollection();
                    foreach (DataRow fila in tablaProveedores.Rows)
                    {
                        autocompletado.Add(fila["Nombre"].ToString());
                    }

                    comboBoxProveedores.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    comboBoxProveedores.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    comboBoxProveedores.AutoCompleteCustomSource = autocompletado;
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexión con la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void CargarVentasEnComboBox(ComboBox comboBoxVentas)
        {
            try
            {
                string consulta = "SELECT Clave_venta FROM Ventas WHERE Objetos_vendidos > 0";
                DataTable tablaVentas = new DataTable();

                using (MySqlConnection conexion = new MySqlConnection(cadena)) // Usa tu cadena de conexión a MySQL
                {
                    conexion.Open();

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion))
                    {
                        adaptador.Fill(tablaVentas);
                    }

                    // Configurar ComboBox
                    comboBoxVentas.DataSource = tablaVentas;
                    comboBoxVentas.DisplayMember = "Clave_venta";   // Mostrar clave al usuario
                    comboBoxVentas.ValueMember = "Clave_venta";     // Usar la misma como valor interno

                    // Autocompletado con claves de venta
                    AutoCompleteStringCollection autocompletado = new AutoCompleteStringCollection();
                    foreach (DataRow fila in tablaVentas.Rows)
                    {
                        autocompletado.Add(fila["Clave_venta"].ToString());
                    }

                    comboBoxVentas.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    comboBoxVentas.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    comboBoxVentas.AutoCompleteCustomSource = autocompletado;
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexión con la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void agregarProducto(string nombre, string marca, string codigo, decimal precioB, decimal precioN, decimal porcentaje, int cantidad, int proveedor)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta1 = "INSERT INTO Productos (Nombre_producto, Marca_producto, Codigo, Precio_bruto, Porcentaje, Precio_neto, Clave_proveedor) VALUES (@nombre, @marca, @codigo, @precioB, @Porcentaje, @precioN, @claveP)";
                    using (MySqlCommand cm1 = new MySqlCommand(consulta1, conexion))
                    {
                        cm1.Parameters.AddWithValue("@nombre", nombre);
                        cm1.Parameters.AddWithValue("@marca", marca);
                        cm1.Parameters.AddWithValue("@codigo", codigo);
                        cm1.Parameters.AddWithValue("@precioB", precioB);
                        cm1.Parameters.AddWithValue("@Porcentaje", porcentaje);
                        cm1.Parameters.AddWithValue("@precioN", precioN);
                        cm1.Parameters.AddWithValue("@claveP", proveedor);
                        cm1.ExecuteNonQuery();
                    }
                    string consulta2 = "INSERT INTO Inventario (Clave_producto, Cantidad) VALUES (LAST_INSERT_ID(), @cantidad)";
                    using (MySqlCommand cm2 = new MySqlCommand(consulta2, conexion))
                    {
                        cm2.Parameters.AddWithValue("@cantidad", cantidad);
                        cm2.ExecuteNonQuery();
                    }
                    MessageBox.Show("Producto agregado correctamente.");
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexión con la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void eliminarProducto(int idproducto)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "DELETE FROM Productos WHERE Clave_producto = @producto";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@producto", idproducto);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Producto eliminado");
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

        public void editarProducto(int idProducto, string nombre, string marca, string codigo, decimal precioBruto, decimal precioNeto, decimal porcentaje, int cantidad, int claveProveedor)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = @"UPDATE Productos 
                                SET Nombre_producto = @nombre, 
                                    Marca_producto = @marca, 
                                    Codigo = @codigo, 
                                    Precio_bruto = @precioBruto, 
                                    Porcentaje = @porcentaje,
                                    Precio_neto = @precioNeto, 
                                    Clave_proveedor = @claveProveedor 
                                WHERE Clave_producto = @idProducto";

                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@idProducto", idProducto);
                        cm.Parameters.AddWithValue("@nombre", nombre);
                        cm.Parameters.AddWithValue("@marca", marca);
                        cm.Parameters.AddWithValue("@codigo", codigo);
                        cm.Parameters.AddWithValue("@precioBruto", precioBruto);
                        cm.Parameters.AddWithValue("@porcentaje", porcentaje);
                        cm.Parameters.AddWithValue("@precioNeto", precioNeto);
                        cm.Parameters.AddWithValue("@claveProveedor", claveProveedor);

                        cm.ExecuteNonQuery();
                    }
                    string consulta2 = "UPDATE Inventario SET Cantidad = @cantidad WHERE Clave_producto = @idProducto";
                    using (MySqlCommand cm2 = new MySqlCommand(consulta2, conexion))
                    {
                        cm2.Parameters.AddWithValue("@cantidad", cantidad);
                        cm2.Parameters.AddWithValue("@idProducto", idProducto);
                        cm2.ExecuteNonQuery();
                    }
                    MessageBox.Show("Producto editado correctamente.");
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexión con la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public (int, int, string, string, string, decimal, decimal, decimal, string, int)[] showProducto(int idproducto)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();


                    (int, int, string, string, string, decimal, decimal, decimal, string, int)[] productos = new (int, int, string, string, string, decimal, decimal, decimal, string, int)[1];

                    // Consulta completa
                    string consulta = @"
                SELECT 
                    Productos.Clave_producto,
                    Proveedores.Clave_proveedor,
                    Productos.Nombre_producto,
                    Productos.Marca_producto,
                    Productos.Codigo,
                    Productos.Precio_bruto,
                    Productos.Precio_neto,
                    Productos.Porcentaje,
                    Proveedores.Nombre,
                    Inventario.Cantidad
                FROM Productos
                INNER JOIN Proveedores ON Productos.Clave_proveedor = Proveedores.Clave_proveedor
                INNER JOIN Inventario ON Productos.Clave_producto = Inventario.Clave_producto
                WHERE Productos.Clave_producto = @producto";

                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@producto", idproducto);

                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                productos[i] = (
                                    reader.GetInt32(0),  // Clave_producto
                                    reader.GetInt32(1),  // Clave_proveedor
                                    reader.GetString(2), // Nombre_producto
                                    reader.GetString(3), // Marca_producto
                                    reader.IsDBNull(4) ? "" : reader.GetString(4), // Codigo
                                    reader.GetDecimal(5), // Precio_bruto
                                    reader.GetDecimal(6), // Precio_neto
                                    reader.GetDecimal(7), // Porcentaje
                                    reader.IsDBNull(8) ? "" : reader.GetString(8), // Nombre proveedor
                                    reader.GetInt32(9)  // Cantidad
                                );
                                i++;
                            }
                        }
                    }

                    return productos;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
                return new (int, int, string, string, string, decimal, decimal, decimal, string, int)[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general: " + ex.Message);
                return new (int, int, string, string, string, decimal, decimal, decimal, string, int)[0];
            }
        }

        public List<(int, int, string, string, string, decimal, decimal, string, int)> showProductos()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();

                    // 1. Obtener cantidad de registr

                    // 2. Crear arreglo con el tamaño exacto
                    var productos = new List<(int, int, string, string, string, decimal, decimal, string, int)>();

                    // 3. Consulta completa con JOINs
                    string consulta = "SELECT Productos.Clave_producto, Proveedores.Clave_proveedor, Productos.Nombre_producto, Productos.Marca_producto, Productos.Codigo, Productos.Precio_bruto, Productos.Precio_neto, Proveedores.Nombre, Inventario.Cantidad FROM Productos INNER JOIN Proveedores ON Productos.Clave_proveedor = Proveedores.Clave_proveedor INNER JOIN Inventario ON Productos.Clave_producto = Inventario.Clave_producto";

                    // 4. Ejecutar y llenar el arreglo
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    using (MySqlDataReader reader = cm.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add((
                                reader.GetInt32(0),  // Clave_producto
                                reader.GetInt32(1),  // Clave_proveedor
                                reader.GetString(2), // Nombre_producto
                                !reader.IsDBNull(3) ? reader.GetString(3) : "", // Marca_producto
                                !reader.IsDBNull(4) ? reader.GetString(4) : "", // Codigo
                                reader.GetDecimal(5), // Precio_bruto
                                reader.GetDecimal(6), // Precio_neto
                                !reader.IsDBNull(7) ? reader.GetString(7) : "", // Nombre proveedor
                                reader.GetInt32(8)  // Cantidad
                            ));
                        }
                    }

                    return productos;
                }
            }
            catch (MySqlException)
            {
                return new List<(int, int, string, string, string, decimal, decimal, string, int)>();
            }
            catch (Exception ex)
            {
                return new List<(int, int, string, string, string, decimal, decimal, string, int)>();
            }
        }

        public (int, int, int, string, int, decimal)[] showDevoluciones()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    int cantidad;
                    using (MySqlCommand cm = new MySqlCommand("SELECT COUNT(*) FROM Devoluciones", conexion))
                    {
                        cantidad = Convert.ToInt32(cm.ExecuteScalar());
                    }
                    (int, int, int, string, int, decimal)[] devoluciones = new (int, int, int, string, int, decimal)[cantidad];
                    string consulta = "SELECT Devoluciones.Clave_Devolucion, Productos.Clave_producto, Devoluciones.Clave_venta, Productos.Nombre_producto, Productos.Marca_producto, Devoluciones.Cantidad, Devoluciones.Total FROM Devoluciones INNER JOIN Productos ON Devoluciones.Clave_producto = Productos.Clave_producto";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                devoluciones[i] = (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), (reader.GetString(3) + " " + reader.GetString(4)), reader.GetInt32(5), reader.GetDecimal(6));
                                i++;
                            }
                            return devoluciones;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return new (int, int, int, string, int, decimal)[0];
            }
            catch (Exception ex)
            {
                return new (int, int, int, string, int, decimal)[0];
            }
        }

        public (int, decimal)? showDevolucion(int claveDevolucion)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "SELECT Cantidad, Total FROM Devoluciones WHERE Clave_Devolucion = @clave";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@clave", claveDevolucion);
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return (reader.GetInt32(0), reader.GetDecimal(1));
                            }
                            return null;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void agregarDevolucion(int claveProducto, int claveVenta, int cantidad, decimal total)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    int maxC;
                    conexion.Open();
                    using (MySqlCommand com=new MySqlCommand("SELECT Cantidad FROM Detalle_ventas WHERE Clave_venta = @clave AND Clave_producto = @prod", conexion))
                    {
                        com.Parameters.AddWithValue("@clave", claveVenta);
                        com.Parameters.AddWithValue("@prod", claveProducto);
                        using (MySqlDataReader reader = com.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                maxC = reader.GetInt32(0);
                            }
                            else
                            {
                                throw new Exception("No se encontró la venta especificada.");
                            }
                        }
                    }
                    if (cantidad < maxC)
                    {
                        string consulta = "INSERT INTO Devoluciones (Clave_producto, Clave_venta, Cantidad, Total) VALUES (@claveProducto, @claveVenta, @cantidad, @total)";
                        using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                        {
                            cm.Parameters.AddWithValue("@claveProducto", claveProducto);
                            cm.Parameters.AddWithValue("@claveVenta", claveVenta);
                            cm.Parameters.AddWithValue("@cantidad", cantidad);
                            cm.Parameters.AddWithValue("@total", total);
                            cm.ExecuteNonQuery();
                            MessageBox.Show("Devolución agregada correctamente.");
                        }
                        /*consulta = "UPDATE Inventario SET Cantidad = Cantidad + @cantidad WHERE Clave_producto = @claveProducto";
                        using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                        {
                            cm.Parameters.AddWithValue("@cantidad", cantidad);
                            cm.Parameters.AddWithValue("@claveProducto", claveProducto);
                            cm.ExecuteNonQuery();
                        }*/
                    }
                    else if (cantidad == maxC)
                    {
                        string consulta = "INSERT INTO Devoluciones (Clave_producto, Clave_venta, Cantidad, Total) VALUES (@claveProducto, @claveVenta, @cantidad, @total)";
                        using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                        {
                            cm.Parameters.AddWithValue("@claveProducto", claveProducto);
                            cm.Parameters.AddWithValue("@claveVenta", claveVenta);
                            cm.Parameters.AddWithValue("@cantidad", cantidad);
                            cm.Parameters.AddWithValue("@total", total);
                            cm.ExecuteNonQuery();
                            MessageBox.Show("Devolución agregada correctamente.");
                        }
                        consulta = "DELETE FROM Detalle_ventas WHERE Clave_venta = @clave AND Clave_producto = @prod";
                        using (MySqlCommand com = new MySqlCommand(consulta, conexion))
                        {
                            com.Parameters.AddWithValue("@clave", claveVenta);
                            com.Parameters.AddWithValue("@prod", claveProducto);
                            com.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        MessageBox.Show("La cantidad de devolución no puede ser mayor a la cantidad vendida.");
                    }
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexión con la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public void eliminarDevolucion(int claveDevolucion)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "DELETE FROM Devoluciones WHERE Clave_Devolucion = @clave";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@clave", claveDevolucion);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Devolución eliminada");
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

        public void editarDevolucion(int claveDevolucion, int claveProducto, int claveVenta, int cantidad, decimal total)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    string consulta = "UPDATE Devoluciones SET Clave_producto = @claveProducto, Clave_venta = @claveVenta, Cantidad = @cantidad, Total = @total WHERE Clave_Devolucion = @claveDevolucion";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@claveDevolucion", claveDevolucion);
                        cm.Parameters.AddWithValue("@claveProducto", claveProducto);
                        cm.Parameters.AddWithValue("@claveVenta", claveVenta);
                        cm.Parameters.AddWithValue("@cantidad", cantidad);
                        cm.Parameters.AddWithValue("@total", total);
                        cm.ExecuteNonQuery();
                        MessageBox.Show("Devolución editada correctamente.");
                    }
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("Error en la conexión con la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        public (int, string, decimal)[] buscarProductoCodigo(string entrada)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();

                    List<(int, string, decimal)> productos = new List<(int, string, decimal)>();

                    string consulta = "SELECT Clave_producto, Nombre_producto, Marca_producto, Precio_neto FROM Productos WHERE Codigo = @codi";

                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@codi", entrada);

                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                productos.Add(
                                    (reader.GetInt32(0),
                                    reader.GetString(1) + " " + reader.GetString(2),
                                    reader.GetDecimal(3))
                                );
                            }
                        }
                    }

                    return productos.ToArray();
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("El código de barras no está en la base de datos.", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Array.Empty<(int, string, decimal)>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error general: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Array.Empty<(int, string, decimal)>();
            }
        }


        public (int, string, decimal)[] buscarProductoClave(int entrada)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    (int, string, decimal)[] productos = new (int, string, decimal)[1];
                    string consulta = "SELECT Clave_producto, Nombre_producto, Marca_producto, Precio_neto FROM Productos WHERE Clave_producto = @clave";
                    using (MySqlCommand cm = new MySqlCommand(consulta, conexion))
                    {
                        cm.Parameters.AddWithValue("@clave", entrada);
                        using (MySqlDataReader reader = cm.ExecuteReader())
                        {
                            int i = 0;
                            while (reader.Read())
                            {
                                productos[i] = (reader.GetInt32(0), reader.GetString(1) + " " + reader.GetString(2), reader.GetDecimal(3));
                                i++;
                            }
                            return productos;
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("La clave del producto no esta en la base de datos");
                return new (int, string, decimal)[0];
            }
            catch (Exception ex)
            {
                return new (int, string, decimal)[0];
            }
        }

        public void AgregarVenta(DataGridView dgvProductos, decimal GananciaTotal, int productos, int usuario)
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(cadena))
                {
                    conexion.Open();
                    MySqlTransaction transaccion = conexion.BeginTransaction();

                    try
                    {
                        int claveDia = ((int)DateTime.Now.DayOfWeek + 6) % 7 + 1; // 1 = Lunes, ..., 7 = Domingo
                        int semanaActual = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(DateTime.Now, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                        DateTime fechaActual = DateTime.Now.Date;
                        int idSemanaGanancia = 0;

                        // 1. Actualizar Semana_ganancias
                        // Comprobar si ya existe el registro
                        string select = "SELECT COUNT(*) FROM Semana_ganancias WHERE Semana = @semana AND Clave_dia = @dia";
                        using (MySqlCommand cmdCheck = new MySqlCommand(select, conexion, transaccion))
                        {
                            cmdCheck.Parameters.AddWithValue("@semana", semanaActual);
                            cmdCheck.Parameters.AddWithValue("@dia", claveDia);
                            int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                            if (existe > 0)
                            {
                                // Actualizar
                                string update = "UPDATE Semana_ganancias SET Ganancias = Ganancias + @ganancia WHERE Semana = @semana AND Clave_dia = @dia";
                                using (MySqlCommand cmdUpdate = new MySqlCommand(update, conexion, transaccion))
                                {
                                    cmdUpdate.Parameters.AddWithValue("@ganancia", GananciaTotal);
                                    cmdUpdate.Parameters.AddWithValue("@semana", semanaActual);
                                    cmdUpdate.Parameters.AddWithValue("@dia", claveDia);
                                    cmdUpdate.ExecuteNonQuery();
                                }

                                // Obtener ID después de actualizar
                                string selectId = "SELECT ID FROM Semana_ganancias WHERE Semana = @semana AND Clave_dia = @dia";
                                using (MySqlCommand cmdSelect = new MySqlCommand(selectId, conexion, transaccion))
                                {
                                    cmdSelect.Parameters.AddWithValue("@semana", semanaActual);
                                    cmdSelect.Parameters.AddWithValue("@dia", claveDia);
                                    idSemanaGanancia = Convert.ToInt32(cmdSelect.ExecuteScalar());
                                }
                            }
                            else
                            {
                                // Insertar
                                string insert = "INSERT INTO Semana_ganancias (Semana, Clave_dia, Ganancias, Fecha) VALUES (@semana, @dia, @ganancia, @fecha)";
                                using (MySqlCommand cmdInsert = new MySqlCommand(insert, conexion, transaccion))
                                {
                                    cmdInsert.Parameters.AddWithValue("@semana", semanaActual);
                                    cmdInsert.Parameters.AddWithValue("@dia", claveDia);
                                    cmdInsert.Parameters.AddWithValue("@ganancia", GananciaTotal);
                                    cmdInsert.Parameters.AddWithValue("@fecha", fechaActual);
                                    cmdInsert.ExecuteNonQuery();
                                    idSemanaGanancia = (int)cmdInsert.LastInsertedId;
                                }
                            }
                        }

                        // 2. Insertar en tabla Ventas
                        string insertVenta = "INSERT INTO Ventas (Fecha_venta, Ganancia_total, Objetos_vendidos, Clave_usuario, Clave_semana) VALUES (@fecha, @ganancia, @objetos, @user, @Seman); SELECT LAST_INSERT_ID();";
                        int claveVenta;

                        using (MySqlCommand cmdVenta = new MySqlCommand(insertVenta, conexion, transaccion))
                        {
                            cmdVenta.Parameters.AddWithValue("@fecha", DateTime.Now);
                            cmdVenta.Parameters.AddWithValue("@ganancia", GananciaTotal);
                            cmdVenta.Parameters.AddWithValue("@objetos", productos);
                            cmdVenta.Parameters.AddWithValue("@user", usuario);
                            cmdVenta.Parameters.AddWithValue("@Seman", idSemanaGanancia);
                            claveVenta = Convert.ToInt32(cmdVenta.ExecuteScalar());
                        }

                        // 3. Insertar productos en Detalle_ventas
                        foreach (DataGridViewRow row in dgvProductos.Rows)
                        {
                            if (row.IsNewRow) continue;

                            int claveProducto = Convert.ToInt32(row.Cells[0].Value);
                            int cantidad = Convert.ToInt32(row.Cells[3].Value);
                            decimal total = Convert.ToDecimal(row.Cells[4].Value);

                            string insertDetalle = @"INSERT INTO Detalle_ventas 
                        (Clave_venta, Clave_producto, Cantidad, Total) 
                        VALUES (@venta, @producto, @cantidad, @total)";

                            using (MySqlCommand cmdDetalle = new MySqlCommand(insertDetalle, conexion, transaccion))
                            {
                                cmdDetalle.Parameters.AddWithValue("@venta", claveVenta);
                                cmdDetalle.Parameters.AddWithValue("@producto", claveProducto);
                                cmdDetalle.Parameters.AddWithValue("@cantidad", cantidad);
                                cmdDetalle.Parameters.AddWithValue("@total", total);
                                cmdDetalle.ExecuteNonQuery();
                            }
                        }

                        // 4. Actualizar inventario
                        foreach (DataGridViewRow row in dgvProductos.Rows)
                        {
                            if (row.IsNewRow) continue;
                            int claveProducto = Convert.ToInt32(row.Cells[0].Value);
                            int cantidad = Convert.ToInt32(row.Cells[3].Value);

                            string consultaI = "UPDATE Inventario SET Cantidad = Cantidad - @cantidad WHERE Clave_producto = @producto AND Cantidad >= @cantidad";
                            using (MySqlCommand cm = new MySqlCommand(consultaI, conexion, transaccion))
                            {
                                cm.Parameters.AddWithValue("@cantidad", cantidad);
                                cm.Parameters.AddWithValue("@producto", claveProducto);
                                int filasAfectadas = cm.ExecuteNonQuery();

                                if (filasAfectadas == 0)
                                {
                                    throw new Exception($"No hay suficiente stock para el producto con clave {row.Cells[1].Value}.");
                                }
                            }
                        }

                        // 5. Actualizar ganancias del usuario
                        string consultaUsuario = "UPDATE Ganancias_usuario SET Ganancias = Ganancias + @ganancia WHERE Clave_usuario = @usuario";
                        using (MySqlCommand cm = new MySqlCommand(consultaUsuario, conexion, transaccion))
                        {
                            cm.Parameters.AddWithValue("@ganancia", GananciaTotal);
                            cm.Parameters.AddWithValue("@usuario", usuario);
                            cm.ExecuteNonQuery();
                        }

                        

                        transaccion.Commit();
                        MessageBox.Show("Venta registrada con éxito.");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        MessageBox.Show("Error al guardar venta: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

    }

}
