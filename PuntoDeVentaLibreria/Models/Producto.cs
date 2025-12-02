using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaLibreria.Models
{
    internal class Producto
    {
        public int idProducto { get; set; }
        public string isbn { get; set; }
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public string tipoPasta { get; set; }
        public decimal precio { get; set; }
        public int stock { get; set; }
    }
}
