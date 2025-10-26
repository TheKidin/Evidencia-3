using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Evidencia_3
{
    public class CarritoItem
    {
        public Libro Libro { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal => Libro?.Precio * Cantidad ?? 0;

        // ✅ PROPIEDADES 
        public string CantidadFormateada => $"Cantidad: {Cantidad}";
        public string SubtotalFormateado => $"${Subtotal:F2}";
    }
}