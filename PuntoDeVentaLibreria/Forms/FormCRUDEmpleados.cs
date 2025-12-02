using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using PuntoDeVentaLibreria.Data;
using PuntoDeVentaLibreria.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario de administración de empleados del sistema POS.
    /// 
    /// Responsabilidades:
    /// - Mostrar empleados registrados en MySQL.
    /// - Permitir inserción, edición y eliminación física siempre que las reglas del negocio lo permitan.
    /// - Validar datos defensivamente antes de ejecutar cambios en BD.
    /// - Usar SHA-256 para proteger contraseñas.
    /// 
    /// Reglas
    /// ✔ Solo accesible para rol admin.
    /// ✔ La base de datos puede rechazar eliminaciones si hay ventas históricas asociadas (FK).
    /// ✔ Los formularios deben manipular <see cref="BindingList{Empleado}"/> sin tocar historial.
    /// </summary>
    public partial class FormCRUDEMPLEADOS : Form
    {
        /// <summary>
        /// Rol del usuario que abrió el formulario.
        /// Se valida en el constructor y no se vuelve a modificar.
        /// </summary>
        private readonly string rolUsuario;
        /// <summary>
        /// DAO que representa la capa de acceso a datos para la tabla empleados.
        /// Incluye operaciones físicas en MySQL.
        /// </summary>
        private EmpleadoDAO empleadoDAO = new EmpleadoDAO();
        /// <summary>
        /// Bandera que indica si <see cref="btnGuardar"/> debe ejecutar INSERT o UPDATE.
        /// </summary>
        private bool modoEdicion = false;
        /// <summary>
        /// ID del empleado que actualmente está en edición.
        /// </summary>
        private int idEmpleadoEditando = 0;
        /// <summary>
        /// Lista en memoria enlazada al grid para mantener estado UI antes de refrescar.
        /// </summary>
        private BindingList<Empleado> bindingList;
        /// <summary>
        /// se usa para enlazar lista del carrito a grid.
        /// </summary>
        private BindingSource bindingSource;
        /// <summary>
        /// Inicializa el formulario y ejecuta validación estricta de rol admin.
        /// </summary>
        /// <param name="rol">Rol recibido desde login. Debe ser "admin".</param>
        public FormCRUDEMPLEADOS(string rol) 
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("No se recibió rol de usuario.", "Error de acceso",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            rolUsuario = rol.ToLower();

            if (rolUsuario != "admin")
            {
                MessageBox.Show("Acceso inválido. Este formulario solo es para ADMIN.",
                                "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            cmbTipoUsuario.Items.Add("admin");
            cmbTipoUsuario.Items.Add("empleado");
        }
        /// <summary>
        /// Consulta MySQL para obtener la lista de empleados y actualiza la UI vinculado a grid.
        /// 
        ///  Respeta aliases correctos de columnas
        ///  No toca lógica de eliminación en cascada
        /// </summary>
        private void CargarEmpleadosAGrid()
        {
            var lista = empleadoDAO.Listar();

            bindingList = new BindingList<Empleado>(lista);
            bindingSource = new BindingSource(bindingList, null);
            dgvEmpleados.DataSource = bindingSource;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.ClearSelection();
        }
        /// <summary>
        /// Verifica que la información de Insertar/Editar sea válida antes de enviarla a MySQL.
        /// 
        /// - No valida lógica de <c>ventas</c> o FK, eso se deja a la BD.
        /// </summary>
        /// <returns>True si el formulario puede enviarse a BD, False si falta algo.</returns>
        private bool ValidarFormulario()
        {
            if (cmbTipoUsuario.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el tipo de usuario ❗");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("La clave es obligatoria ❗");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio ❗");
                return false;
            }

            if (!modoEdicion && string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("La contraseña es obligatoria ❗");
                return false;
            }

            return true;
        }
        /// <summary>
        /// Limpia controles y flags de edición en UI.
        /// </summary>
        private void LimpiarFormulario()
        {
            txtClave.Clear();
            txtNombre.Clear();
            txtContrasena.Clear();
            cmbTipoUsuario.SelectedItem = null;
            modoEdicion = false;
            idEmpleadoEditando = 0;
            dgvEmpleados.ClearSelection();
        }





        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmpleados.CurrentRow != null && dgvEmpleados.CurrentRow.DataBoundItem is Empleado emp)
            {
                modoEdicion = true;
                idEmpleadoEditando = emp.idEmpleado;

                txtClave.Text = emp.clave;
                txtNombre.Text = emp.nombre;
                cmbTipoUsuario.SelectedItem = emp.tipo;
                txtContrasena.Text = ""; // No mostrar hash real

                MessageBox.Show("Modo edición activado ✏️");
            }
        }



        private void FormCRUDEMPLEADOS_Load_1(object sender, EventArgs e)
        {
            CargarEmpleadosAGrid();
        }
        /// <summary>
        /// Elimina físicamente el empleado seleccionado siempre que MySQL lo permita.
        /// Si hay ventas asociadas, la BD rechazará el DELETE.  
        /// 
        /// Solo elimina si el usuario confirma
        /// Borra también de la BindingList en memoria
        /// Refresca UI después de eliminación
        /// </summary>

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un empleado primero ❗");
                return;
            }

            if (dgvEmpleados.CurrentRow.DataBoundItem is Empleado emp && emp.idEmpleado > 0)
            {
                var confirmar = MessageBox.Show(
                    $"¿Eliminar empleado: {emp.nombre}?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmar == DialogResult.Yes)
                {
                    if (empleadoDAO.Eliminar(emp.idEmpleado))
                    {
                        bindingList.Remove(emp);
                        MessageBox.Show("Empleado eliminado ✅");
                    }
                }
            }
        }
        /// <summary>
        /// Guarda un nuevo empleado o actualiza el que está en edición.
        /// 
        ///  Inserta solo si NO es modoEdicion
        ///  Actualiza si modoEdicion está encendido
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!ValidarFormulario()) return;

            string hash = empleadoDAO.Sha256(txtContrasena.Text.Trim());

            var emp = new Empleado
            {
                clave = txtClave.Text.Trim(),
                nombre = txtNombre.Text.Trim(),
                passwordHash = hash,
                tipo = cmbTipoUsuario.SelectedItem.ToString()
            };

            bool ok = modoEdicion
                    ? empleadoDAO.Actualizar(idEmpleadoEditando, emp)
                    : empleadoDAO.Insertar(emp);

            if (!ok)
            {
                MessageBox.Show("Error al guardar en BD ❌");
                return;
            }

            MessageBox.Show("Empleado guardado ✅");

            dgvEmpleados.DataSource = null;
            CargarEmpleadosAGrid();
            LimpiarFormulario();
        }
        /// <summary>
        /// Copia los datos del empleado seleccionado al formulario y activa modo edición.
        /// No muestra hashes reales por seguridad.
        /// </summary>
        private void btnEditar_Click(object sender, EventArgs e)
        {

            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un empleado primero ❗");
                return;
            }

            if (dgvEmpleados.CurrentRow.DataBoundItem is Empleado emp && emp.idEmpleado > 0)
            {
                modoEdicion = true;
                idEmpleadoEditando = emp.idEmpleado;

                txtClave.Text = emp.clave;
                txtNombre.Text = emp.nombre;
                cmbTipoUsuario.SelectedItem = emp.tipo;
                txtContrasena.Text = ""; // Se deja vacío por seguridad, el usuario decidirá si escribe una nueva

                MessageBox.Show("Modo edición activado ✏️");
            }
        }


    }
}
