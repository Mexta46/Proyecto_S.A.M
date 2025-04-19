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
            lblPrecioNeto = new Label();
            lblProveedor = new Label();
            lblCantidad = new Label();
            lblUbicacion = new Label();
            txtNombreP = new TextBox();
            txtNombreM = new TextBox();
            txtCodigoB = new TextBox();
            txtPrecioB = new TextBox();
            txtPrecioN = new TextBox();
            txtProveedor = new TextBox();
            txtCantidad = new TextBox();
            txtUbicacion = new TextBox();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnAgregar = new Button();
            dgTabla = new DataGridView();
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
            // lblPrecioNeto
            // 
            lblPrecioNeto.AutoSize = true;
            lblPrecioNeto.Location = new Point(67, 140);
            lblPrecioNeto.Name = "lblPrecioNeto";
            lblPrecioNeto.Size = new Size(67, 15);
            lblPrecioNeto.TabIndex = 4;
            lblPrecioNeto.Text = "Precio neto";
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(224, 140);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(61, 15);
            lblProveedor.TabIndex = 5;
            lblProveedor.Text = "Proveedor";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(370, 140);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(513, 140);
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
            // txtPrecioN
            // 
            txtPrecioN.Location = new Point(67, 158);
            txtPrecioN.Name = "txtPrecioN";
            txtPrecioN.Size = new Size(100, 23);
            txtPrecioN.TabIndex = 12;
            // 
            // txtProveedor
            // 
            txtProveedor.Location = new Point(224, 158);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(100, 23);
            txtProveedor.TabIndex = 13;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(370, 158);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 14;
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(513, 158);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(100, 23);
            txtUbicacion.TabIndex = 15;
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
            // 
            // dgTabla
            // 
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Location = new Point(79, 280);
            dgTabla.Name = "dgTabla";
            dgTabla.Size = new Size(524, 279);
            dgTabla.TabIndex = 16;
            // 
            // ucProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgTabla);
            Controls.Add(txtUbicacion);
            Controls.Add(txtCantidad);
            Controls.Add(txtProveedor);
            Controls.Add(txtPrecioN);
            Controls.Add(txtPrecioB);
            Controls.Add(txtCodigoB);
            Controls.Add(txtNombreM);
            Controls.Add(txtNombreP);
            Controls.Add(lblUbicacion);
            Controls.Add(lblCantidad);
            Controls.Add(lblProveedor);
            Controls.Add(lblPrecioNeto);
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
        private Label lblPrecioNeto;
        private Label lblProveedor;
        private Label lblCantidad;
        private Label lblUbicacion;
        private TextBox txtNombreP;
        private TextBox txtNombreM;
        private TextBox txtCodigoB;
        private TextBox txtPrecioB;
        private TextBox txtPrecioN;
        private TextBox txtProveedor;
        private TextBox txtCantidad;
        private TextBox txtUbicacion;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnAgregar;
        private DataGridView dgTabla;
    }
}
