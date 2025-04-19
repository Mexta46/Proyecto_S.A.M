using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Sistema
{
    public partial class ucCamaras : UserControl
    {
        private WebView2 webView;

        public ucCamaras()
        {
            InitializeComponent();
            InicializarNavegador();
        }

        private async void InicializarNavegador()
        {
            webView = new WebView2
            {
                Dock = DockStyle.Fill
            };

            this.Controls.Add(webView);

            await webView.EnsureCoreWebView2Async();

            // Ignorar certificados no seguros
            webView.CoreWebView2.ServerCertificateErrorDetected += (s, e) =>
            {
                e.Action = CoreWebView2ServerCertificateErrorAction.AlwaysAllow;
            };

            webView.NavigationCompleted += WebView_NavigationCompleted;

            webView.Source = new Uri("https://192.168.1.80:5255/Surveillance/#/");
        }

        private async void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            try
            {
                string script = @"
                    (function() {
                        const delay = ms => new Promise(res => setTimeout(res, ms));

                        async function login() {
                            // Esperar a que el campo de usuario aparezca
                            let userInput = null;
                            for (let i = 0; i < 10; i++) {
                                userInput = document.querySelector('input[type=text]');
                                if (userInput) break;
                                await delay(500);
                            }
                            if (!userInput) return;

                            userInput.value = 'Mxgt';
                            userInput.dispatchEvent(new Event('input', { bubbles: true }));

                            // Click en botón flecha
                            let nextBtn = document.querySelector('button');
                            if (nextBtn) nextBtn.click();

                            // Esperar al campo de contraseña
                            let passInput = null;
                            for (let i = 0; i < 10; i++) {
                                passInput = document.querySelector('input[type=password]');
                                if (passInput) break;
                                await delay(500);
                            }
                            if (!passInput) return;

                            passInput.value = 'Mis3cret@456?';
                            passInput.dispatchEvent(new Event('input', { bubbles: true }));

                            // Click en botón final
                            let loginBtn = document.querySelector('button');
                            if (loginBtn) loginBtn.click();
                        }

                        login();
                    })();
                ";

                await webView.ExecuteScriptAsync(script);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar login automático: " + ex.Message);
            }
        }

        // Método para cerrar la conexión y liberar recursos
        public void DisposeBrowser()
        {
            if (webView != null)
            {
                webView.Dispose();
                this.Controls.Remove(webView);
                webView = null;
            }
        }
    }
}
