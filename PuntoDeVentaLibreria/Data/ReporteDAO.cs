using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace PuntoDeVentaLibreria.Data
{
    /// <summary>
    /// Objeto de acceso a datos (DAO) especializado en generar reportes de ventas
    /// relacionados a los libros/productos dentro del sistema de Punto de Venta.
    /// 
    /// Responsabilidades principales:
    /// - Consultar libros vendidos agrupados por mes y año.
    /// - Devolver resultados en formato <see cref="DataTable"/> para uso directo en UI o exportación.
    /// </summary>
    public class ReporteDAO
    {
        /// <summary>
        /// Cadena de conexión usada para conectarse al servidor MySQL local,
        /// específicamente a la base de datos `ventas`.
        /// </summary>
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;";

        #region Consultas de reportes

        /// <summary>
        /// Obtiene el listado de libros vendidos en un mes específico de un año dado.
        /// Los resultados son devueltos agrupados por producto y ordenados alfabéticamente por título.
        /// 
        /// Solo consulta datos, no actualiza stock ni modifica registros.
        ///  La eliminación de productos/empleados no afecta este reporte gracias a las llaves foráneas.
        /// </summary>
        /// <param name="mes">Número de mes (1–12).</param>
        /// <param name="anio">Año a consultar en formato 4 dígitos (ej: 2025).</param>
        /// <returns>
        /// <see cref="DataTable"/> con las columnas:
        /// isbn, titulo, descripcion, tipoPasta, costo, unidades_vendidas.
        /// </returns>
        /// <exception cref="MySqlException">Propaga excepciones si falla la conexión o la consulta SQL.</exception>
        public DataTable ObtenerLibrosVendidosPorMesAnio(int mes, int anio)
        {
            DataTable dt = new(); // Tabla temporal de resultados

            string query = @"
        SELECT 
            p.isbn,
            p.nombre AS titulo,
            p.descripcion,
            p.tipo_pasta AS tipoPasta,
            p.precio AS costo,
            SUM(dv.cantidad) AS unidades_vendidas
        FROM ventas v
        JOIN detalle_ventas dv ON v.idVenta = dv.idVenta
        JOIN productos p ON p.id = dv.idProducto
        WHERE MONTH(v.fecha) = @mes 
          AND YEAR(v.fecha) = @anio
        GROUP BY p.id, p.isbn, p.nombre, p.descripcion, p.tipo_pasta, p.precio
        ORDER BY p.nombre ASC;";

            try
            {
                using MySqlConnection con = new MySqlConnection(connectionString);
                using MySqlCommand cmd = new MySqlCommand(query, con);

                // Parámetros de filtro para evitar SQL Injection
                cmd.Parameters.AddWithValue("@mes", mes);
                cmd.Parameters.AddWithValue("@anio", anio);

                con.Open();

                using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt); // Llenar DataTable con los resultados del reporte

                return dt;
            }
            catch (MySqlException sqlEx)
            {
                // Es buena práctica hacer log de errores técnicos sin mostrarlos al usuario final
                Console.WriteLine($"[REPORTE-VENTAS] Error MySQL: {sqlEx.Message}");
                throw; // Relanzar para que el UI lo maneje si lo desea
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REPORTE-APP] Error inesperado: {ex.Message}");
                throw; // Permite depuración y manejo superior del error
            }
        }

        #endregion
    }
}



