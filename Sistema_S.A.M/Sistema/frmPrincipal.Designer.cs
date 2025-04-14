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
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnIngreso
            // 
            btnIngreso.BackColor = Color.FromArgb(0, 153, 41);
            btnIngreso.Location = new Point(285, 327);
            btnIngreso.Margin = new Padding(0);
            btnIngreso.Name = "btnIngreso";
            btnIngreso.Size = new Size(393, 29);
            btnIngreso.TabIndex = 5;
            btnIngreso.Text = "Ingresar";
            btnIngreso.TextAlign = ContentAlignment.BottomCenter;
            btnIngreso.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(238, 265);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(73, 197);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // lblTituloPrincipal
            // 
            lblTituloPrincipal.AutoSize = true;
            lblTituloPrincipal.Font = new Font("Rockwell", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloPrincipal.ForeColor = Color.FromArgb(51, 51, 51);
            lblTituloPrincipal.Location = new Point(238, 137);
            lblTituloPrincipal.Name = "lblTituloPrincipal";
            lblTituloPrincipal.Size = new Size(440, 105);
            lblTituloPrincipal.TabIndex = 3;
            lblTituloPrincipal.Text = "Un solo paso para estar dentro\r\nde un gran mundo de\r\nposibilidades";
            lblTituloPrincipal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(0, 153, 41);
            btnClose.Location = new Point(785, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 29);
            btnClose.TabIndex = 6;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(139, 195, 74);
            ClientSize = new Size(914, 600);
            Controls.Add(btnClose);
            Controls.Add(btnIngreso);
            Controls.Add(pictureBox1);
            Controls.Add(lblTituloPrincipal);
            Margin = new Padding(3, 4, 3, 4);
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
        private Button btnClose;
    }
}