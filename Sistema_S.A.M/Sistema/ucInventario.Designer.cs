namespace Sistema
{
    partial class ucInventario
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
            lblBuscador = new Label();
            cbBuscador = new ComboBox();
            dgTabla = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // lblBuscador
            // 
            lblBuscador.AutoSize = true;
            lblBuscador.Location = new Point(252, 52);
            lblBuscador.Name = "lblBuscador";
            lblBuscador.Size = new Size(56, 15);
            lblBuscador.TabIndex = 0;
            lblBuscador.Text = "Buscador";
            // 
            // cbBuscador
            // 
            cbBuscador.FormattingEnabled = true;
            cbBuscador.Location = new Point(208, 114);
            cbBuscador.Name = "cbBuscador";
            cbBuscador.Size = new Size(121, 23);
            cbBuscador.TabIndex = 1;
            // 
            // dgTabla
            // 
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Location = new Point(151, 196);
            dgTabla.Name = "dgTabla";
            dgTabla.Size = new Size(240, 150);
            dgTabla.TabIndex = 2;
            // 
            // ucInventario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgTabla);
            Controls.Add(cbBuscador);
            Controls.Add(lblBuscador);
            Name = "ucInventario";
            Size = new Size(628, 608);
            Load += ucInventario_Load;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscador;
        private ComboBox cbBuscador;
        private DataGridView dgTabla;
    }
}
