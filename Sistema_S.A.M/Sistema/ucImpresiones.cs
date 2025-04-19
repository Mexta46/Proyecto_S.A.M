using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace Sistema
{
    public partial class ucImpresiones : UserControl
    {
        private WebView2 webView;

        public ucImpresiones()
        {
            InitializeComponent();

            webView = new WebView2
            {
                Dock = DockStyle.Fill
            };

            this.Controls.Add(webView);

            webView.Source = new Uri("https://web.whatsapp.com/");
        }
    }
}
