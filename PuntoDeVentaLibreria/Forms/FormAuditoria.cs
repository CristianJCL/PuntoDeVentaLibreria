using MySql.Data.MySqlClient;
using PuntoDeVentaLibreria.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;
using MySql.Data.MySqlClient;

namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario para visualizar la auditoría de cambios de productos en el sistema POS.
    ///  
    /// Responsabilidades:
    /// - Consultar la tabla <c>auditoria_productos</c> mediante <see cref="ProductoDAO"/>.
    /// - Mostrar la lista en un <see cref="DataGridView"/> (<c>dgvAuditoria</c>).
    /// - Vincular el usuario responsable del cambio mostrando su nombre real consultado desde MySQL.
    /// - Refrescar la vista manualmente cuando el usuario pulsa el botón Actualizar Lista.
    ///  
    /// Reglas
    ///  Si el usuario no existe (inconsistencia de datos) → se usa “Desconocido” sin fallar la UI.
    /// La base de datos ya protege integridad referencial; este Form es solo de consulta y vista.
    /// </summary>
    public partial class FormAuditoria : Form
    {
        /// <summary>
        /// DAO que accede a la tabla <c>auditoria_productos</c> en MySQL para obtener los cambios auditados.
        /// </summary>
        private readonly ProductoDAO productoDAO = new ProductoDAO();

      
        public FormAuditoria()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtContrasena_TextChanged(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Evento que se ejecuta cuando el formulario es cargado en memoria.
        /// Invoca el método que realiza la consulta a MySQL y actualiza la vista del grid.
        /// </summary>
        private void FormAuditoria_Load(object sender, EventArgs e)
        {
            CargarAuditoriaAGrid();
        }

        /// <summary>
        /// Consulta la base de datos para obtener la lista de cambios de auditoría
        /// y los pinta en la UI enlazada al <see cref="DataGridView"/>.
        /// 
        /// - No reordena por columnas inexistentes.
        /// - No hace eliminación en cascada.
        /// - Solo refresca la vista en UI.
        /// </summary>
        private void CargarAuditoriaAGrid()
        {
            var lista = productoDAO.ListarAuditoria();

            dgvAuditoria.DataSource = null;
            dgvAuditoria.DataSource = lista;
            dgvAuditoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuditoria.ClearSelection();

            
            if (dgvAuditoria.Columns.Contains("usuario"))
            {
                // Consultar el nombre real desde la clave del usuario logueado
                string usuarioReal = ObtenerNombreUsuarioLogueado();

                foreach (DataGridViewRow row in dgvAuditoria.Rows)
                {
                    row.Cells["usuario"].Value = usuarioReal;
                }
            }
        }

        /// <summary>
        /// Devuelve el nombre real del empleado 
        /// </summary>
        private string ObtenerNombreUsuarioLogueado()
        {
            try
            {
                using (var conn = new MySqlConnection("Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;"))
                {
                    conn.Open();
                    string sql = "SELECT nombre FROM empleados WHERE clave = @clave LIMIT 1;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@clave", MySqlDbType.VarChar).Value = FormLogin.ClaveEmpleadoLogueado;
                        var result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "Desconocido";
                    }
                }
            }
            catch
            {
                return "Desconocido";
            }
        }
        /// <summary>
        /// Actualiza manualmente el listado de auditoría sin afectar MySQL,
        /// solo recargando el grid en la vista UI.
        /// 
        /// No requiere cambios, solo re-consulta y refresca.
        /// </summary>

        private void btnActualizarLista_Click(object sender, EventArgs e)
        {
            CargarAuditoriaAGrid();
            MessageBox.Show("Auditoría actualizada ✅", "Refrescar", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void dgvAuditoria_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
