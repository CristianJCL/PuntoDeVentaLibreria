using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaLibreria.Models
{
    internal class ReporteVentasEmpleado
    {
        public int idEmpleado { get; set; }
        public string nombre { get; set; }
        public decimal montoVendido { get; set; }
    }
}
