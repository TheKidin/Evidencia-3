using Evidencia_3;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Evidencia_3
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class TicketWindow : Window
    {
        private List<CarritoItem> _carrito;
        private decimal _total;
        private string _numeroTicket;

        public TicketWindow(List<CarritoItem> carrito, decimal total)
        {
            this.InitializeComponent();
            _carrito = carrito;
            _total = total;
            _numeroTicket = GenerarNumeroTicket();

            GenerarTicket();
        }

        private string GenerarNumeroTicket()
        {
            return $"TKT-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        }

        private void GenerarTicket()
        {
            // Limpiar contenido previo
            TicketContent.Children.Clear();

            // Información de la biblioteca
            AgregarLineaTicket("BIBLIOTECA VIRTUAL", true, true, 16);
            AgregarLineaTicket("Av. Principal #123", false, false, 12);
            AgregarLineaTicket("Tel: (555) 123-4567", false, false, 12);
            AgregarLineaTicket("biblioteca@email.com", false, false, 12);
            AgregarLineaSeparadora();

            // Información del ticket
            AgregarLineaTicket($"Ticket: {_numeroTicket}", false, false, 12);
            AgregarLineaTicket($"Fecha: {DateTime.Now:dd/MM/yyyy}", false, false, 12);
            AgregarLineaTicket($"Hora: {DateTime.Now:HH:mm:ss}", false, false, 12);
            AgregarLineaSeparadora();

            // Encabezados de productos
            var gridHeader = new Grid();
            gridHeader.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
            gridHeader.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });
            gridHeader.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });

            AgregarTextoGrid(gridHeader, "Producto", 0, 0, true);
            AgregarTextoGrid(gridHeader, "Cant", 1, 0, true);
            AgregarTextoGrid(gridHeader, "Subtotal", 2, 0, true);

            TicketContent.Children.Add(gridHeader);
            AgregarLineaSeparadora();

            // Detalles de productos
            foreach (var item in _carrito)
            {
                var gridItem = new Grid();
                gridItem.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
                gridItem.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });
                gridItem.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });

                // Título del libro (puede ser multilínea)
                var tituloText = new TextBlock
                {
                    Text = item.Libro.Titulo,
                    FontSize = 12,
                    TextWrapping = Microsoft.UI.Xaml.TextWrapping.WrapWholeWords,
                    Margin = new Thickness(0, 2, 5, 2)
                };
                Grid.SetColumn(tituloText, 0);
                gridItem.Children.Add(tituloText);

                // Cantidad
                var cantidadText = new TextBlock
                {
                    Text = item.Cantidad.ToString(),
                    FontSize = 12,
                    Margin = new Thickness(5, 2, 5, 2)
                };
                Grid.SetColumn(cantidadText, 1);
                gridItem.Children.Add(cantidadText);

                // Subtotal
                var subtotalText = new TextBlock
                {
                    Text = item.Subtotal.ToString("C"),
                    FontSize = 12,
                    Margin = new Thickness(5, 2, 0, 2)
                };
                Grid.SetColumn(subtotalText, 2);
                gridItem.Children.Add(subtotalText);

                TicketContent.Children.Add(gridItem);

                // Información adicional del libro en línea separada
                var infoText = new TextBlock
                {
                    Text = $"   {item.Libro.Autor} - {item.Libro.Precio:C} c/u",
                    FontSize = 10,
                    FontStyle = Windows.UI.Text.FontStyle.Italic,
                    Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 100, 100, 100)),
                    Margin = new Thickness(0, 0, 0, 5)
                };
                TicketContent.Children.Add(infoText);
            }

            AgregarLineaSeparadora();

            // Totales
            var subtotal = _carrito.Sum(item => item.Subtotal);
            var iva = subtotal * 0.16m; // 16% de IVA
            var total = subtotal + iva;

            AgregarLineaTicket($"Subtotal: {subtotal:C}", false, false, 12);
            AgregarLineaTicket($"IVA (16%): {iva:C}", false, false, 12);
            AgregarLineaSeparadora();
            AgregarLineaTicket($"TOTAL: {total:C}", true, true, 14);
            AgregarLineaSeparadora();

            // Mensaje final
            AgregarLineaTicket("¡Gracias por su compra!", false, true, 12);
            AgregarLineaTicket("Vuelva pronto", false, false, 11);
            AgregarLineaTicket("***", false, true, 14);
        }

        private void AgregarLineaTicket(string texto, bool negrita = false, bool centrado = false, int fontSize = 12)
        {
            var textBlock = new TextBlock
            {
                Text = texto,
                FontSize = fontSize,
                FontWeight = negrita ? FontWeights.Bold : FontWeights.Normal,
                HorizontalAlignment = centrado ? HorizontalAlignment.Center : HorizontalAlignment.Left,
                Margin = new Thickness(0, 2, 0, 2)
            };

            TicketContent.Children.Add(textBlock);
        }

        private void AgregarLineaSeparadora()
        {
            var separator = new Border
            {
                Height = 1,
                Background = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 200, 200, 200)),
                Margin = new Thickness(0, 5, 0, 5)
            };

            TicketContent.Children.Add(separator);
        }

        private void AgregarTextoGrid(Grid grid, string texto, int columna, int fila, bool negrita = false)
        {
            var textBlock = new TextBlock
            {
                Text = texto,
                FontSize = 12,
                FontWeight = negrita ? FontWeights.Bold : FontWeights.Normal,
                Margin = new Thickness(5, 2, 5, 2)
            };

            Grid.SetColumn(textBlock, columna);
            Grid.SetRow(textBlock, fila);
            grid.Children.Add(textBlock);
        }

        private async void BtnImprimir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Para imprimir, podrías usar PrintManager en una aplicación más avanzada
                // Por ahora mostraremos un mensaje
                var dialog = new ContentDialog
                {
                    Title = "Imprimir",
                    Content = "Funcionalidad de impresión se implementará en una versión futura",
                    PrimaryButtonText = "OK",
                    XamlRoot = this.Content.XamlRoot
                };

                await dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al imprimir: {ex.Message}");
            }
        }

        private async void BtnGuardarPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Para guardar como PDF necesitarías una librería como iTextSharp
                // Por ahora mostraremos un mensaje
                var dialog = new ContentDialog
                {
                    Title = "Guardar PDF",
                    Content = "Funcionalidad de PDF se implementará en una versión futura",
                    PrimaryButtonText = "OK",
                    XamlRoot = this.Content.XamlRoot
                };

                await dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al guardar PDF: {ex.Message}");
            }
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void MostrarError(string mensaje)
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
