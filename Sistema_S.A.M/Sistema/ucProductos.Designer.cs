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
            cbProveedor = new ComboBox();
            lblPrecioNeto = new Label();
            txtPrecioNeto = new TextBox();
            ClaveProducto = new DataGridViewTextBoxColumn();
            ClaveProveedor = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            PrecioBruto = new DataGridViewTextBoxColumn();
            PrecioNeto = new DataGridViewTextBoxColumn();
            Proveedor = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(77, 88);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(150, 20);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Nombre de producto";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(256, 88);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(130, 20);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "Nombre de marca";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(423, 88);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(124, 20);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Codigo de barras";
            // 
            // lblPrecioBruto
            // 
            lblPrecioBruto.AutoSize = true;
            lblPrecioBruto.Location = new Point(586, 88);
            lblPrecioBruto.Name = "lblPrecioBruto";
            lblPrecioBruto.Size = new Size(90, 20);
            lblPrecioBruto.TabIndex = 3;
            lblPrecioBruto.Text = "Precio bruto";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Location = new Point(77, 187);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(163, 20);
            lblPorcentaje.TabIndex = 4;
            lblPorcentaje.Text = "Porcentaje de ganancia";
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(425, 187);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(77, 20);
            lblProveedor.TabIndex = 5;
            lblProveedor.Text = "Proveedor";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(592, 187);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(69, 20);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // txtNombreP
            // 
            txtNombreP.Location = new Point(77, 112);
            txtNombreP.Margin = new Padding(3, 4, 3, 4);
            txtNombreP.Name = "txtNombreP";
            txtNombreP.Size = new Size(114, 27);
            txtNombreP.TabIndex = 8;
            // 
            // txtNombreM
            // 
            txtNombreM.Location = new Point(256, 112);
            txtNombreM.Margin = new Padding(3, 4, 3, 4);
            txtNombreM.Name = "txtNombreM";
            txtNombreM.Size = new Size(114, 27);
            txtNombreM.TabIndex = 9;
            // 
            // txtCodigoB
            // 
            txtCodigoB.Location = new Point(423, 112);
            txtCodigoB.Margin = new Padding(3, 4, 3, 4);
            txtCodigoB.Name = "txtCodigoB";
            txtCodigoB.Size = new Size(114, 27);
            txtCodigoB.TabIndex = 10;
            // 
            // txtPrecioB
            // 
            txtPrecioB.Location = new Point(586, 112);
            txtPrecioB.Margin = new Padding(3, 4, 3, 4);
            txtPrecioB.Name = "txtPrecioB";
            txtPrecioB.Size = new Size(114, 27);
            txtPrecioB.TabIndex = 11;
            txtPrecioB.KeyPress += txtPrecioB_KeyPress;
            // 
            // txtPorcentaje
            // 
            txtPorcentaje.Location = new Point(77, 211);
            txtPorcentaje.Margin = new Padding(3, 4, 3, 4);
            txtPorcentaje.Name = "txtPorcentaje";
            txtPorcentaje.Size = new Size(114, 27);
            txtPorcentaje.TabIndex = 12;
            txtPorcentaje.KeyPress += txtPorcentaje_KeyPress;
            txtPorcentaje.KeyUp += txtPorcentaje_KeyUp;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(592, 211);
            txtCantidad.Margin = new Padding(3, 4, 3, 4);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(114, 27);
            txtCantidad.TabIndex = 14;
            txtCantidad.KeyPress += txtCantidad_KeyPress;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(478, 297);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(86, 31);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(360, 297);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(86, 31);
            btnEditar.TabIndex = 18;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(87, 65, 115);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(250, 297);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(86, 31);
            btnAgregar.TabIndex = 17;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Columns.AddRange(new DataGridViewColumn[] { ClaveProducto, ClaveProveedor, Producto, Marca, Codigo, PrecioBruto, PrecioNeto, Proveedor, Cantidad });
            dgTabla.Location = new Point(90, 373);
            dgTabla.Margin = new Padding(3, 4, 3, 4);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.RowHeadersWidth = 51;
            dgTabla.Size = new Size(599, 372);
            dgTabla.TabIndex = 16;
            dgTabla.CellClick += dgTabla_CellClick;
            // 
            // cbProveedor
            // 
            cbProveedor.FormattingEnabled = true;
            cbProveedor.Location = new Point(425, 211);
            cbProveedor.Margin = new Padding(3, 4, 3, 4);
            cbProveedor.Name = "cbProveedor";
            cbProveedor.Size = new Size(138, 28);
            cbProveedor.TabIndex = 20;
            cbProveedor.SelectedIndexChanged += cbProveedor_SelectedIndexChanged;
            // 
            // lblPrecioNeto
            // 
            lblPrecioNeto.AutoSize = true;
            lblPrecioNeto.Location = new Point(256, 187);
            lblPrecioNeto.Name = "lblPrecioNeto";
            lblPrecioNeto.Size = new Size(84, 20);
            lblPrecioNeto.TabIndex = 22;
            lblPrecioNeto.Text = "Precio neto";
            // 
            // txtPrecioNeto
            // 
            txtPrecioNeto.Location = new Point(256, 211);
            txtPrecioNeto.Margin = new Padding(3, 4, 3, 4);
            txtPrecioNeto.Name = "txtPrecioNeto";
            txtPrecioNeto.Size = new Size(114, 27);
            txtPrecioNeto.TabIndex = 23;
            txtPrecioNeto.KeyPress += txtPrecioNeto_KeyPress;
            // 
            // ClaveProducto
            // 
            ClaveProducto.HeaderText = "ClaveProducto";
            ClaveProducto.MinimumWidth = 6;
            ClaveProducto.Name = "ClaveProducto";
            ClaveProducto.ReadOnly = true;
            ClaveProducto.Visible = false;
            ClaveProducto.Width = 125;
            // 
            // ClaveProveedor
            // 
            ClaveProveedor.HeaderText = "ClaveProveedor";
            ClaveProveedor.MinimumWidth = 6;
            ClaveProveedor.Name = "ClaveProveedor";
            ClaveProveedor.ReadOnly = true;
            ClaveProveedor.Visible = false;
            ClaveProveedor.Width = 125;
            // 
            // Producto
            // 
            Producto.HeaderText = "Nombre de producto";
            Producto.MinimumWidth = 6;
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            Producto.Width = 125;
            // 
            // Marca
            // 
            Marca.HeaderText = "Marca";
            Marca.MinimumWidth = 6;
            Marca.Name = "Marca";
            Marca.ReadOnly = true;
            Marca.Width = 125;
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Codigo de barras";
            Codigo.MinimumWidth = 6;
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            Codigo.Width = 125;
            // 
            // PrecioBruto
            // 
            PrecioBruto.HeaderText = "Precio bruto";
            PrecioBruto.MinimumWidth = 6;
            PrecioBruto.Name = "PrecioBruto";
            PrecioBruto.ReadOnly = true;
            PrecioBruto.Width = 125;
            // 
            // PrecioNeto
            // 
            PrecioNeto.HeaderText = "Precio neto";
            PrecioNeto.MinimumWidth = 6;
            PrecioNeto.Name = "PrecioNeto";
            PrecioNeto.ReadOnly = true;
            PrecioNeto.Width = 125;
            // 
            // Proveedor
            // 
            Proveedor.HeaderText = "Proveedor";
            Proveedor.MinimumWidth = 6;
            Proveedor.Name = "Proveedor";
            Proveedor.ReadOnly = true;
            Proveedor.Width = 125;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            Cantidad.Width = 125;
            // 
            // ucProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtPrecioNeto);
            Controls.Add(lblPrecioNeto);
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
            Controls.Add(lblCantidad);
            Controls.Add(lblProveedor);
            Controls.Add(lblPorcentaje);
            Controls.Add(lblPrecioBruto);
            Controls.Add(lblCodigo);
            Controls.Add(lblMarca);
            Controls.Add(lblProducto);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucProductos";
            Size = new Size(835, 811);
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
        private Label lblPrecioNeto;
        private TextBox txtPrecioNeto;
        private DataGridViewTextBoxColumn ClaveProducto;
        private DataGridViewTextBoxColumn ClaveProveedor;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn PrecioBruto;
        private DataGridViewTextBoxColumn PrecioNeto;
        private DataGridViewTextBoxColumn Proveedor;
        private DataGridViewTextBoxColumn Cantidad;
    }
}
