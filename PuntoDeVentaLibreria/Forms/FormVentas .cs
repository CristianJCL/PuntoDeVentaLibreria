using MySql.Data.MySqlClient;
using PuntoDeVentaLibreria.Data;
using PuntoDeVentaLibreria.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario principal para el registro de ventas en el sistema 
    /// 
    /// Permite:
    /// - Buscar libros por ISBN mediante <see cref="ProductoDAO"/>.
    /// - Agregar productos al carrito temporal (<see cref="DataTable"/> enlazado a <see cref="DataGridView"/>).
    /// - Calcular subtotal, IVA (16%) y total en tiempo real.
    /// - Registrar la venta de forma física en MySQL usando <see cref="VentaDAO"/> y <see cref="VentaDetalleDAO"/>
    ///   dentro de una transacción <see cref="MySqlTransaction"/>.
    /// - Cancelar la venta limpiando el carrito.
    /// 
    /// Reglas 
    /// No se permite eliminar productos o empleados que tengan ventas históricas.
    /// Se valida stock suficiente antes de registrar la venta para evitar inconsistencias de inventario.
    /// </summary>
    public partial class FormVentas : Form
    {
        private string connectionString;
        /// <summary>
        /// DAOS para consultar 
        /// </summary>
        private readonly ProductoDAO productoDAO = new ProductoDAO();
        private readonly VentaDAO ventaDAO = new VentaDAO();
        private readonly VentaDetalleDAO detalleDAO = new VentaDetalleDAO();

        /// <summary>
        /// Carrito temporal en memoria para registrar productos seleccionados antes de guardar venta.
        /// Columnas: idProducto, isbn, titulo, precio, cantidad, importe.
        /// </summary>
        private DataTable dtCarrito = new DataTable();

        public FormVentas()
        {
            InitializeComponent();
            connectionString = "Server=localhost;Database=ventas;User=root;Password=root;";
        }
        /// <summary>
        /// Maneja el clic en las celdas del grid del carrito.
        /// Si el usuario pulsa el botón de eliminar (🗑️) → se elimina del carrito en memoria
        /// sin tocar la base de datos MySQL.
        /// </summary>
        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && dgvCarrito.Columns[e.ColumnIndex].Name == "colEliminar")
            {
                dtCarrito.Rows.RemoveAt(e.RowIndex);
                dtCarrito.AcceptChanges();
                CalcularTotales();
            }

        }
        /// <summary>
        /// Finaliza la venta guardándola de forma física en MySQL dentro de una transacción.
        ///
        /// Flujo
        /// 1. Validar stock suficiente de TODOS los productos del carrito.
        /// 2. Registrar venta en tabla ventas.
        /// 3. Guardar cada línea en detalle_ventas.
        /// 4. Descontar el stock real usando el método de ProductoDAO.ActualizarStock.
        ///
        /// Reglas :
        /// Si hay error de FK u otra restricción, hace Rollback para no dejar ventas incompletas.
        /// No habilita eliminación en cascada: se preserva historial.
        /// ✔Cálculos ya vienen realizados desde UI, solo se almacenan.
        /// </summary>
        private void btnFinalizarVenta_Click(object sender, EventArgs e)
        {
            if (dtCarrito.Rows.Count == 0)
            {
                MessageBox.Show("❌ El carrito está vacío.", "Sin productos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSubTotal.Text, out decimal subtotal) || subtotal < 0) { MessageBox.Show("Subtotal inválido ❗"); return; }
            if (!decimal.TryParse(txtIVA.Text, out decimal iva) || iva < 0) { MessageBox.Show("IVA inválido ❗"); return; }
            if (!decimal.TryParse(txtTotal.Text, out decimal total) || total < 0) { MessageBox.Show("Total inválido ❗"); return; }

            var venta = new Venta
            {
                fecha = DateTime.Now,
                subtotal = subtotal,
                iva = iva,
                total = total,
                idEmpleado = FormLogin.IdEmpleadoLogueado

            };

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        //  Validar stock suficiente de TODO antes de vender
                        foreach (DataRow r in dtCarrito.Rows)
                        {
                            int idProd = (int)r["idProducto"];
                            int cantCarrito = (int)r["cantidad"];

                            var prodReal = productoDAO.BuscarPorISBN(r["isbn"].ToString());

                            if (prodReal.stock <= 0)
                            {
                                MessageBox.Show($"⚠️ No se puede vender \"{prodReal.titulo}\", está agotado.", "Agotado",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                                tx.Rollback();
                                return;
                            }

                            if (prodReal.stock < cantCarrito)
                            {
                                MessageBox.Show($"⚠️ No hay suficiente stock para \"{prodReal.titulo}\".\nDisponibles: {prodReal.stock}\nSolicitados: {cantCarrito}",
                                                "Sin stock suficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                tx.Rollback();
                                return;
                            }
                        }

                        // ✅  Registrar venta
                        int idVenta = ventaDAO.RegistrarVenta(venta, conn, tx);

                        // ✅ Guardar detalles y descontar stock real
                        foreach (DataRow r in dtCarrito.Rows)
                        {
                            var prodReal = productoDAO.BuscarPorISBN(r["isbn"].ToString());
                            int idProd = prodReal.idProducto;
                            int cantCarrito = (int)r["cantidad"];
                            decimal precioUnitario = prodReal.precio;
                            decimal importe = cantCarrito * precioUnitario;

                            var detalle = new VentaDetalle
                            {
                                idProducto = idProd,
                                cantidad = cantCarrito,
                                precioUnitario = precioUnitario,
                                importe = importe
                            };

                            detalleDAO.InsertarDetalle(idVenta, detalle, conn, tx);
                            productoDAO.ActualizarStock(idProd, -cantCarrito, conn, tx); 
                        }

                        tx.Commit();
                        MessageBox.Show("✅ ¡Venta finalizada correctamente!");
                        dtCarrito.Rows.Clear();
                        dtCarrito.AcceptChanges();
                        CalcularTotales();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show("❌ Error al finalizar venta: " + ex.Message);
                    }
                }
            }

            dgvCarrito.Refresh();
        }

        private void txtISBN_TextChanged(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Busca un libro por ISBN en MySQL antes de agregarlo al carrito temporal.
        /// </summary>
        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("El ISBN es obligatorio ❗", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtISBN.Focus();
                return;
            }

            string isbnBuscado = txtISBN.Text.Trim();
            var producto = productoDAO.BuscarPorISBN(isbnBuscado);

            if (producto == null)
            {
                MessageBox.Show("El libro no existe en inventario ❌", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtISBN.Clear();
                txtISBN.Focus();
                return;
            }

            // Bloquear si está agotado
            if (producto.stock <= 0)
            {
                MessageBox.Show($"⚠️ El libro \"{producto.titulo}\" está AGOTADO.", "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtISBN.Clear();
                txtISBN.Focus();
                return;
            }

            var existe = dtCarrito.Rows.Cast<DataRow>().FirstOrDefault(r => r["isbn"].ToString() == isbnBuscado);

            if (existe != null)
            {
                int cantidadActual = (int)existe["cantidad"];
                int nuevaCantidad = cantidadActual + 1;

                // ⛔ Bloquear si quieres agregar más de lo que hay en stock
                if (nuevaCantidad > producto.stock)
                {
                    MessageBox.Show($"⚠️ No hay más stock disponible.\nStock real: {producto.stock}\nEn carrito: {cantidadActual}",
                                    "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtISBN.Clear();
                    txtISBN.Focus();
                    return;
                }

                existe["cantidad"] = nuevaCantidad;
                existe["importe"] = nuevaCantidad * producto.precio;
                dtCarrito.AcceptChanges();
                CalcularTotales();
            }
            else
            {
                var row = dtCarrito.NewRow();
                row["idProducto"] = producto.idProducto;
                row["isbn"] = producto.isbn;
                row["titulo"] = producto.titulo;
                row["precio"] = producto.precio;
                row["cantidad"] = 1;
                row["importe"] = producto.precio;

                dtCarrito.Rows.Add(row);
                dtCarrito.AcceptChanges();
                CalcularTotales();
            }

            txtISBN.Clear();
            txtISBN.Focus();
        }
        /// <summary>
        /// Configura la tabla del carrito con columnas estrictamente necesarias y la enlaza al grid de UI.
        /// </summary>
        private void FormVentas_Load(object sender, EventArgs e)
        {
            dtCarrito = new DataTable();
            dtCarrito.Columns.Add("idProducto", typeof(int));
            dtCarrito.Columns.Add("isbn", typeof(string));
            dtCarrito.Columns.Add("titulo", typeof(string));
            dtCarrito.Columns.Add("precio", typeof(decimal));
            dtCarrito.Columns.Add("cantidad", typeof(int));
            dtCarrito.Columns.Add("importe", typeof(decimal));

            dgvCarrito.DataSource = dtCarrito;

            if (!dgvCarrito.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == "colEliminar"))
            {
                var btnCol = new DataGridViewButtonColumn
                {
                    Name = "colEliminar",
                    HeaderText = "",
                    Text = "🗑️",
                    UseColumnTextForButtonValue = true,
                    Width = 50
                };
                dgvCarrito.Columns.Insert(0, btnCol);
            }

            CalcularTotales();


        }

        /// <summary>
        /// Calcula subtotal, IVA (16%) y total sumando solo la columna llamada <c>importe</c>
        /// que ya existe dentro del carrito en memoria.
        /// </summary>
        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataRow r in dtCarrito.Rows)
                subtotal += (decimal)r["importe"];

            decimal iva = subtotal * 0.16m;
            decimal total = subtotal + iva;

            txtSubTotal.Text = subtotal.ToString("0.00");
            txtIVA.Text = iva.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }
        /// <summary>
        /// Limpia el carrito temporal y descarta montos calculados en la UI.
        /// No elimina nada de MySQL.
        /// </summary>
        private void btnCancelarVenta_Click(object sender, EventArgs e)
        {
            dtCarrito.Rows.Clear();
            dtCarrito.AcceptChanges();
            CalcularTotales();
            MessageBox.Show("Venta cancelada ❌", "Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvCarrito_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // ✅ Recalcular importe cuando se edita cantidad
            if (dgvCarrito.Columns[e.ColumnIndex].Name == "importe" || dgvCarrito.Columns[e.ColumnIndex].Name == "cantidad")
            {
                var fila = dtCarrito.Rows[e.RowIndex];
                int cantidad = Convert.ToInt32(fila["cantidad"]);
                decimal precio = Convert.ToDecimal(fila["precio"]);

                fila["importe"] = cantidad * precio;
                dtCarrito.AcceptChanges();
                CalcularTotales();
            }

        }
    }
}
