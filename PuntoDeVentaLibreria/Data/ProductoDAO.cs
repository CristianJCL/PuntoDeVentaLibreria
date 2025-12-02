using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using PuntoDeVentaLibreria.Models;



namespace PuntoDeVentaLibreria.Data
{
    /// <summary>
    /// DAO encargado de las operaciones sobre la tabla PRODUCTOS
    /// y consultas/acciones auxiliares usadas por el sistema de Punto de Venta.
    ///
    /// Incluye:
    /// - Inserción y actualización de productos.
    /// - Eliminación con protección implícita por llaves foráneas de MySQL.
    /// - Búsqueda por ISBN, listado de productos en distintos formatos,
    ///   ejecución de Stored Procedure para registrar venta y lectura de auditoría.
    /// </summary>
    internal class ProductoDAO
    {
        /// <summary>
        /// Cadena de conexión a la base de datos MySQL local (servidor: localhost, BD: ventas).
        /// </summary>
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;";


        /// <summary>
        /// Inserta un nuevo producto en la tabla PRODUCTOS.
        /// </summary>
        /// <param name="p">Objeto <see cref="Producto"/> con datos del libro a insertar.</param>
        /// <returns>True si la inserción fue exitosa, False si ocurrió un error.</returns>
        public bool Insertar(Producto p)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = @"INSERT INTO productos (isbn, nombre, descripcion, tipo_pasta, precio, stock)
                               VALUES (@isbn, @nombre, @descripcion, @pasta, @precio, @stock);";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@isbn", p.isbn);
                cmd.Parameters.AddWithValue("@nombre", p.titulo);
                cmd.Parameters.AddWithValue("@descripcion", p.descripcion);
                cmd.Parameters.AddWithValue("@pasta", p.tipoPasta);
                cmd.Parameters.AddWithValue("@precio", p.precio);
                cmd.Parameters.AddWithValue("@stock", p.stock);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar:\n" + ex.Message);
                return false;
            }
        }


        /// <summary>
        /// Actualiza un producto existente en la base de datos.
        /// </summary>
        /// <param name="id">ID del producto a actualizar.</param>
        /// <param name="p">Objeto <see cref="Producto"/> con los nuevos valores.</param>
        /// <returns>True si la actualización fue exitosa, False si falló.</returns>
        public bool Actualizar(int id, Producto p)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = @"UPDATE productos SET isbn=@isbn, nombre=@nombre, descripcion=@descripcion,
                               tipo_pasta=@pasta, precio=@precio, stock=@stock WHERE id=@id;";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@isbn", p.isbn);
                cmd.Parameters.AddWithValue("@nombre", p.titulo);
                cmd.Parameters.AddWithValue("@descripcion", p.descripcion);
                cmd.Parameters.AddWithValue("@pasta", p.tipoPasta);
                cmd.Parameters.AddWithValue("@precio", p.precio);
                cmd.Parameters.AddWithValue("@stock", p.stock);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar:\n" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Elimina un producto si no existen registros dependientes en ventas.
        ///  Será bloqueado automáticamente por MySQL si hay ventas relacionadas (Error 1451 FK).
        /// </summary>
        public bool Eliminar(int id)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                // 1️⃣ Eliminar detalles de ventas asociados al producto
                string sqlDetalle = "DELETE FROM detalle_ventas WHERE idProducto=@id;";
                using var cmdDetalle = new MySqlCommand(sqlDetalle, conn, tx);
                cmdDetalle.Parameters.AddWithValue("@id", id);
                cmdDetalle.ExecuteNonQuery();

                // 2️⃣ Ahora sí eliminar el producto
                string sqlProducto = "DELETE FROM productos WHERE id=@id;";
                using var cmdProducto = new MySqlCommand(sqlProducto, conn, tx);
                cmdProducto.Parameters.AddWithValue("@id", id);
                cmdProducto.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar libro:\n" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Busca un producto específico por ISBN.
        /// </summary>
        /// <param name="isbn">ISBN del libro.</param>
        /// <returns>Objeto <see cref="Producto"/> si se encuentra, de lo contrario null.</returns>
        public Producto BuscarPorISBN(string isbn)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                using var cmd = new MySqlCommand("SELECT id, isbn, nombre, descripcion, tipo_pasta, precio, stock FROM productos WHERE isbn=@isbn;", conn);
                cmd.Parameters.AddWithValue("@isbn", isbn);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Producto
                    {
                        idProducto = reader.GetInt32("id"),
                        isbn = reader.GetString("isbn"),
                        titulo = reader.GetString("nombre"),
                        descripcion = reader.GetString("descripcion"),
                        precio = reader.GetDecimal("precio"),
                        tipoPasta = reader.GetString("tipo_pasta"),
                        stock = reader.GetInt32("stock")
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar producto:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        /// <summary>
        /// Lista todos los productos como <see cref="List{Producto}"/>.
        /// </summary>
        /// <returns>Lista de objetos Producto.</returns>
        public List<Producto> Listar()
        {
            var lista = new List<Producto>();
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = "SELECT id, isbn, nombre, descripcion, tipo_pasta, precio, stock FROM productos;";

                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Producto
                    {
                        idProducto = reader.GetInt32("id"),
                        isbn = reader.GetString("isbn"),
                        titulo = reader.GetString("nombre"),
                        descripcion = reader.GetString("descripcion"),
                        tipoPasta = reader.GetString("tipo_pasta"),
                        precio = reader.GetDecimal("precio"),
                        stock = reader.GetInt32("stock")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar:\n" + ex.Message);
            }
            return lista;
        }

        /// <summary>
        /// Actualiza el stock aumentando la cantidad del producto.
        /// Utilizado por el SP de registrar venta dentro de una transacción.
        /// </summary>
        /// <param name="idProducto">ID del producto.</param>
        /// <param name="cantidad">Unidades a incrementar.</param>
        /// <param name="conn">Conexión MySQL abierta.</param>
        /// <param name="tx">Transacción MySQL activa.</param>
        public void ActualizarStock(int idProducto, int cantidad, MySqlConnection conn, MySqlTransaction tx)
        {
            using (var cmd = new MySqlCommand(
                "UPDATE productos SET stock = stock + @c WHERE id = @i;",
                conn, tx))
            {
                cmd.Parameters.AddWithValue("@c", cantidad);
                cmd.Parameters.AddWithValue("@i", idProducto);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Devuelve todos los productos en formato <see cref="DataTable"/> para enlazar a grids.
        /// </summary>
        /// <returns>DataTable con productos.</returns>

        public DataTable ObtenerProductosDT()
        {
            var dt = new DataTable();
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = "SELECT id AS idProducto, isbn, nombre AS titulo, descripcion, tipo_pasta, precio, stock FROM productos;";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos:\n" + ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Ejecuta el stored procedure MySQL encargado de registrar una venta y su detalle.
        /// Convierte el carrito a JSON para enviar a la BD.
        /// </summary>
        /// <param name="v">Objeto Venta con montos calculados.</param>
        /// <param name="carrito">DataTable temporal con idProducto, cantidad, precioUnitario.</param>
        /// <returns>True si la venta se registró correctamente, False si falló.</returns>
        public bool EjecutarSPRegistrarVenta(Venta v, DataTable carrito)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();

                // Construir JSON para enviar a MySQL
                var ids = new List<int>();
                var cantidades = new List<int>();
                var precios = new List<decimal>();

                foreach (DataRow r in carrito.Rows)
                {
                    ids.Add(Convert.ToInt32(r["idProducto"]));
                    cantidades.Add(Convert.ToInt32(r["cantidad"]));
                    precios.Add(Convert.ToDecimal(r["precioUnitario"]));
                }

                string jsonIds = System.Text.Json.JsonSerializer.Serialize(ids);
                string jsonCant = System.Text.Json.JsonSerializer.Serialize(cantidades);
                string jsonPrec = System.Text.Json.JsonSerializer.Serialize(precios);

                using var cmd = new MySqlCommand("spRegistrarVenta", conn);
                cmd.CommandType = CommandType.StoredProcedure;

               
                cmd.Parameters.AddWithValue("@p_subtotal", v.subtotal);
                cmd.Parameters.AddWithValue("@p_iva", v.iva);
                cmd.Parameters.AddWithValue("@p_total", v.total);
                cmd.Parameters.AddWithValue("@p_ids", jsonIds);
                cmd.Parameters.AddWithValue("@p_cantidades", jsonCant);
                cmd.Parameters.AddWithValue("@p_precios", jsonPrec);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error SP venta:\n" + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Lee la tabla de auditoría de cambios en productos y la devuelve como lista de objetos.
        /// </summary>
        /// <returns>Lista de objetos <see cref="ProductoAuditoria"/>.</returns>
        public List<ProductoAuditoria> ListarAuditoria()
        {
            var lista = new List<ProductoAuditoria>();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT id, fecha, hora, usuario, operacion, valor_anterior, valor_nuevo FROM auditoria_productos;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new ProductoAuditoria
                            {
                                id = reader.GetInt32("id"),
                                fecha = reader.GetDateTime("fecha"),
                                hora = reader.GetTimeSpan("hora"),
                                usuario = reader.GetString("usuario"),
                                operacion = reader.GetString("operacion"),
                                valorAnterior = reader["valor_anterior"].ToString(),
                                valorNuevo = reader["valor_nuevo"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar auditoría:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return lista;
        }

    }
}

