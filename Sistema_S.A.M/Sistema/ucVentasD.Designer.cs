namespace Sistema
{
    partial class ucVentasD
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
            btnEliminar = new Button();
            lblBuscador = new Label();
            btnEditar = new Button();
            dgTabla = new DataGridView();
            txtBuscador = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.Enabled = false;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(557, 171);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 0;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Visible = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblBuscador
            // 
            lblBuscador.AutoSize = true;
            lblBuscador.Location = new Point(306, 77);
            lblBuscador.Name = "lblBuscador";
            lblBuscador.Size = new Size(56, 15);
            lblBuscador.TabIndex = 1;
            lblBuscador.Text = "Buscador";
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(476, 171);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // dgTabla
            // 
            dgTabla.AllowUserToAddRows = false;
            dgTabla.BorderStyle = BorderStyle.None;
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Location = new Point(306, 229);
            dgTabla.Name = "dgTabla";
            dgTabla.ReadOnly = true;
            dgTabla.RowHeadersVisible = false;
            dgTabla.Size = new Size(407, 378);
            dgTabla.TabIndex = 3;
            dgTabla.CellClick += dgTabla_CellClick;
            // 
            // txtBuscador
            // 
            txtBuscador.Location = new Point(306, 95);
            txtBuscador.Name = "txtBuscador";
            txtBuscador.Size = new Size(407, 23);
            txtBuscador.TabIndex = 4;
            txtBuscador.TextChanged += txtBuscador_TextChanged;
            // 
            // ucVentasD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtBuscador);
            Controls.Add(dgTabla);
            Controls.Add(btnEditar);
            Controls.Add(lblBuscador);
            Controls.Add(btnEliminar);
            Name = "ucVentasD";
            Size = new Size(938, 679);
            Load += ucVentasD_Load;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEliminar;
        private Label lblBuscador;
        private Button btnEditar;
        private DataGridView dgTabla;
        private TextBox txtBuscador;
    }
}
