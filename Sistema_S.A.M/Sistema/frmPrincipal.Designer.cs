namespace Sistema
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            btnIngreso = new Button();
            ptbImagen = new PictureBox();
            lblTituloPrincipal = new Label();
            btnClose = new Button();
            panel1 = new Panel();
            btnMinimizar = new Button();
            lblNombreEmpresa = new Label();
            ((System.ComponentModel.ISupportInitialize)ptbImagen).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnIngreso
            // 
            btnIngreso.BackColor = Color.FromArgb(245, 163, 51);
            btnIngreso.ForeColor = SystemColors.HighlightText;
            btnIngreso.Location = new Point(243, 289);
            btnIngreso.Margin = new Padding(0);
            btnIngreso.Name = "btnIngreso";
            btnIngreso.Size = new Size(344, 22);
            btnIngreso.TabIndex = 5;
            btnIngreso.Text = "Ingresar";
            btnIngreso.TextAlign = ContentAlignment.BottomCenter;
            btnIngreso.UseVisualStyleBackColor = false;
            btnIngreso.Click += btnIngreso_Click;
            // 
            // ptbImagen
            // 
            ptbImagen.Image = (Image)resources.GetObject("ptbImagen.Image");
            ptbImagen.Location = new Point(194, 235);
            ptbImagen.Margin = new Padding(3, 2, 3, 2);
            ptbImagen.Name = "ptbImagen";
            ptbImagen.Size = new Size(68, 196);
            ptbImagen.TabIndex = 4;
            ptbImagen.TabStop = false;
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Rockwell", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.White;
            lblTituloPrincipal.Location = new Point(202, 147);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(351, 81);
            lblTituloPrincipal.TabIndex = 3;
            lblTituloPrincipal.Text = "Un solo paso para estar dentro\r\nde un gran mundo de\r\nposibilidades";
            lblTituloPrincipal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(245, 163, 51);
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
            // panel1
            // 
            panel1.Controls.Add(btnMinimizar);
            panel1.Controls.Add(btnClose);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(799, 44);
            panel1.TabIndex = 7;
            // 
            // btnMinimizar
            // 
            btnMinimizar.BackColor = Color.FromArgb(245, 163, 51);
            btnMinimizar.ForeColor = SystemColors.HighlightText;
            btnMinimizar.Location = new Point(719, 2);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(37, 22);
            btnMinimizar.TabIndex = 7;
            btnMinimizar.Text = "-";
            btnMinimizar.UseVisualStyleBackColor = false;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // lblNombreEmpresa
            // 
            lblNombreEmpresa.AutoSize = true;
            lblNombreEmpresa.Font = new Font("MV Boli", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombreEmpresa.ForeColor = Color.White;
            lblNombreEmpresa.Location = new Point(202, 72);
            lblNombreEmpresa.Name = "lblNombreEmpresa";
            lblNombreEmpresa.Size = new Size(94, 17);
            lblNombreEmpresa.TabIndex = 8;
            lblNombreEmpresa.Text = "Papeleria Trivis";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 153, 41);
            ClientSize = new Size(800, 450);
            Controls.Add(lblNombreEmpresa);
            Controls.Add(panel1);
            Controls.Add(btnIngreso);
            Controls.Add(ptbImagen);
            Controls.Add(lblTituloPrincipal);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)ptbImagen).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIngreso;
        private PictureBox ptbImagen;
        private Label lblTituloPrincipal;
        private Button btnClose;
        private Panel panel1;
        private Button btnMinimizar;
        private Label lblNombreEmpresa;
    }
}