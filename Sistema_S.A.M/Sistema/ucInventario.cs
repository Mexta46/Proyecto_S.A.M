using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema
{
    public partial class ucInventario : UserControl
    {
        public ucInventario()
        {
            InitializeComponent();
        }

        private void ucInventario_Load(object sender, EventArgs e)
        {
            this.Resize += new EventHandler(ucInventario_Resize);
            central();
        }
        private void ucInventario_Resize(object sender, EventArgs e)
        {
            central();
        }
        public void central()
        {
            this.Height = this.Parent.Height;
            this.Width = this.Parent.Width;
            dgTabla.Width = this.Width / 2;
            dgTabla.Height = this.Height - ((this.Height / 8) + 30);
            dgTabla.Left = (this.Width / 2) - (dgTabla.Width / 2);
            dgTabla.Top = (this.Height / 8);
            cbBuscador.Width = this.Width / 3;
            cbBuscador.Left = (this.Width / 2) - (cbBuscador.Width / 2);
            cbBuscador.Top = (dgTabla.Top) - (cbBuscador.Height + (cbBuscador.Height / 2));
            lblBuscador.Left = (cbBuscador.Left + (cbBuscador.Width / 2)) - (lblBuscador.Width / 2);
            lblBuscador.Top = (cbBuscador.Top) - lblBuscador.Height;
        }
    }
}
