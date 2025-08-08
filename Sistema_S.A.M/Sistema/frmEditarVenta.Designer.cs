namespace Sistema
{
    partial class frmEditarVenta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgTabla = new DataGridView();
            Clave = new DataGridViewTextBoxColumn();
            ClaveProducto = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Marca = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            btnEliminar = new Button();
            btnEditar = new Button();
            lblProducto = new Label();
            lblCantidad = new Label();
            cbProducto = new ComboBox();
            txtCantidad = new TextBox();
            btnAceptar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.BorderStyle = BorderStyle.None;
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Columns.AddRange(new DataGridViewColumn[] { Clave, ClaveProducto, Producto, Marca, Cantidad, Total });
            dgTabla.Location = new Point(29, 277);
            dgTabla.Margin = new Padding(3, 4, 3, 4);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.RowHeadersWidth = 51;
            dgTabla.Size = new Size(508, 300);
            dgTabla.TabIndex = 2;
            dgTabla.CellClick += dgTabla_CellClick;
            // 
            // Clave
            // 
            Clave.HeaderText = "Clave";
            Clave.MinimumWidth = 6;
            Clave.Name = "Clave";
            Clave.ReadOnly = true;
            Clave.Visible = false;
            Clave.Width = 125;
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
            // Producto
            // 
            Producto.HeaderText = "Producto";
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
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            Cantidad.Width = 125;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 6;
            Total.Name = "Total";
            Total.ReadOnly = true;
            Total.Width = 125;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(272, 212);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(86, 31);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(158, 212);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(86, 31);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(109, 36);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(69, 20);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(375, 36);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(69, 20);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // cbProducto
            // 
            cbProducto.Enabled = false;
            cbProducto.FormattingEnabled = true;
            cbProducto.Location = new Point(109, 80);
            cbProducto.Margin = new Padding(3, 4, 3, 4);
            cbProducto.Name = "cbProducto";
            cbProducto.Size = new Size(215, 28);
            cbProducto.TabIndex = 7;
            cbProducto.SelectedIndexChanged += cbProducto_SelectedIndexChanged;
            cbProducto.TextChanged += cbProducto_TextChanged;
            // 
            // txtCantidad
            // 
            txtCantidad.Enabled = false;
            txtCantidad.Location = new Point(375, 80);
            txtCantidad.Margin = new Padding(3, 4, 3, 4);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(114, 27);
            txtCantidad.TabIndex = 8;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(87, 65, 115);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(375, 653);
            btnAceptar.Margin = new Padding(3, 4, 3, 4);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(86, 31);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnCancelar_Click;
            // 
            // frmEditarVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 744);
            Controls.Add(txtCantidad);
            Controls.Add(cbProducto);
            Controls.Add(lblCantidad);
            Controls.Add(lblProducto);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(dgTabla);
            Controls.Add(btnAceptar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmEditarVenta";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmEditarVenta";
            Load += frmEditarVenta_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgTabla;
        private Button btnEliminar;
        private Button btnEditar;
        private Label lblProducto;
        private Label lblCantidad;
        private ComboBox cbProducto;
        private TextBox txtCantidad;
        private DataGridViewTextBoxColumn Clave;
        private DataGridViewTextBoxColumn ClaveProducto;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Marca;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Total;
        private Button btnAceptar;
    }
}