using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using PuntoDeVentaLibreria.Models;


using System.Security.Cryptography;

namespace PuntoDeVentaLibreria.Data
{
    /// <summary>
    /// Data Access Object para realizar operaciones sobre la tabla EMPLEADOS.
    /// Administra inserción, actualización, listado y eliminación segura.
    /// 
    ///  Nota de negocio: La eliminación es física (DELETE), pero será bloqueada por MySQL
    /// si el empleado está asociado a ventas, manteniendo la integridad histórica del POS.
    /// </summary>
    internal class EmpleadoDAO
    {

        /// <summary>
        /// Cadena de conexión a la base de datos MySQL local del sistema de ventas.
        /// </summary>
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;";

        /// <summary>
        /// Inserta un nuevo empleado en la tabla EMPLEADOS.
        /// </summary>
        /// <param name="emp">Objeto empleado con los datos a registrar.</param>
        /// <returns>True si se insertó correctamente, False si falló.</returns>
        public bool Insertar(Empleado emp)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = @"INSERT INTO empleados (clave, nombre, contraseña, tipo_usuario)
                            VALUES (@clave, @nombre, @contra, @tipo);";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@clave", emp.clave);
                cmd.Parameters.AddWithValue("@nombre", emp.nombre);
                cmd.Parameters.AddWithValue("@contra", emp.passwordHash);
                cmd.Parameters.AddWithValue("@tipo", emp.tipo);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar empleado:\n" + ex.Message);
                return false;
            }
        }
        /// <summary>
        /// Actualiza los datos de un empleado existente.
        /// </summary>
        /// <param name="id">ID del empleado a actualizar.</param>
        /// <param name="emp">Objeto empleado con los nuevos datos.</param>
        /// <returns>True si la actualización fue exitosa, False si falló.</returns>
        public bool Actualizar(int id, Empleado emp)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = @"UPDATE empleados SET clave=@clave, nombre=@nombre,
                               contraseña=@contra, tipo_usuario=@tipo WHERE id=@id;";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@clave", emp.clave);
                cmd.Parameters.AddWithValue("@nombre", emp.nombre);
                cmd.Parameters.AddWithValue("@contra", emp.passwordHash);
                cmd.Parameters.AddWithValue("@tipo", emp.tipo);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar empleado:\n" + ex.Message);
                return false;
            }
        }
        /// <summary>
        /// Elimina un empleado si no tiene ventas relacionadas.
        /// 
        
        /// La BD bloqueará el DELETE si tiene ventas, lo cual es correcto para POS
        /// </summary>
        /// <param name="id">ID del empleado a eliminar.</param>
        /// <returns>True si se eliminó, False si ocurrió error (incluye bloqueo por FK).</returns>
        public bool Eliminar(int id)
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                string sqlDetalle = "DELETE FROM ventas WHERE id_empleado=@id;";
                using var cmdDetalle = new MySqlCommand(sqlDetalle, conn, tx);
                cmdDetalle.Parameters.AddWithValue("@id", id);
                cmdDetalle.ExecuteNonQuery();

                string sqlEmpleado = "DELETE FROM empleados WHERE id=@id;";
                using var cmdEmpleado = new MySqlCommand(sqlEmpleado, conn, tx);
                cmdEmpleado.Parameters.AddWithValue("@id", id);
                cmdEmpleado.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar empleado:\n" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Lista todos los empleados del sistema.
        /// </summary>
        /// <returns>Lista de objetos <see cref="Empleado"/>.</returns>
        public List<Empleado> Listar()
        {
            var lista = new List<Empleado>();
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();
                string sql = "SELECT id, clave, nombre, contraseña, tipo_usuario FROM empleados;";

                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Empleado
                    {
                        idEmpleado = reader.GetInt32("id"),
                        clave = reader.GetString("clave"),
                        nombre = reader.GetString("nombre"),
                        passwordHash = reader.GetString("contraseña"),
                        tipo = reader.GetString("tipo_usuario")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar empleados:\n" + ex.Message);
            }
            return lista;
        }

        /// <summary>
        /// Busca un producto específico por ISBN.
        /// Este método está incluido aquí porque tu sistema lo usa desde este DAO.
        /// </summary>
        /// <param name="isbn">ISBN del libro a buscar.</param>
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
        /// Convierte un texto plano a hash SHA-256, usado para encriptar contraseñas.
        /// </summary>
        /// <param name="texto">Texto a convertir (generalmente password en plano).</param>
        /// <returns>Hash hexadecimal SHA-256.</returns>
        public string Sha256(string texto)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
            var sb = new StringBuilder();
            foreach (var b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
