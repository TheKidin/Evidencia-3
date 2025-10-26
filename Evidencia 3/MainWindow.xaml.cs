using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Evidencia_3;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Evidencia_3
{
    public sealed partial class MainWindow : Window
    {
        private BibliotecaService _bibliotecaService;

        public MainWindow()
        {
            this.InitializeComponent();
            try
            {
                _bibliotecaService = new BibliotecaService();

                // Opcional: si quieres poblar datos desde aquí en lugar del servicio,
                // podrías llamar: _bibliotecaService.InicializarDatosEjemplo();
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text;
            string password = txtPassword.Password;

            if (_bibliotecaService.ValidarUsuario(usuario, password))
            {
                var bibliotecaWindow = new BibliotecaWindow(_bibliotecaService);
                bibliotecaWindow.Activate();
                this.Close();
            }
            else
            {
                await MostrarError("Usuario o contraseña incorrectos");
            }
        }

        private async System.Threading.Tasks.Task MostrarError(string mensaje)
        {
            var dialog = new ContentDialog
            {
                Title = "Error",
                Content = mensaje,
                PrimaryButtonText = "OK",
                XamlRoot = this.Content.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }
}