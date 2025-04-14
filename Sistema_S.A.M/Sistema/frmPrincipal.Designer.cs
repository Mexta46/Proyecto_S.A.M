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
            pictureBox1 = new PictureBox();
            lblTituloPrincipal = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnIngreso
            // 
            btnIngreso.BackColor = Color.FromArgb(0, 153, 41);
            btnIngreso.Location = new Point(249, 245);
            btnIngreso.Margin = new Padding(0);
            btnIngreso.Name = "btnIngreso";
            btnIngreso.Size = new Size(344, 22);
            btnIngreso.TabIndex = 5;
            btnIngreso.Text = "Ingresar";
            btnIngreso.TextAlign = ContentAlignment.BottomCenter;
            btnIngreso.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(208, 199);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 148);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Rockwell", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.FromArgb(51, 51, 51);
            lblTituloPrincipal.Location = new Point(208, 103);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(351, 81);
            lblTituloPrincipal.TabIndex = 3;
            lblTituloPrincipal.Text = "Un solo paso para estar dentro\r\nde un gran mundo de\r\nposibilidades";
            lblTituloPrincipal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(139, 195, 74);
            ClientSize = new Size(800, 450);
            Controls.Add(btnIngreso);
            Controls.Add(pictureBox1);
            Controls.Add(lblTituloPrincipal);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIngreso;
        private PictureBox pictureBox1;
        private Label lblTituloPrincipal;
    }
}