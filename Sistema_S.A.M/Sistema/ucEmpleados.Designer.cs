namespace Sistema
{
    partial class ucEmpleados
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
            Clave_empleado = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Ganancias = new DataGridViewTextBoxColumn();
            Perdidas = new DataGridViewTextBoxColumn();
            Contrasena = new DataGridViewTextBoxColumn();
            Numero = new DataGridViewTextBoxColumn();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            lblPrimerN = new Label();
            lblSegundoN = new Label();
            lblTercerN = new Label();
            lblApellidoP = new Label();
            lblApellidoM = new Label();
            lblContra = new Label();
            lblTelefono = new Label();
            txtPrimerNombre = new TextBox();
            txtSegundoNombre = new TextBox();
            txtTercerNombre = new TextBox();
            txtApellidoP = new TextBox();
            txtApellidoM = new TextBox();
            txtContra = new TextBox();
            txtNumeroT = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Columns.AddRange(new DataGridViewColumn[] { Clave_empleado, Nombre, Ganancias, Perdidas, Contrasena, Numero });
            dgTabla.Location = new Point(79, 248);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.Size = new Size(524, 279);
            dgTabla.TabIndex = 0;
            dgTabla.CellClick += dgTabla_CellClick;
            dgTabla.CellPainting += dgTabla_CellPainting;
            // 
            // Clave_empleado
            // 
            Clave_empleado.HeaderText = "Clave_empleado";
            Clave_empleado.Name = "Clave_empleado";
            Clave_empleado.ReadOnly = true;
            Clave_empleado.Visible = false;
            // 
            // Nombre
            // 
            Nombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Nombre.HeaderText = "Nombre completo";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 119;
            // 
            // Ganancias
            // 
            Ganancias.HeaderText = "Ganancias";
            Ganancias.Name = "Ganancias";
            Ganancias.ReadOnly = true;
            // 
            // Perdidas
            // 
            Perdidas.HeaderText = "Perdidas";
            Perdidas.Name = "Perdidas";
            Perdidas.ReadOnly = true;
            // 
            // Contrasena
            // 
            Contrasena.HeaderText = "Contraseña";
            Contrasena.Name = "Contrasena";
            Contrasena.ReadOnly = true;
            // 
            // Numero
            // 
            Numero.HeaderText = "Numero telefonico";
            Numero.Name = "Numero";
            Numero.ReadOnly = true;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(87, 65, 115);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(219, 191);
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
            btnEditar.Location = new Point(315, 191);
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
            btnEliminar.Location = new Point(418, 191);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblPrimerN
            // 
            lblPrimerN.AutoSize = true;
            lblPrimerN.Location = new Point(79, 47);
            lblPrimerN.Name = "lblPrimerN";
            lblPrimerN.Size = new Size(87, 15);
            lblPrimerN.TabIndex = 4;
            lblPrimerN.Text = "Primer nombre";
            // 
            // lblSegundoN
            // 
            lblSegundoN.AutoSize = true;
            lblSegundoN.Location = new Point(210, 47);
            lblSegundoN.Name = "lblSegundoN";
            lblSegundoN.Size = new Size(99, 15);
            lblSegundoN.TabIndex = 5;
            lblSegundoN.Text = "Segundo nombre";
            // 
            // lblTercerN
            // 
            lblTercerN.AutoSize = true;
            lblTercerN.Location = new Point(336, 47);
            lblTercerN.Name = "lblTercerN";
            lblTercerN.Size = new Size(84, 15);
            lblTercerN.TabIndex = 6;
            lblTercerN.Text = "Tercer nombre";
            // 
            // lblApellidoP
            // 
            lblApellidoP.AutoSize = true;
            lblApellidoP.Location = new Point(455, 47);
            lblApellidoP.Name = "lblApellidoP";
            lblApellidoP.Size = new Size(95, 15);
            lblApellidoP.TabIndex = 7;
            lblApellidoP.Text = "Apellido paterno";
            // 
            // lblApellidoM
            // 
            lblApellidoM.AutoSize = true;
            lblApellidoM.Location = new Point(79, 113);
            lblApellidoM.Name = "lblApellidoM";
            lblApellidoM.Size = new Size(99, 15);
            lblApellidoM.TabIndex = 8;
            lblApellidoM.Text = "Apellido materno";
            // 
            // lblContra
            // 
            lblContra.AutoSize = true;
            lblContra.Location = new Point(210, 113);
            lblContra.Name = "lblContra";
            lblContra.Size = new Size(67, 15);
            lblContra.TabIndex = 9;
            lblContra.Text = "Contraseña";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(336, 113);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(107, 15);
            lblTelefono.TabIndex = 10;
            lblTelefono.Text = "Numero telefonico";
            // 
            // txtPrimerNombre
            // 
            txtPrimerNombre.Location = new Point(79, 65);
            txtPrimerNombre.Name = "txtPrimerNombre";
            txtPrimerNombre.Size = new Size(100, 23);
            txtPrimerNombre.TabIndex = 11;
            // 
            // txtSegundoNombre
            // 
            txtSegundoNombre.Location = new Point(210, 65);
            txtSegundoNombre.Name = "txtSegundoNombre";
            txtSegundoNombre.Size = new Size(100, 23);
            txtSegundoNombre.TabIndex = 12;
            // 
            // txtTercerNombre
            // 
            txtTercerNombre.Location = new Point(336, 65);
            txtTercerNombre.Name = "txtTercerNombre";
            txtTercerNombre.Size = new Size(100, 23);
            txtTercerNombre.TabIndex = 13;
            // 
            // txtApellidoP
            // 
            txtApellidoP.Location = new Point(455, 65);
            txtApellidoP.Name = "txtApellidoP";
            txtApellidoP.Size = new Size(100, 23);
            txtApellidoP.TabIndex = 14;
            // 
            // txtApellidoM
            // 
            txtApellidoM.Location = new Point(79, 131);
            txtApellidoM.Name = "txtApellidoM";
            txtApellidoM.Size = new Size(100, 23);
            txtApellidoM.TabIndex = 15;
            // 
            // txtContra
            // 
            txtContra.Location = new Point(210, 131);
            txtContra.Name = "txtContra";
            txtContra.Size = new Size(100, 23);
            txtContra.TabIndex = 16;
            // 
            // txtNumeroT
            // 
            txtNumeroT.Location = new Point(336, 131);
            txtNumeroT.Name = "txtNumeroT";
            txtNumeroT.Size = new Size(100, 23);
            txtNumeroT.TabIndex = 17;
            txtNumeroT.KeyPress += txtNumeroT_KeyPress;
            // 
            // ucEmpleados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtNumeroT);
            Controls.Add(txtContra);
            Controls.Add(txtApellidoM);
            Controls.Add(txtApellidoP);
            Controls.Add(txtTercerNombre);
            Controls.Add(txtSegundoNombre);
            Controls.Add(txtPrimerNombre);
            Controls.Add(lblTelefono);
            Controls.Add(lblContra);
            Controls.Add(lblApellidoM);
            Controls.Add(lblApellidoP);
            Controls.Add(lblTercerN);
            Controls.Add(lblSegundoN);
            Controls.Add(lblPrimerN);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgTabla);
            Name = "ucEmpleados";
            Size = new Size(704, 580);
            Load += ucEmpleados_Load;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgTabla;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private Label lblPrimerN;
        private Label lblSegundoN;
        private Label lblTercerN;
        private Label lblApellidoP;
        private Label lblApellidoM;
        private Label lblContra;
        private Label lblTelefono;
        private TextBox txtPrimerNombre;
        private TextBox txtSegundoNombre;
        private TextBox txtTercerNombre;
        private TextBox txtApellidoP;
        private TextBox txtApellidoM;
        private TextBox txtContra;
        private TextBox txtNumeroT;
        private DataGridViewTextBoxColumn Clave_empleado;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Ganancias;
        private DataGridViewTextBoxColumn Perdidas;
        private DataGridViewTextBoxColumn Contrasena;
        private DataGridViewTextBoxColumn Numero;
    }
}
