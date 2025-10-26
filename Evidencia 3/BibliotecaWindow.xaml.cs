using Evidencia_3;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

namespace Evidencia_3
{
    public sealed partial class BibliotecaWindow : Window
    {
        private BibliotecaService _bibliotecaService;
        private ObservableCollection<CarritoItem> _carrito;
        private decimal _totalCarrito;
        private ObservableCollection<Libro> _libros; // ✅ Cambiar a ObservableCollection

        public BibliotecaWindow(BibliotecaService bibliotecaService)
        {
            this.InitializeComponent();
            _bibliotecaService = bibliotecaService;
            _carrito = new ObservableCollection<CarritoItem>();
            _libros = new ObservableCollection<Libro>(); // ✅ ObservableCollection

            CargarLibros();
            ActualizarCarrito();
        }

        // ✅ MÉTODO CORREGIDO - Para cargar libros
        private void CargarLibros()
        {
            _libros.Clear(); // ✅ Limpiar la colección observable
            var librosDelServicio = _bibliotecaService.ObtenerLibros();

            foreach (var libro in librosDelServicio)
            {
                _libros.Add(libro); // ✅ Se actualiza automáticamente en la interfaz
            }
        }

        private void ActualizarCarrito()
        {
            _totalCarrito = _carrito.Sum(item => item.Subtotal);
            txtTotal.Text = $"Total: {_totalCarrito:C}";
        }

        private void BtnAgregarCarrito_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var libro = button?.DataContext as Libro;

            if (libro != null && libro.Stock > 0)
            {
                var itemExistente = _carrito.FirstOrDefault(item => item.Libro.Id == libro.Id);

                if (itemExistente != null)
                {
                    if (itemExistente.Cantidad < libro.Stock)
                    {
                        itemExistente.Cantidad++;
                    }
                    else
                    {
                        MostrarMensaje("Stock insuficiente", $"No hay suficiente stock de '{libro.Titulo}'. Stock disponible: {libro.Stock}");
                        return;
                    }
                }
                else
                {
                    _carrito.Add(new CarritoItem { Libro = libro, Cantidad = 1 });
                }

                ActualizarCarrito();
                MostrarMensaje("Éxito", $"'{libro.Titulo}' agregado al carrito");
            }
            else
            {
                MostrarMensaje("Sin stock", $"El libro '{libro?.Titulo}' no tiene stock disponible");
            }
        }

        // ✅ MÉTODO CORREGIDO - Eliminación que SÍ funciona
        private async void BtnEliminarLibro_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var libro = button?.DataContext as Libro;

