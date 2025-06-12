namespace Sistema
{
    partial class ucProductos
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lblProducto = new Label();
            lblMarca = new Label();
            lblCodigo = new Label();
            lblPrecioBruto = new Label();
            lblPorcentaje = new Label();
            lblProveedor = new Label();
            lblCantidad = new Label();
            lblUbicacion = new Label();
            txtNombreP = new TextBox();
            txtNombreM = new TextBox();
            txtCodigoB = new TextBox();
            txtPrecioB = new TextBox();
            txtPorcentaje = new TextBox();
            txtCantidad = new TextBox();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnAgregar = new Button();
            dgTabla = new DataGridView();
            ClaveProducto = new DataGridViewTextBoxColumn();
            ClaveProveedor = new DataGridViewTextBoxColumn();
            ClaveUbicacion = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            PrecioBruto = new DataGridViewTextBoxColumn();
            PrecioNeto = new DataGridViewTextBoxColumn();
            Proveedor = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Ubicacion = new DataGridViewTextBoxColumn();
            cbProveedor = new ComboBox();
            cbUbicacion = new ComboBox();
            lblPrecioNeto = new Label();
            txtPrecioNeto = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(67, 66);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(119, 15);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Nombre de producto";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(224, 66);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(103, 15);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "Nombre de marca";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(370, 66);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(97, 15);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Codigo de barras";
            // 
            // lblPrecioBruto
            // 
            lblPrecioBruto.AutoSize = true;
            lblPrecioBruto.Location = new Point(513, 66);
            lblPrecioBruto.Name = "lblPrecioBruto";
            lblPrecioBruto.Size = new Size(72, 15);
            lblPrecioBruto.TabIndex = 3;
            lblPrecioBruto.Text = "Precio bruto";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Location = new Point(67, 140);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(130, 15);
            lblPorcentaje.TabIndex = 4;
            lblPorcentaje.Text = "Porcentaje de ganancia";
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(372, 140);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(61, 15);
            lblProveedor.TabIndex = 5;
            lblProveedor.Text = "Proveedor";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(518, 140);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(67, 206);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(60, 15);
            lblUbicacion.TabIndex = 7;
            lblUbicacion.Text = "Ubicación";
            // 
            // txtNombreP
            // 
            txtNombreP.Location = new Point(67, 84);
            txtNombreP.Name = "txtNombreP";
            txtNombreP.Size = new Size(100, 23);
            txtNombreP.TabIndex = 8;
            // 
            // txtNombreM
            // 
            txtNombreM.Location = new Point(224, 84);
            txtNombreM.Name = "txtNombreM";
            txtNombreM.Size = new Size(100, 23);
            txtNombreM.TabIndex = 9;
            // 
            // txtCodigoB
            // 
            txtCodigoB.Location = new Point(370, 84);
            txtCodigoB.Name = "txtCodigoB";
            txtCodigoB.Size = new Size(100, 23);
            txtCodigoB.TabIndex = 10;
            // 
            // txtPrecioB
            // 
            txtPrecioB.Location = new Point(513, 84);
            txtPrecioB.Name = "txtPrecioB";
            txtPrecioB.Size = new Size(100, 23);
            txtPrecioB.TabIndex = 11;
            // 
            // txtPorcentaje
            // 
            txtPorcentaje.Location = new Point(67, 158);
            txtPorcentaje.Name = "txtPorcentaje";
            txtPorcentaje.Size = new Size(100, 23);
            txtPorcentaje.TabIndex = 12;
            txtPorcentaje.KeyPress += txtPorcentaje_KeyPress;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(518, 158);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 14;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(418, 223);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(315, 223);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 18;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(87, 65, 115);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(219, 223);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 17;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Columns.AddRange(new DataGridViewColumn[] { ClaveProducto, ClaveProveedor, ClaveUbicacion, Producto, Marca, Codigo, PrecioBruto, PrecioNeto, Proveedor, Cantidad, Ubicacion });
            dgTabla.Location = new Point(79, 280);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.Size = new Size(524, 279);
            dgTabla.TabIndex = 16;
            dgTabla.CellClick += dgTabla_CellClick;
            // 
            // ClaveProducto
            // 
            ClaveProducto.HeaderText = "ClaveProducto";
            ClaveProducto.Name = "ClaveProducto";
            ClaveProducto.ReadOnly = true;
            ClaveProducto.Visible = false;
            // 
            // ClaveProveedor
            // 
            ClaveProveedor.HeaderText = "ClaveProveedor";
            ClaveProveedor.Name = "ClaveProveedor";
            ClaveProveedor.ReadOnly = true;
            ClaveProveedor.Visible = false;
            // 
            // ClaveUbicacion
            // 
            ClaveUbicacion.HeaderText = "ClaveUbicacion";
            ClaveUbicacion.Name = "ClaveUbicacion";
            ClaveUbicacion.ReadOnly = true;
            ClaveUbicacion.Visible = false;
            // 
            // Producto
            // 
            Producto.HeaderText = "Nombre de producto";
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            // 
            // Marca
            // 
            Marca.HeaderText = "Marca";
            Marca.Name = "Marca";
            Marca.ReadOnly = true;
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Codigo de barras";
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            // 
            // PrecioBruto
            // 
            PrecioBruto.HeaderText = "Precio bruto";
            PrecioBruto.Name = "PrecioBruto";
            PrecioBruto.ReadOnly = true;
            // 
            // PrecioNeto
            // 
            PrecioNeto.HeaderText = "Precio neto";
            PrecioNeto.Name = "PrecioNeto";
            PrecioNeto.ReadOnly = true;
            // 
            // Proveedor
            // 
            Proveedor.HeaderText = "Proveedor";
            Proveedor.Name = "Proveedor";
            Proveedor.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // Ubicacion
            // 
            Ubicacion.HeaderText = "Ubicación";
            Ubicacion.Name = "Ubicacion";
            Ubicacion.ReadOnly = true;
            // 
            // cbProveedor
            // 
            cbProveedor.FormattingEnabled = true;
            cbProveedor.Location = new Point(372, 158);
            cbProveedor.Name = "cbProveedor";
            cbProveedor.Size = new Size(121, 23);
            cbProveedor.TabIndex = 20;
            cbProveedor.SelectedIndexChanged += cbProveedor_SelectedIndexChanged;
            // 
            // cbUbicacion
            // 
            cbUbicacion.FormattingEnabled = true;
            cbUbicacion.Location = new Point(67, 224);
            cbUbicacion.Name = "cbUbicacion";
            cbUbicacion.Size = new Size(121, 23);
            cbUbicacion.TabIndex = 21;
            cbUbicacion.SelectedIndexChanged += cbUbicacion_SelectedIndexChanged;
            // 
            // lblPrecioNeto
            // 
            lblPrecioNeto.AutoSize = true;
            lblPrecioNeto.Location = new Point(224, 140);
            lblPrecioNeto.Name = "lblPrecioNeto";
            lblPrecioNeto.Size = new Size(67, 15);
            lblPrecioNeto.TabIndex = 22;
            lblPrecioNeto.Text = "Precio neto";
            // 
            // txtPrecioNeto
            // 
            txtPrecioNeto.Location = new Point(224, 158);
            txtPrecioNeto.Name = "txtPrecioNeto";
            txtPrecioNeto.Size = new Size(100, 23);
            txtPrecioNeto.TabIndex = 23;
            // 
            // ucProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtPrecioNeto);
            Controls.Add(lblPrecioNeto);
            Controls.Add(cbUbicacion);
            Controls.Add(cbProveedor);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgTabla);
            Controls.Add(txtCantidad);
            Controls.Add(txtPorcentaje);
            Controls.Add(txtPrecioB);
            Controls.Add(txtCodigoB);
            Controls.Add(txtNombreM);
            Controls.Add(txtNombreP);
            Controls.Add(lblUbicacion);
            Controls.Add(lblCantidad);
            Controls.Add(lblProveedor);
            Controls.Add(lblPorcentaje);
            Controls.Add(lblPrecioBruto);
            Controls.Add(lblCodigo);
            Controls.Add(lblMarca);
            Controls.Add(lblProducto);
            Name = "ucProductos";
            Size = new Size(731, 608);
            Load += ucProductos_Load;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProducto;
        private Label lblMarca;
        private Label lblCodigo;
        private Label lblPrecioBruto;
        private Label lblPorcentaje;
        private Label lblProveedor;
        private Label lblCantidad;
        private Label lblUbicacion;
        private TextBox txtNombreP;
        private TextBox txtNombreM;
        private TextBox txtCodigoB;
        private TextBox txtPrecioB;
        private TextBox txtPorcentaje;
        private TextBox txtCantidad;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnAgregar;
        private DataGridView dgTabla;
        private ComboBox cbProveedor;
        private DataGridViewTextBoxColumn ClaveProducto;
        private DataGridViewTextBoxColumn ClaveProveedor;
        private DataGridViewTextBoxColumn ClaveUbicacion;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn PrecioBruto;
        private DataGridViewTextBoxColumn PrecioNeto;
        private DataGridViewTextBoxColumn Proveedor;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Ubicacion;
        private ComboBox cbUbicacion;
        private Label lblPrecioNeto;
        private TextBox txtPrecioNeto;
    }
}
