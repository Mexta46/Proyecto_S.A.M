namespace Sistema
{
    partial class frmMenuEmpleado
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
            panelSuperior = new Panel();
            lblNavegador = new Label();
            btnMinimizar = new Button();
            btnClose = new Button();
            panelPrincipal = new Panel();
            pbGoofy = new PictureBox();
            panelOpciones = new Panel();
            btnImpresiones = new Button();
            btnVentas = new Button();
            btnInventario = new Button();
            btnSalida = new Button();
            panelSuperior.SuspendLayout();
            panelPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGoofy).BeginInit();
            panelOpciones.SuspendLayout();
            SuspendLayout();
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.FromArgb(0, 153, 41);
            panelSuperior.Controls.Add(lblNavegador);
            panelSuperior.Controls.Add(btnMinimizar);
            panelSuperior.Controls.Add(btnClose);
            panelSuperior.Location = new Point(-1, 1);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(868, 39);
            panelSuperior.TabIndex = 5;
            // 
            // lblNavegador
            // 
            lblNavegador.AutoSize = true;
            lblNavegador.ForeColor = Color.White;
            lblNavegador.Location = new Point(12, 9);
            lblNavegador.Name = "lblNavegador";
            lblNavegador.Size = new Size(38, 15);
            lblNavegador.TabIndex = 10;
            lblNavegador.Text = "label1";
            // 
            // btnMinimizar
            // 
            btnMinimizar.BackColor = Color.FromArgb(95, 110, 99);
            btnMinimizar.ForeColor = SystemColors.HighlightText;
            btnMinimizar.Location = new Point(785, 2);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(37, 22);
            btnMinimizar.TabIndex = 9;
            btnMinimizar.Text = "-";
            btnMinimizar.UseVisualStyleBackColor = false;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(95, 110, 99);
            btnClose.ForeColor = SystemColors.HighlightText;
            btnClose.Location = new Point(828, 2);
            btnClose.Margin = new Padding(3, 2, 3, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(37, 22);
            btnClose.TabIndex = 8;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panelPrincipal
            // 
            panelPrincipal.BackColor = Color.White;
            panelPrincipal.Controls.Add(pbGoofy);
            panelPrincipal.Location = new Point(199, 40);
            panelPrincipal.Name = "panelPrincipal";
            panelPrincipal.Size = new Size(668, 562);
            panelPrincipal.TabIndex = 4;
            // 
            // pbGoofy
            // 
            pbGoofy.Image = Properties.Resources.ImagenGofy1;
            pbGoofy.Location = new Point(517, 444);
            pbGoofy.Name = "pbGoofy";
            pbGoofy.Size = new Size(151, 118);
            pbGoofy.TabIndex = 0;
            pbGoofy.TabStop = false;
            // 
            // panelOpciones
            // 
            panelOpciones.BackColor = Color.FromArgb(95, 110, 99);
            panelOpciones.Controls.Add(btnSalida);
            panelOpciones.Controls.Add(btnImpresiones);
            panelOpciones.Controls.Add(btnVentas);
            panelOpciones.Controls.Add(btnInventario);
            panelOpciones.Location = new Point(-1, 40);
            panelOpciones.Name = "panelOpciones";
            panelOpciones.Size = new Size(200, 562);
            panelOpciones.TabIndex = 3;
            // 
            // btnImpresiones
            // 
            btnImpresiones.BackColor = Color.FromArgb(132, 116, 152);
            btnImpresiones.ForeColor = Color.White;
            btnImpresiones.Location = new Point(59, 161);
            btnImpresiones.Name = "btnImpresiones";
            btnImpresiones.Size = new Size(75, 27);
            btnImpresiones.TabIndex = 7;
            btnImpresiones.Text = "Impresiones";
            btnImpresiones.UseVisualStyleBackColor = false;
            btnImpresiones.Click += btnImpresiones_Click;
            // 
            // btnVentas
            // 
            btnVentas.BackColor = Color.FromArgb(132, 116, 152);
            btnVentas.ForeColor = Color.White;
            btnVentas.Location = new Point(59, 35);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(75, 23);
            btnVentas.TabIndex = 6;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnInventario
            // 
            btnInventario.BackColor = Color.FromArgb(132, 116, 152);
            btnInventario.ForeColor = Color.White;
            btnInventario.Location = new Point(59, 97);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(75, 27);
            btnInventario.TabIndex = 1;
            btnInventario.Text = "Inventario";
            btnInventario.UseVisualStyleBackColor = false;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnSalida
            // 
            btnSalida.BackColor = Color.FromArgb(132, 116, 152);
            btnSalida.ForeColor = Color.White;
            btnSalida.Location = new Point(59, 226);
            btnSalida.Name = "btnSalida";
            btnSalida.Size = new Size(75, 23);
            btnSalida.TabIndex = 8;
            btnSalida.Text = "Salir";
            btnSalida.UseVisualStyleBackColor = false;
            btnSalida.Click += btnSalida_Click;
            // 
            // frmMenuEmpleado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 602);
            Controls.Add(panelSuperior);
            Controls.Add(panelPrincipal);
            Controls.Add(panelOpciones);
            Name = "frmMenuEmpleado";
            Text = "frmMenuEmpleado";
            Load += frmMenuEmpleado_Load;
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            panelPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbGoofy).EndInit();
            panelOpciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSuperior;
        private Label lblNavegador;
        private Button btnMinimizar;
        private Button btnClose;
        private Panel panelPrincipal;
        private PictureBox pbGoofy;
        private Panel panelOpciones;
        private Button btnVentas;
        private Button btnInventario;
        private Button btnImpresiones;
        private Button btnSalida;
    }
}