namespace Sistema
{
    partial class ucVentasE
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
            cbBuscador = new ComboBox();
            dgLista = new DataGridView();
            ClaveProducto = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            PrecioNeto = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            btnEliminar = new Button();
            btnBorrarT = new Button();
            btnRealizarC = new Button();
            lblProducto = new Label();
            lblLista = new Label();
            lblTotal = new Label();
            txtTotal = new TextBox();
            pbGoofy = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgLista).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbGoofy).BeginInit();
            SuspendLayout();
            // 
            // cbBuscador
            // 
            cbBuscador.FormattingEnabled = true;
            cbBuscador.Location = new Point(188, 88);
            cbBuscador.Name = "cbBuscador";
            cbBuscador.Size = new Size(347, 23);
            cbBuscador.TabIndex = 0;
            cbBuscador.SelectedIndexChanged += cbBuscador_SelectedIndexChanged;
            cbBuscador.KeyDown += cbBuscador_KeyDown;
            // 
            // dgLista
            // 
            dgLista.AllowUserToAddRows = false;
            dgLista.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgLista.Columns.AddRange(new DataGridViewColumn[] { ClaveProducto, Producto, PrecioNeto, Cantidad, Total });
            dgLista.Location = new Point(188, 169);
            dgLista.Name = "dgLista";
            dgLista.RowHeadersVisible = false;
            dgLista.Size = new Size(347, 248);
            dgLista.TabIndex = 1;
            dgLista.CellClick += dgLista_CellClick;
            dgLista.CellEndEdit += dgLista_CellEndEdit;
            // 
            // ClaveProducto
            // 
            ClaveProducto.HeaderText = "ClaveProducto";
            ClaveProducto.Name = "ClaveProducto";
            ClaveProducto.ReadOnly = true;
            ClaveProducto.Visible = false;
            // 
            // Producto
            // 
            Producto.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            Producto.Width = 81;
            // 
            // PrecioNeto
            // 
            PrecioNeto.HeaderText = "Precio";
            PrecioNeto.Name = "PrecioNeto";
            PrecioNeto.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(596, 169);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBorrarT
            // 
            btnBorrarT.BackColor = Color.FromArgb(87, 65, 115);
            btnBorrarT.ForeColor = Color.White;
            btnBorrarT.Location = new Point(473, 498);
            btnBorrarT.Name = "btnBorrarT";
            btnBorrarT.Size = new Size(75, 23);
            btnBorrarT.TabIndex = 3;
            btnBorrarT.Text = "Borrar todo";
            btnBorrarT.UseVisualStyleBackColor = false;
            btnBorrarT.Click += btnBorrarT_Click;
            // 
            // btnRealizarC
            // 
            btnRealizarC.BackColor = Color.FromArgb(87, 65, 115);
            btnRealizarC.ForeColor = Color.White;
            btnRealizarC.Location = new Point(561, 498);
            btnRealizarC.Name = "btnRealizarC";
            btnRealizarC.Size = new Size(110, 23);
            btnRealizarC.TabIndex = 4;
            btnRealizarC.Text = "Finalizar compra";
            btnRealizarC.UseVisualStyleBackColor = false;
            btnRealizarC.Click += btnRealizarC_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(188, 70);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(129, 15);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Buscador de productos";
            // 
            // lblLista
            // 
            lblLista.AutoSize = true;
            lblLista.Location = new Point(188, 151);
            lblLista.Name = "lblLista";
            lblLista.Size = new Size(104, 15);
            lblLista.TabIndex = 6;
            lblLista.Text = "Lista de productos";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(188, 438);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 15);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            txtTotal.Enabled = false;
            txtTotal.Location = new Point(230, 435);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(305, 23);
            txtTotal.TabIndex = 8;
            // 
            // pbGoofy
            // 
            pbGoofy.Image = Properties.Resources.GoffyVenta;
            pbGoofy.Location = new Point(29, 498);
            pbGoofy.Name = "pbGoofy";
            pbGoofy.Size = new Size(100, 88);
            pbGoofy.TabIndex = 9;
            pbGoofy.TabStop = false;
            // 
            // ucVentasE
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pbGoofy);
            Controls.Add(txtTotal);
            Controls.Add(lblTotal);
            Controls.Add(lblLista);
            Controls.Add(lblProducto);
            Controls.Add(btnRealizarC);
            Controls.Add(btnBorrarT);
            Controls.Add(btnEliminar);
            Controls.Add(dgLista);
            Controls.Add(cbBuscador);
            Name = "ucVentasE";
            Size = new Size(780, 609);
            Load += ucVentasE_Load;
            ((System.ComponentModel.ISupportInitialize)dgLista).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbGoofy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbBuscador;
        private DataGridView dgLista;
        private Button btnEliminar;
        private Button btnBorrarT;
        private Button btnRealizarC;
        private Label lblProducto;
        private Label lblLista;
        private Label lblTotal;
        private TextBox txtTotal;
        private DataGridViewTextBoxColumn ClaveProducto;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn PrecioNeto;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Total;
        private PictureBox pbGoofy;
    }
}
