using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Windows.Forms;

namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario que representa el menú principal del sistema de Punto de Venta para librería.
    /// 
    /// Funciones principales:
    /// - Recibir y normalizar el rol del usuario autenticado desde <see cref="FormLogin"/>.
    /// - Redirigir hacia los distintos módulos del sistema (ventas, empleados, productos, auditoría, reportes).
    /// - Validar accesos restringidos basándose en el rol recibido (solo ADMIN puede entrar a CRUD empleados).
    /// 
    /// Reglas 
    ///  No permite acceder a empleados si no es rol <c>admin</c>.
    ///  No borra ni modifica información histórica de ventas.
    /// Sirve como punto de navegación central del sistema
    /// </summary>
    public partial class FormPrincipal : Form
    {
        /// <summary>
        /// Guarda el rol del usuario actual logueado durante la sesión de la aplicación.
        /// Valores permitidos: <c>"admin"</c> o <c>"empleado"</c>.
        /// </summary>
        private readonly string rolUsuarioActual;

        /// <summary>
        /// Inicializa el menú principal y valida que el rol recibido sea obligatorio y válido.
        /// </summary>
        /// <param name="rol">Cadena con el rol del usuario autenticado. Se normaliza automáticamente.</param>
        public FormPrincipal(string rol)
        {
            InitializeComponent();

            // Validación rol obligatorio
            if (string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("No se recibió el rol de usuario.", "Error de acceso",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Normalizamos a minúsculas
            rolUsuarioActual = rol.ToLower();

            // Validación  debe ser admin o empleado
            if (rolUsuarioActual != "admin" && rolUsuarioActual != "empleado")
            {
                MessageBox.Show($"Rol inválido: '{rol}'.", "Error de rol",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }



        private void btnVentas_Click(object sender, EventArgs e)
        {
            new FormVentas().Show();
        }
        /// <summary>
        /// Módulo restringido: Solo usuarios ADMIN pueden acceder al CRUD de empleados.
        /// Recibe el rol autenticado, y si no es <c>admin</c>, se bloquea el acceso.
        /// </summary>
        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            if (rolUsuarioActual != "admin")
            {
                MessageBox.Show("Este módulo está restringido. Solo ADMIN puede acceder.",
                                "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Abrimos el form restringido pasando el rol actual
                var formCRUD = new FormCRUDEMPLEADOS(rolUsuarioActual);
                formCRUD.Show();
            }
            catch (Exception ex)
            {
                // Error  si el form no abre correctamente
                MessageBox.Show("Error al abrir CRUD empleados:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            new FormCRUDProductos().Show();
        }

        private void btnMonitoreo_Click(object sender, EventArgs e)
        {
            new FormAuditoria().Show();
        }

        private void btnReporteLibrosVendidos_Click(object sender, EventArgs e)
        {
            new ReporteLibrosVendidos().Show();
        }

        private void btnReporteVentasEmpleado_Click(object sender, EventArgs e)
        {
            new FormReporteVentasEmpleados().Show();
        }

        private void btnCerrarsesión_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Close();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}

     