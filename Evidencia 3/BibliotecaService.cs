using Evidencia_3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Evidencia_3
{
    public class BibliotecaService
    {
        private const string ARCHIVO_JSON = "biblioteca.json";
        private readonly string _rutaArchivo;
        private BibliotecaData _data;
            public BibliotecaService()
            {
                // Guardar/leer el archivo JSON en el Escritorio del usuario, dentro de la carpeta "Evidencia3"
                var carpetaEscritorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Evidencia3");
                Directory.CreateDirectory(carpetaEscritorio);
                _rutaArchivo = Path.Combine(carpetaEscritorio, ARCHIVO_JSON);

                CargarDatos();

                // Si no hay datos, inicializar con ejemplos para que la UI no aparezca en blanco
                InicializarDatosEjemplo();
            }

            private void CargarDatos()
            {
                try
                {
                    if (File.Exists(_rutaArchivo))
                    {
                        string json = File.ReadAllText(_rutaArchivo);
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        _data = JsonSerializer.Deserialize<BibliotecaData>(json, options) ?? new BibliotecaData();
                    }
                    else
                    {
                        _data = new BibliotecaData
                        {
                            Libros = new List<Libro>(),
                            Usuarios = new List<Usuario>()
                        };
                        GuardarDatos(); // crea archivo inicial si se desea
                    }
                }
                catch (Exception)
                {
                    // Si hay error en lectura/deserialización, inicializamos estructura vacía
                    _data = new BibliotecaData
                    {
                        Libros = new List<Libro>(),
                        Usuarios = new List<Usuario>()
                    };
                }
            }

            private void GuardarDatos()
            {
                try
                {
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(_data, options);
                    File.WriteAllText(_rutaArchivo, json);
                }
                catch (Exception)
                {
                    // En producción registrar/loggear el error
                }
            }

            public List<Libro> ObtenerLibros()
            {
                return _data?.Libros ?? new List<Libro>();
            }

            public List<Usuario> ObtenerUsuarios()
            {
                return _data?.Usuarios ?? new List<Usuario>();
            }

            public bool ValidarUsuario(string username, string password)
            {
                if (_data?.Usuarios == null) return false;
                return _data.Usuarios.Any(u => u.Username == username && u.Password == password);
            }

            public void AgregarUsuario(Usuario usuario)
            {
                if (_data == null) CargarDatos();
                if (_data.Usuarios == null) _data.Usuarios = new List<Usuario>();
                _data.Usuarios.Add(usuario);
                GuardarDatos();
            }

            public void AgregarLibro(Libro libro)
            {
                if (_data == null) CargarDatos();
                if (_data.Libros == null) _data.Libros = new List<Libro>();
                _data.Libros.Add(libro);
                GuardarDatos();
            }

            public void EliminarLibro(string id)
            {
                if (_data?.Libros == null) return;
                var item = _data.Libros.FirstOrDefault(l => l.Id == id);
                if (item != null)
                {
                    _data.Libros.Remove(item);
                    GuardarDatos();
                }
            }

            // NUEVO MÉTODO: Eliminar múltiples libros por IDs
            public void EliminarLibros(List<string> ids)
            {
                if (_data?.Libros == null || ids == null || !ids.Any()) return;

                var librosAEliminar = _data.Libros.Where(l => ids.Contains(l.Id)).ToList();
                foreach (var libro in librosAEliminar)
                {
                    _data.Libros.Remove(libro);
                }
                GuardarDatos();
            }

            public void ActualizarStock(string id, int nuevoStock)
            {
                if (_data?.Libros == null) return;
                var libro = _data.Libros.FirstOrDefault(l => l.Id == id);
                if (libro != null)
                {
                    libro.Stock = nuevoStock;
                    GuardarDatos();
                }
            }

            // NUEVO MÉTODO: Realizar compra y reducir stock
            public bool RealizarCompra(string id, int cantidad)
            {
                if (_data?.Libros == null) return false;

                var libro = _data.Libros.FirstOrDefault(l => l.Id == id);
                if (libro != null && libro.Stock >= cantidad)
                {
                    libro.Stock -= cantidad;
                    GuardarDatos();
                    return true;
                }
                return false;
            }

            // NUEVO MÉTODO: Realizar compra de múltiples libros
            public bool RealizarCompraMultiple(Dictionary<string, int> librosCantidad)
            {
                if (_data?.Libros == null || librosCantidad == null) return false;

                // Primero verificar que todos los libros tienen stock suficiente
                foreach (var item in librosCantidad)
                {
                    var libro = _data.Libros.FirstOrDefault(l => l.Id == item.Key);
                    if (libro == null || libro.Stock < item.Value)
                    {
                        return false; // Algún libro no existe o no tiene stock suficiente
                    }
                }

                // Si todos tienen stock, proceder con la compra
                foreach (var item in librosCantidad)
                {
                    var libro = _data.Libros.FirstOrDefault(l => l.Id == item.Key);
                    if (libro != null)
                    {
                        libro.Stock -= item.Value;
                    }
                }

                GuardarDatos();
                return true;
            }

            // NUEVO MÉTODO: Buscar libro por ID
            public Libro BuscarLibroPorId(string id)
            {
                if (_data?.Libros == null) return null;
                return _data.Libros.FirstOrDefault(l => l.Id == id);
            }

            // Inicializa datos de ejemplo solo si no existen libros ni usuarios
            public void InicializarDatosEjemplo()
            {
                if (_data == null) CargarDatos();

                bool sinLibros = _data.Libros == null || !_data.Libros.Any();
                bool sinUsuarios = _data.Usuarios == null || !_data.Usuarios.Any();

                if (sinLibros || sinUsuarios)
                {
                    if (sinUsuarios)
                    {
                        _data.Usuarios = new List<Usuario>
                    {
                        new Usuario { Username = "admin", Password = "1234" },
                        new Usuario { Username = "user", Password = "pass" }
                    };
                    }

                    if (sinLibros)
                    {
                        _data.Libros = new List<Libro>
                    {
                        new Libro {
                            Id = Guid.NewGuid().ToString(),
                            Titulo = "El Quijote",
                            Autor = "Cervantes",
                            Genero = "Clásico",
                            Precio = 19.99m,
                            Stock = 5,
                            AnioPublicacion = 1605
                        },
                        new Libro {
                            Id = Guid.NewGuid().ToString(),
                            Titulo = "C# 12 en acción",
                            Autor = "Autor Ejemplo",
                            Genero = "Programación",
                            Precio = 39.50m,
                            Stock = 10,
                            AnioPublicacion = 2024
                        },
                        // MÁS LIBROS DE EJEMPLO
                        new Libro {
                            Id = Guid.NewGuid().ToString(),
                            Titulo = "1984",
                            Autor = "George Orwell",
                            Genero = "Ciencia Ficción",
                            Precio = 15.99m,
                            Stock = 8,
                            AnioPublicacion = 1949
                        },
                        new Libro {
                            Id = Guid.NewGuid().ToString(),
                            Titulo = "Cien años de soledad",
                            Autor = "Gabriel García Márquez",
                            Genero = "Realismo Mágico",
                            Precio = 22.50m,
                            Stock = 3,
                            AnioPublicacion = 1967
                        },
                        new Libro {
                            Id = Guid.NewGuid().ToString(),
                            Titulo = "El principito",
                            Autor = "Antoine de Saint-Exupéry",
                            Genero = "Fábula",
                            Precio = 12.75m,
                            Stock = 15,
                            AnioPublicacion = 1943
                        }
                    };
                    }

                    GuardarDatos();
                }
            }
        }
    }
