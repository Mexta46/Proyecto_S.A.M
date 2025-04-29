namespace Sistema
{
    partial class ucProveedores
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
            txtCorreo = new TextBox();
            txtNumeroT = new TextBox();
            txtDireccion = new TextBox();
            txtNombre = new TextBox();
            lblCorreo = new Label();
            lblNumeroT = new Label();
            lblDireccion = new Label();
            lblNombre = new Label();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnAgregar = new Button();
            dgTabla = new DataGridView();
            Clave_proveedor = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Direccion = new DataGridViewTextBoxColumn();
            NumeroTelefonico = new DataGridViewTextBoxColumn();
            Correo_electronico = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(534, 64);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(100, 23);
            txtCorreo.TabIndex = 32;
            // 
            // txtNumeroT
            // 
            txtNumeroT.Location = new Point(415, 64);
            txtNumeroT.Name = "txtNumeroT";
            txtNumeroT.Size = new Size(100, 23);
            txtNumeroT.TabIndex = 31;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(289, 64);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(100, 23);
            txtDireccion.TabIndex = 30;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(158, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 29;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(534, 46);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(105, 15);
            lblCorreo.TabIndex = 25;
            lblCorreo.Text = "Correo electronico";
            // 
            // lblNumeroT
            // 
            lblNumeroT.AutoSize = true;
            lblNumeroT.Location = new Point(415, 46);
            lblNumeroT.Name = "lblNumeroT";
            lblNumeroT.Size = new Size(107, 15);
            lblNumeroT.TabIndex = 24;
            lblNumeroT.Text = "Numero telefonico";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(289, 46);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 23;
            lblDireccion.Text = "Direccion";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(158, 46);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 22;
            lblNombre.Text = "Nombre";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(497, 190);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 21;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(394, 190);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 20;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(87, 65, 115);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(298, 190);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 19;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Columns.AddRange(new DataGridViewColumn[] { Clave_proveedor, Nombre, Direccion, NumeroTelefonico, Correo_electronico });
            dgTabla.Location = new Point(158, 247);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.Size = new Size(524, 279);
            dgTabla.TabIndex = 18;
            dgTabla.CellClick += dgTabla_CellClick;
            // 
            // Clave_proveedor
            // 
            Clave_proveedor.HeaderText = "Clave_proveedor";
            Clave_proveedor.Name = "Clave_proveedor";
            Clave_proveedor.ReadOnly = true;
            Clave_proveedor.Visible = false;
            // 
            // Nombre
            // 
            Nombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Nombre.HeaderText = "Nombre proveedor";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 122;
            // 
            // Direccion
            // 
            Direccion.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Direccion.HeaderText = "Direccion";
            Direccion.Name = "Direccion";
            Direccion.ReadOnly = true;
            Direccion.Width = 82;
            // 
            // NumeroTelefonico
            // 
            NumeroTelefonico.HeaderText = "Numero telefonico";
            NumeroTelefonico.Name = "NumeroTelefonico";
            NumeroTelefonico.ReadOnly = true;
            // 
            // Correo_electronico
            // 
            Correo_electronico.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Correo_electronico.HeaderText = "Correo electronico";
            Correo_electronico.Name = "Correo_electronico";
            Correo_electronico.ReadOnly = true;
            Correo_electronico.Width = 119;
            // 
            // ucProveedores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtCorreo);
            Controls.Add(txtNumeroT);
            Controls.Add(txtDireccion);
            Controls.Add(txtNombre);
            Controls.Add(lblCorreo);
            Controls.Add(lblNumeroT);
            Controls.Add(lblDireccion);
            Controls.Add(lblNombre);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgTabla);
            Name = "ucProveedores";
            Size = new Size(848, 618);
            Load += ucProveedores_Load;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCorreo;
        private TextBox txtNumeroT;
        private TextBox txtDireccion;
        private TextBox txtNombre;
        private Label lblCorreo;
        private Label lblNumeroT;
        private Label lblDireccion;
        private Label lblNombre;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnAgregar;
        private DataGridView dgTabla;
        private DataGridViewTextBoxColumn Clave_proveedor;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Direccion;
        private DataGridViewTextBoxColumn NumeroTelefonico;
        private DataGridViewTextBoxColumn Correo_electronico;
    }
}