            if (libro != null)
            {
                var confirmDialog = new ContentDialog
                {
                    Title = "Confirmar eliminación",
                    Content = $"¿Estás seguro de que quieres eliminar '{libro.Titulo}'?",
                    PrimaryButtonText = "Sí, eliminar",
                    CloseButtonText = "Cancelar",
                    XamlRoot = this.Content.XamlRoot
                };

                var result = await confirmDialog.ShowAsync();

                if (result == ContentDialogResult.Primary)
                {
                    // 1. Eliminar del servicio (JSON)
                    _bibliotecaService.EliminarLibro(libro.Id);

                    // 2. ✅ ELIMINAR de la ObservableCollection - SE VE INMEDIATAMENTE
                    var libroAEliminar = _libros.FirstOrDefault(l => l.Id == libro.Id);
                    if (libroAEliminar != null)
                    {
                        _libros.Remove(libroAEliminar);
                    }

                    await MostrarMensaje("Éxito", $"Libro '{libro.Titulo}' eliminado correctamente");
                }
            }
        }

        private async void BtnGenerarTicket_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_carrito.Any())
                {
                    await MostrarMensaje("Carrito vacío", "Agrega libros al carrito antes de generar un ticket");
                    return;
                }

                foreach (var item in _carrito.ToList())
                {
                    var libroEnStock = _libros.FirstOrDefault(l => l.Id == item.Libro.Id);
                    if (libroEnStock == null || libroEnStock.Stock < item.Cantidad)
                    {
                        await MostrarMensaje("Error de stock",
                            $"No hay suficiente stock de '{item.Libro.Titulo}'. Stock disponible: {libroEnStock?.Stock ?? 0}");
                        return;
                    }
                }

                bool compraExitosa = true;
                foreach (var item in _carrito.ToList())
                {
                    bool exito = _bibliotecaService.RealizarCompra(item.Libro.Id, item.Cantidad);
                    if (!exito)
                    {
                        compraExitosa = false;
                        break;
                    }

                    // Actualizar stock en la lista
                    var libroEnLista = _libros.FirstOrDefault(l => l.Id == item.Libro.Id);
                    if (libroEnLista != null)
                    {
                        libroEnLista.Stock -= item.Cantidad;
                    }
                }

                if (compraExitosa)
                {
                    var ticketWindow = new TicketWindow(_carrito.ToList(), _totalCarrito);
                    ticketWindow.Activate();

                    _carrito.Clear();
                    ActualizarCarrito();

                    await MostrarMensaje("Compra exitosa", "Ticket generado correctamente y stock actualizado");
                }
                else
                {
                    await MostrarMensaje("Error", "No se pudo completar la compra. Verifique el stock disponible.");
                }
            }
            catch (Exception ex)
            {
                await MostrarMensaje("Error", $"No se pudo generar el ticket: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task MostrarMensaje(string titulo, string mensaje)
        {
            var dialog = new ContentDialog
            {
                Title = titulo,
                Content = mensaje,
                PrimaryButtonText = "OK",
                XamlRoot = this.Content.XamlRoot
            };

            await dialog.ShowAsync();
        }

        private void BtnVaciarCarrito_Click(object sender, RoutedEventArgs e)
        {
            _carrito.Clear();
            ActualizarCarrito();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Activate();
            this.Close();
        }

        private void BtnRemoverDelCarrito_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var itemCarrito = button?.DataContext as CarritoItem;

            if (itemCarrito != null)
            {
                _carrito.Remove(itemCarrito);
                ActualizarCarrito();
            }
        }

        private void BtnIncrementarCantidad_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var itemCarrito = button?.DataContext as CarritoItem;

            if (itemCarrito != null)
            {
                var libro = _libros.FirstOrDefault(l => l.Id == itemCarrito.Libro.Id);
                if (libro != null && itemCarrito.Cantidad < libro.Stock)
                {
                    itemCarrito.Cantidad++;
                    ActualizarCarrito();
                }
                else
                {
                    MostrarMensaje("Stock insuficiente", $"No hay suficiente stock. Máximo disponible: {libro?.Stock ?? 0}");
                }
            }
        }

        private void BtnDecrementarCantidad_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var itemCarrito = button?.DataContext as CarritoItem;

            if (itemCarrito != null)
            {
                if (itemCarrito.Cantidad > 1)
                {
                    itemCarrito.Cantidad--;
                }
                else
                {
                    _carrito.Remove(itemCarrito);
                }
                ActualizarCarrito();
            }
        }

        // ✅ MÉTODO CORREGIDO - Agregar libro que SÍ se ve en la interfaz
        private async void BtnAgregarLibro_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ContentDialog
            {
                Title = "Agregar Nuevo Libro",
                PrimaryButtonText = "Agregar",
                CloseButtonText = "Cancelar",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.Content.XamlRoot
            };

            var panel = new StackPanel { Spacing = 10 };

            var txtTitulo = new TextBox
            {
                Header = "Título:*",
                PlaceholderText = "Ingresa el título del libro"
            };

            var txtAutor = new TextBox
            {
                Header = "Autor:*",
                PlaceholderText = "Ingresa el autor del libro"
            };

            var txtGenero = new TextBox
            {
                Header = "Género:",
                PlaceholderText = "Ingresa el género (opcional)"
            };

            var txtPrecio = new TextBox
            {
                Header = "Precio:*",
                PlaceholderText = "Ej: 25.99",
                Text = "0"
            };

            var txtStock = new TextBox
            {
                Header = "Stock:*",
                PlaceholderText = "Cantidad disponible",
                Text = "1"
            };

            var txtAnio = new TextBox
            {
                Header = "Año de Publicación:",
                PlaceholderText = "Ej: 2024",
                Text = DateTime.Now.Year.ToString()
            };

            panel.Children.Add(txtTitulo);
            panel.Children.Add(txtAutor);
            panel.Children.Add(txtGenero);
            panel.Children.Add(txtPrecio);
            panel.Children.Add(txtStock);
            panel.Children.Add(txtAnio);

            dialog.Content = panel;

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                    {
                        await MostrarError("El título es obligatorio");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtAutor.Text))
                    {
                        await MostrarError("El autor es obligatorio");
                        return;
                    }

                    var nuevoLibro = new Libro
                    {
                        Titulo = txtTitulo.Text.Trim(),
                        Autor = txtAutor.Text.Trim(),
                        Genero = string.IsNullOrWhiteSpace(txtGenero.Text) ? "General" : txtGenero.Text.Trim(),
                        Precio = decimal.Parse(txtPrecio.Text),
                        Stock = int.Parse(txtStock.Text),
                        AnioPublicacion = int.Parse(txtAnio.Text)
                    };

                    // 1. Agregar al servicio (JSON)
                    _bibliotecaService.AgregarLibro(nuevoLibro);

                    // 2. ✅ AGREGAR a la ObservableCollection - SE VE INMEDIATAMENTE
                    _libros.Add(nuevoLibro);

                    await MostrarMensaje("Éxito", $"Libro '{nuevoLibro.Titulo}' agregado correctamente");
                }
                catch (FormatException)
                {
                    await MostrarError("Error en los formatos:\n- Precio debe ser número (ej: 25.99)\n- Stock debe ser número entero\n- Año debe ser número");
                }
                catch (Exception ex)
                {
                    await MostrarError($"Error al agregar libro: {ex.Message}");
                }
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