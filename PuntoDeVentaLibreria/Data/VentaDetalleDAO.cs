using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using PuntoDeVentaLibreria.Models;
using System.Windows.Forms;


namespace PuntoDeVentaLibreria.Data
{
    /// <summary>
    /// DAO que se usa
    /// para administrar operaciones relacionadas con los detalles de venta.
    /// 
    /// Responsabilidades:
    /// - Insertar líneas de detalle ligadas a una venta dentro de una transacción existente.
    /// - Consultar y reconstruir el importe en C# (<c>cantidad × precio_unitario</c>) sin alterar
    ///   los registros históricos de la tabla.
    /// </summary>

    internal class VentaDetalleDAO
    {

        /// <summary>
        /// cadena de conexion
        /// usada para conectarse a la base de datos local MySQL del sistema de ventas.
        /// </summary>
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;";

        /// <summary>
        /// Inserta un renglón de detalle en la tabla <c>detalle_ventas</c>.
        /// 
        /// No calcula montos de impuestos.
        /// No altera totales de venta.
        /// Solo guarda la línea física del detalle.
        /// 
        /// Columnas esperadas en tabla:
        /// id (PK), idVenta (FK), idProducto (FK), cantidad, precioUnitario, importe
        /// </summary>
        /// <param name="idVenta">ID de la venta ya registrada.</param>
        /// <param name="d">Objeto <see cref="VentaDetalle"/> con datos de la línea.</param>
        /// <param name="conn">Conexión <see cref="MySqlConnection"/> ya abierta.</param>
        /// <param name="tx">Objeto <see cref="MySqlTransaction"/> activo.</param>
        /// <exception cref="MySqlException">Relanza errores propios de MySQL para manejo superior.</exception>
        public void InsertarDetalle(int idVenta, VentaDetalle d, MySqlConnection conn, MySqlTransaction tx)
        {
            using (var cmd = new MySqlCommand(
                "INSERT INTO detalle_ventas (idVenta, idProducto, cantidad, precioUnitario, importe) VALUES (@v,@p,@c,@u,@i);",
                conn, tx))
            {
                cmd.Parameters.AddWithValue("@v", idVenta);
                cmd.Parameters.AddWithValue("@p", d.idProducto);
                cmd.Parameters.AddWithValue("@c", d.cantidad);
                cmd.Parameters.AddWithValue("@u", d.precioUnitario);
                cmd.Parameters.AddWithValue("@i", d.importe);
                cmd.ExecuteNonQuery();
            }
        }



        /// <summary>
        /// Recupera las líneas de detalle para una venta específica
        /// y reconstruye el importe en C# para cada renglón.
        /// 
        /// Integridad histórica:
        /// - Usa llaves foráneas SIN cascada para evitar eliminación accidental del historial.
        /// - Si una venta existe, su detalle no se perderá por operaciones CRUD de otras entidades.
        /// </summary>
        /// <param name="idVenta">ID de la venta a consultar.</param>
        /// <returns>Lista de objetos <see cref="VentaDetalle"/> con importe calculado en C#.</returns>

        public List<VentaDetalle> ListarPorVenta(int idVenta)
        {
            var lista = new List<VentaDetalle>();

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(
                    @"SELECT id, id_venta, id_producto, cantidad, precio_unitario
                      FROM detalle_ventas
                      WHERE id_venta = @id_venta;", conn))
                {
                    cmd.Parameters.AddWithValue("@id_venta", idVenta);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int cantidad = reader.GetInt32(reader.GetOrdinal("cantidad"));
                            decimal precio = reader.GetDecimal(reader.GetOrdinal("precio_unitario"));

                            var det = new VentaDetalle
                            {
                                idDetalle = reader.GetInt32(reader.GetOrdinal("id")),
                                idVenta = reader.GetInt32(reader.GetOrdinal("id_venta")),
                                // 🔧 CORREGIDO: id_producto → idProducto
                                idProducto = reader.GetInt32(reader.GetOrdinal("id_producto")),
                                cantidad = cantidad,
                                precioUnitario = precio,
                                importe = cantidad * precio   // calculado en C#
                            };

                            lista.Add(det);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar detalle de venta:\n" + ex.Message,
                                "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }
    }
}


