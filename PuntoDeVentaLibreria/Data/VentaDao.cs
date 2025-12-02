using MySql.Data.MySqlClient;
using PuntoDeVentaLibreria.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PuntoDeVentaLibreria.Data
{
    internal class VentaDAO
    {
        /// <summary>
        /// DAO encargado de registrar y consultar ventas del sistema POS.
        /// 
        /// - Gestiona la inserción de ventas físicas en la tabla <c>ventas</c>.
        /// - Permite registrar ventas mediante Stored Procedure.
        /// - Consulta montos vendidos por empleado entre un rango de fechas.
        /// 
        /// Nota:
        ///  No se utiliza eliminación en cascada, y <see cref="DELETE"/> será bloqueado por MySQL si
        /// existen transacciones asociadas, protegiendo la integridad histórica del sistema.
        /// </summary>
        /// 

        /// <summary>
        /// Cadena de conexión a la base de datos MySQL local del sistema POS (Base: ventas).
        /// </summary>
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;";

        /// <summary>
        /// Registra una venta física en la tabla <c>ventas</c> dentro de una transacción ya abierta.
        /// Devuelve el ID generado por MySQL.
        /// 
        /// Tablas involucradas:
        /// - <c>ventas</c>: id (PK), fecha, id_empleado, subtotal, iva, total
        /// 
        /// No se insertan códigos de auditoría desde aquí: MySQL maneja TRIGGERS externos si aplican.
        /// </summary>
        /// <param name="venta">Objeto <see cref="Venta"/> con subtotales e impuestos ya calculados.</param>
        /// <param name="con">Conexión abierta a MySQL.</param>
        /// <param name="tx">Transacción activa.</param>
        /// <returns>ID generado por <see cref="Convert.ToInt32"/> a partir de <see cref="ExecuteScalar"/>.</returns>

        public int RegistrarVenta(Venta venta, MySqlConnection con, MySqlTransaction tx)
        {
            string sql = @"INSERT INTO ventas(fecha, id_empleado, subtotal, iva, total) 
                   VALUES(@fecha, @idEmpleado, @subtotal, @iva, @total);
                   SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, con, tx);
            cmd.Parameters.AddWithValue("@fecha", venta.fecha);
            cmd.Parameters.AddWithValue("@idEmpleado", venta.idEmpleado); 
            cmd.Parameters.AddWithValue("@subtotal", venta.subtotal);
            cmd.Parameters.AddWithValue("@iva", venta.iva);
            cmd.Parameters.AddWithValue("@total", venta.total);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>
        /// Obtiene el monto total vendido por cada empleado entre dos fechas.
        /// Utiliza LEFT JOIN para incluir empleados sin ventas.
        /// 
        /// No elimina datos
        /// No modifica historial
        /// </summary>
        /// <param name="inicio">Fecha inicial (>=) del filtro.</param>
        /// <param name="fin">Fecha final (<=) del filtro.</param>
        /// <returns>
        /// Lista de tuplas:
        /// (idEmpleado, nombre, montoVendido)
        /// 
        /// Ordenado descendente según <c>montoVendido</c>
        /// </returns>
        public List<(int idEmpleado, string nombre, decimal montoVendido)
            > ObtenerVentasPorEmpleadoEntreFechas(DateTime inicio, DateTime fin)
        {
            var lista = new List<(int, string, decimal)>();

            using (var conn = new MySqlConnection("Server=localhost;Database=ventas;User=root;Password=root;"))
            {
                conn.Open();

                string sql = @"
    SELECT e.id AS idEmpleado, e.nombre AS nombre, IFNULL(SUM(v.total), 0) AS montoVendido
    FROM empleados e
    LEFT JOIN ventas v ON e.id = v.id_empleado
        AND DATE(v.fecha) BETWEEN @inicio AND @fin   
    GROUP BY e.id, e.nombre
    ORDER BY montoVendido DESC;
";


                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@inicio", inicio);
                    cmd.Parameters.AddWithValue("@fin", fin);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(
                                (
                                    reader.GetInt32("idEmpleado"),
                                    reader.GetString("nombre"),
                                    reader.GetDecimal("montoVendido")
                                )
                            );
                        }
                    }
                }
            }

            return lista;
        }


        /// <summary>
        /// Registra una venta mediante el Stored Procedure <c>spRegistrarVenta</c>.
        /// Convierte el carrito temporal a arreglos JSON para enviarlo a MySQL.
        /// 
        /// Procedimiento almacenado esperado en MySQL:
        ///   spRegistrarVenta(subtotal, iva, total, idsProductos JSON, cantidades JSON, precios JSON)
        /// </summary>
        /// <param name="v">Objeto Venta con montos ya calculados.</param>
        /// <param name="carrito">Carrito temporal con columnas: idProducto, cantidad, precioUnitario.</param>
        /// <returns>True si el SP se ejecutó correctamente.</returns>
        public bool RegistrarVentaConSP(Venta v, DataTable carrito)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();

                // Convertir carrito a JSON arrays (solo si el SP está usando JSON)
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

                // Llamar al SP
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
                MessageBox.Show("Error en transacción:\n" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Devuelve todas las ventas registradas en el sistema.
        /// 
        /// No modifica datos
        /// Solo lee las columnas fecha, subtotal, iva, total
        /// </summary>
        /// <returns>Lista de objetos <see cref="Venta"/>.</returns>
        public List<Venta> Listar()
        {
            var lista = new List<Venta>();

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(
                    "SELECT fecha, subtotal, iva, total FROM ventas;", conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var v = new Venta
                            {
                             
                              
                                fecha = reader.GetDateTime(reader.GetOrdinal("fecha")),
                            
                                subtotal = reader.GetDecimal(reader.GetOrdinal("subtotal")),
                                iva = reader.GetDecimal(reader.GetOrdinal("iva")),
                                total = reader.GetDecimal(reader.GetOrdinal("total"))
                            };

                            lista.Add(v);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar ventas:\n" + ex.Message,
                                "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }
    }
}

