namespace Sistema
{
    partial class frmLogin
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
            panelControles = new Panel();
            pbContrasena = new PictureBox();
            pbUsuario = new PictureBox();
            btnEntrar = new Button();
            txtContrasena = new TextBox();
            txtUsuario = new TextBox();
            pbImagenPrincipal = new PictureBox();
            lblTitulo = new Label();
            panelOpciones = new Panel();
            btnMinimizar = new Button();
            btnClose = new Button();
            panelControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbContrasena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbUsuario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbImagenPrincipal).BeginInit();
            panelOpciones.SuspendLayout();
            SuspendLayout();
            // 
            // panelControles
            // 
            panelControles.BackColor = Color.White;
            panelControles.Controls.Add(pbContrasena);
            panelControles.Controls.Add(pbUsuario);
            panelControles.Controls.Add(btnEntrar);
            panelControles.Controls.Add(txtContrasena);
            panelControles.Controls.Add(txtUsuario);
            panelControles.Location = new Point(239, 267);
            panelControles.Name = "panelControles";
            panelControles.Size = new Size(393, 336);
            panelControles.TabIndex = 0;
            // 
            // pbContrasena
            // 
            pbContrasena.Image = Properties.Resources.Contraseña;
            pbContrasena.Location = new Point(70, 144);
            pbContrasena.Name = "pbContrasena";
            pbContrasena.Size = new Size(57, 57);
            pbContrasena.TabIndex = 4;
            pbContrasena.TabStop = false;
            // 
            // pbUsuario
            // 
            pbUsuario.Image = Properties.Resources.Usuario;
            pbUsuario.Location = new Point(70, 38);
            pbUsuario.Name = "pbUsuario";
            pbUsuario.Size = new Size(57, 57);
            pbUsuario.TabIndex = 3;
            pbUsuario.TabStop = false;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(95, 110, 99);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(167, 242);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(75, 23);
            btnEntrar.TabIndex = 2;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(133, 161);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.PlaceholderText = "Contraseña";
            txtContrasena.Size = new Size(169, 23);
            txtContrasena.TabIndex = 1;
            txtContrasena.KeyDown += txtContrasena_KeyDown;
            // 
            // txtUsuario
            // 
            txtUsuario.Cursor = Cursors.IBeam;
            txtUsuario.Location = new Point(133, 60);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Usuario";
            txtUsuario.Size = new Size(169, 23);
            txtUsuario.TabIndex = 0;
            // 
            // pbImagenPrincipal
            // 
            pbImagenPrincipal.Image = Properties.Resources.InicioSesion;
            pbImagenPrincipal.Location = new Point(382, 88);
            pbImagenPrincipal.Name = "pbImagenPrincipal";
            pbImagenPrincipal.Size = new Size(134, 134);
            pbImagenPrincipal.TabIndex = 2;
            pbImagenPrincipal.TabStop = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Tw Cen MT", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(407, 53);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(118, 22);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Inicio de sesión";
            // 
            // panelOpciones
            // 
            panelOpciones.Controls.Add(btnMinimizar);
            panelOpciones.Controls.Add(btnClose);
            panelOpciones.Location = new Point(1, 1);
            panelOpciones.Name = "panelOpciones";
            panelOpciones.Size = new Size(799, 44);
            panelOpciones.TabIndex = 8;
            // 
            // btnMinimizar
            // 
            btnMinimizar.BackColor = Color.FromArgb(95, 110, 99);
            btnMinimizar.ForeColor = SystemColors.HighlightText;
            btnMinimizar.Location = new Point(719, 2);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(37, 22);
            btnMinimizar.TabIndex = 7;
            btnMinimizar.Text = "-";
            btnMinimizar.UseVisualStyleBackColor = false;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(95, 110, 99);
            btnClose.ForeColor = SystemColors.HighlightText;
            btnClose.Location = new Point(762, 2);
            btnClose.Margin = new Padding(3, 2, 3, 2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(37, 22);
            btnClose.TabIndex = 6;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 153, 41);
            ClientSize = new Size(800, 632);
            Controls.Add(panelOpciones);
            Controls.Add(lblTitulo);
            Controls.Add(pbImagenPrincipal);
            Controls.Add(panelControles);
            Name = "frmLogin";
            Text = "frmLogin";
            Load += frmLogin_Load;
            panelControles.ResumeLayout(false);
            panelControles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbContrasena).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbUsuario).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbImagenPrincipal).EndInit();
            panelOpciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelControles;
        private TextBox txtContrasena;
        private TextBox txtUsuario;
        private PictureBox pbImagenPrincipal;
        private Label lblTitulo;
        private Panel panelOpciones;
        private Button btnMinimizar;
        private Button btnClose;
        private Button btnEntrar;
        private PictureBox pbContrasena;
        private PictureBox pbUsuario;
    }
}