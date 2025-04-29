namespace Sistema
{
    partial class ucRegistroDevoluciones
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
            dgTabla = new DataGridView();
            ClaveDevoluciones = new DataGridViewTextBoxColumn();
            ClaveProducto = new DataGridViewTextBoxColumn();
            ClaveVenta = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            lblProducto = new Label();
            lblVenta = new Label();
            lblCantidad = new Label();
            lblTotal = new Label();
            cbProducto = new ComboBox();
            cbVenta = new ComboBox();
            txtCantidad = new TextBox();
            txtTotal = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.BackgroundColor = Color.FromArgb(224, 224, 224);
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Columns.AddRange(new DataGridViewColumn[] { ClaveDevoluciones, ClaveProducto, ClaveVenta, Producto, Cantidad, Total });
            dgTabla.Location = new Point(170, 208);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.Size = new Size(322, 265);
            dgTabla.TabIndex = 0;
            dgTabla.CellClick += dgTabla_CellClick;
            // 
            // ClaveDevoluciones
            // 
            ClaveDevoluciones.HeaderText = "ClaveDevoluciones";
            ClaveDevoluciones.Name = "ClaveDevoluciones";
            ClaveDevoluciones.ReadOnly = true;
            ClaveDevoluciones.Visible = false;
            // 
            // ClaveProducto
            // 
            ClaveProducto.HeaderText = "ClaveProducto";
            ClaveProducto.Name = "ClaveProducto";
            ClaveProducto.ReadOnly = true;
            ClaveProducto.Visible = false;
            // 
            // ClaveVenta
            // 
            ClaveVenta.HeaderText = "Venta";
            ClaveVenta.Name = "ClaveVenta";
            ClaveVenta.ReadOnly = true;
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(87, 65, 115);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(215, 130);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(293, 130);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(374, 130);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(37, 35);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(56, 15);
            lblProducto.TabIndex = 4;
            lblProducto.Text = "Producto";
            // 
            // lblVenta
            // 
            lblVenta.AutoSize = true;
            lblVenta.Location = new Point(227, 35);
            lblVenta.Name = "lblVenta";
            lblVenta.Size = new Size(36, 15);
            lblVenta.TabIndex = 5;
            lblVenta.Text = "Venta";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(416, 35);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(575, 35);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(33, 15);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total";
            // 
            // cbProducto
            // 
            cbProducto.FormattingEnabled = true;
            cbProducto.Location = new Point(37, 71);
            cbProducto.Name = "cbProducto";
            cbProducto.Size = new Size(159, 23);
            cbProducto.TabIndex = 7;
            cbProducto.SelectedIndexChanged += cbProducto_SelectedIndexChanged;
            // 
            // cbVenta
            // 
            cbVenta.FormattingEnabled = true;
            cbVenta.Location = new Point(227, 71);
            cbVenta.Name = "cbVenta";
            cbVenta.Size = new Size(161, 23);
            cbVenta.TabIndex = 8;
            cbVenta.SelectedIndexChanged += cbVenta_SelectedIndexChanged;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(416, 71);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(135, 23);
            txtCantidad.TabIndex = 9;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(575, 71);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(122, 23);
            txtTotal.TabIndex = 10;
            // 
            // ucRegistroDevoluciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtTotal);
            Controls.Add(txtCantidad);
            Controls.Add(cbVenta);
            Controls.Add(cbProducto);
            Controls.Add(lblTotal);
            Controls.Add(lblCantidad);
            Controls.Add(lblVenta);
            Controls.Add(lblProducto);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgTabla);
            Name = "ucRegistroDevoluciones";
            Size = new Size(716, 533);
            Load += ucRegistroDevoluciones_Load;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgTabla;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private Label lblProducto;
        private Label lblVenta;
        private Label lblCantidad;
        private Label lblTotal;
        private ComboBox cbProducto;
        private ComboBox cbVenta;
        private TextBox txtCantidad;
        private TextBox txtTotal;
        private DataGridViewTextBoxColumn ClaveDevoluciones;
        private DataGridViewTextBoxColumn ClaveProducto;
        private DataGridViewTextBoxColumn ClaveVenta;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Total;
    }
}
