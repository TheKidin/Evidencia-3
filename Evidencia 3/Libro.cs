using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Evidencia_3
{
    public class Libro
    {
        public string Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Genero { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int AnioPublicacion { get; set; }

        public bool StockDisponible => Stock > 0;
        public string StockColor => Stock > 0 ? "Green" : "Red";
        public string StockTexto => Stock > 0 ? "Disponible" : "Agotado";

        // ✅ PROPIEDADES FORMATEADAS PARA XAML
        public string PrecioFormateado => $"${Precio:F2}";
        public string StockFormateado => $"Stock: {Stock}";
        public string AnioFormateado => $"Año: {AnioPublicacion}";
    }
}