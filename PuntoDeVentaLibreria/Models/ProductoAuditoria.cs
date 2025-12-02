using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaLibreria.Models
{
    internal class ProductoAuditoria
    {
        public int id { get; set; }
        public DateTime fecha { get; set; }
        public TimeSpan hora { get; set; }
        public string usuario { get; set; }
        public string operacion { get; set; }
        public string valorAnterior { get; set; }
        public string valorNuevo { get; set; }
    }
}

