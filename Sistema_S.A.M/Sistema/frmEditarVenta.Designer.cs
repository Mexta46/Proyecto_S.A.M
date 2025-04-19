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
            btnGuardar = new Button();
            btnCancelar = new Button();
            dgTabla = new DataGridView();
            btnEliminar = new Button();
            btnEditar = new Button();
            lblProducto = new Label();
            lblCantidad = new Label();
            cbProducto = new ComboBox();
            txtCantidad = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgTabla).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(87, 65, 115);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(58, 490);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(87, 65, 115);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(328, 490);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dgTabla
            // 
            dgTabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTabla.Location = new Point(114, 203);
            dgTabla.Name = "dgTabla";
            dgTabla.Size = new Size(240, 225);
            dgTabla.TabIndex = 2;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(87, 65, 115);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(238, 159);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(87, 65, 115);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(138, 159);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(95, 27);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(56, 15);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(328, 27);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad";
            // 
            // cbProducto
            // 
            cbProducto.FormattingEnabled = true;
            cbProducto.Location = new Point(95, 60);
            cbProducto.Name = "cbProducto";
            cbProducto.Size = new Size(189, 23);
            cbProducto.TabIndex = 7;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(328, 60);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 8;
            // 
            // frmEditarVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 558);
            Controls.Add(txtCantidad);
            Controls.Add(cbProducto);
            Controls.Add(lblCantidad);
            Controls.Add(lblProducto);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(dgTabla);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Name = "frmEditarVenta";
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmEditarVenta";
            Load += frmEditarVenta_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgTabla).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnCancelar;
        private DataGridView dgTabla;
        private Button btnEliminar;
        private Button btnEditar;
        private Label lblProducto;
        private Label lblCantidad;
        private ComboBox cbProducto;
        private TextBox txtCantidad;
    }
}