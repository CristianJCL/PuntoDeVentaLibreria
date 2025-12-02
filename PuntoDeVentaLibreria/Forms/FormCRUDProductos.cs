using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PuntoDeVentaLibreria.Models;
using PuntoDeVentaLibreria.Data;


namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario encargado de la administración de productos (libros) en el sistema POS.
    /// 
    /// Permite:
    /// - Mostrar la lista de libros en un <see cref="DataGridView"/>
    /// - Insertar nuevos productos
    /// - Actualizar productos existentes
    /// - Eliminar productos si no tienen ventas relacionadas (MySQL bloqueará el DELETE si existe FK dependiente)
    ///
    /// Estructura de tabla esperada en MySQL:
    ///     productos(id PK, isbn, nombre, descripcion, tipo_pasta, precio, stock)
    ///
    /// Diseño preparado para
    ///  Mantener la integridad histórica del sistema POS
    /// Evitar datos huérfanos en ventas
    
    /// </summary>
    public partial class FormCRUDProductos : Form
    {
        /// <summary>
        /// Variables para ejecutar
        /// las operaciones físicas sobre MySQL.
        /// </summary>
        private ProductoDAO productoDAO = new ProductoDAO();
        private bool modoEdicion = false;
        private int idProductoEditando = 0;
        private BindingSource bindingSource;
        BindingList<Producto> bindingList;

        public FormCRUDProductos()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Consulta MySQL para obtener todos los libros del sistema POS y los enlaza al grid.
        /// 
        ///  No ordena por columnas no existentes
        ///  Oculta la PK de la vista UI
        /// </summary>

        private void CargarProductosAGrid()
        {
            var lista = productoDAO.Listar();

            bindingList = new BindingList<Producto>(lista);
            var source = new BindingSource(bindingList, null);
            dgvProductos.DataSource = source;

            if (dgvProductos.Columns.Count > 0)
            {
                dgvProductos.Columns["idProducto"].Visible = false;
                dgvProductos.Columns["isbn"].HeaderText = "ISBN";
                dgvProductos.Columns["titulo"].HeaderText = "Nombre";
                dgvProductos.Columns["descripcion"].HeaderText = "Descripción";
                dgvProductos.Columns["tipoPasta"].HeaderText = "Tipo de Pasta";
                dgvProductos.Columns["precio"].HeaderText = "Precio";
                dgvProductos.Columns["stock"].HeaderText = "Stock";
            }

            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ClearSelection();
        }
        /// <summary>
        /// Guarda un libro (producto) nuevo o actualizado en la BD.
        /// La operación depende del <c>modoEdicion</c> activado en <see cref="btnActualizar_Click"/>.
        /// 
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            var libro = new Producto
            {
                isbn = txtISBN.Text.Trim(),
                titulo = txtNombre.Text.Trim(),
                descripcion = txtDescripcion.Text.Trim(),
                tipoPasta = cmbTipoPasta.SelectedItem.ToString(),
                precio = decimal.Parse(txtPrecio.Text.Trim()),
                stock = int.Parse(txtStock.Text.Trim())
            };

            bool ok = modoEdicion ? productoDAO.Actualizar(idProductoEditando, libro)
                                  : productoDAO.Insertar(libro);

            if (!ok)
            {
                MessageBox.Show("Error al guardar en BD ❌");
                return;
            }

            MessageBox.Show("Libro guardado ✅");

            dgvProductos.DataSource = null;
            CargarProductosAGrid();
        }


        /// <summary>
        /// Valida que los datos del formulario para INSERT/UPDATE sean correctos antes de llamar MySQL.
        /// 
        ///  Solo verifica campos y formato, no lógica de negocio compleja
        ///  Evita errores básicos antes de enviar datos a SQL
        /// </summary>
        /// <returns>True si todo está correcto, False si hay campos inválidos.</returns>
        private bool ValidarFormulario()
        {
            if (cmbTipoPasta.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el tipo de pasta ❗");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("El ISBN es obligatorio ❗");
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("El precio es inválido ❗");
                return false;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("El stock es inválido ❗");
                return false;
            }

            return true;
        }
        /// <summary>
        /// Elimina un producto seleccionado del grid y de la base de datos.
        ///
        ///  MySQL lo bloqueará si hay ventas asociadas (Foreign Key)
        ///  Solo elimina físicamente si no está en ninguna venta
        ///  También actualiza la lista en memoria enlazada (<see cref="BindingList{Producto}"/>)
        /// </summary>
        /// <param name="sender">Origen del evento.</param>
        /// <param name="e">Argumentos del clic.</param>
        /// <returns>No retorna, actualiza UI directamente.</returns>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un libro primero ❗");
                return;
            }

            if (dgvProductos.CurrentRow.DataBoundItem is Producto p && p.idProducto > 0)
            {
                var confirmar = MessageBox.Show(
                    $"¿Eliminar ISBN: {p.isbn}?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmar == DialogResult.Yes)
                {
                    if (productoDAO.Eliminar(p.idProducto))
                    {
                        bindingList.Remove(p);
                        MessageBox.Show("Libro eliminado ✅");
                        CargarProductosAGrid();
                    }
                }
            }
        }

        private void FormCRUDProductos_Load(object sender, EventArgs e)
        {
            CargarProductosAGrid();
        }
        /// <summary>
        /// Activa el modo de edición del producto seleccionado para enviar cambios a MySQL
        /// cuando se presione Guardar.
        /// 
        /// No cambia lógica de update
        ///  Solo habilita el flag de edición
        /// </summary>
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un libro primero ❗");
                return;
            }

            if (dgvProductos.CurrentRow.DataBoundItem is Producto p && p.idProducto > 0)
            {
                modoEdicion = true;
                idProductoEditando = p.idProducto;

                txtISBN.Text = p.isbn;
                txtNombre.Text = p.titulo;
                txtDescripcion.Text = p.descripcion;
                cmbTipoPasta.SelectedItem = p.tipoPasta;
                txtPrecio.Text = p.precio.ToString();
                txtStock.Text = p.stock.ToString();
                MessageBox.Show("MODO EDICIÓN ACTIVADO: CONFIRME CON BOTÓN GUARDAR");
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}



