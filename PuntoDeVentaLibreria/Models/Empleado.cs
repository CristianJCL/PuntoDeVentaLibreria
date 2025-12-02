using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PuntoDeVentaLibreria.Models
{
    internal class Empleado
    {
        public int idEmpleado { get; set; }
        public string clave { get; set; }
        public string nombre { get; set; }
        public string usuario { get; set; }
        public string passwordHash { get; set; }
        public string tipo { get; set; }   // admin / empleado
    }
}
