using System;
using System.Text;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using PuntoDeVentaLibreria.Models;

namespace PuntoDeVentaLibreria.Forms
{


    /// <summary>
    /// Formulario encargado de autenticar usuarios en el sistema POS de la librería.
    /// 
    /// Funciones:
    /// - Validar que usuario y contraseña no estén vacíos.
    /// - Comparar la contraseña ingresada contra el hash almacenado (SHA-256) en MySQL.
    /// - Detectar automáticamente si el usuario existe antes de comparar contraseñas.
    /// 
    /// Seguridad de negocio:
    /// No permite acceso sin credenciales completas.
    /// No altera información de ventas históricas.
    /// MySQL protege integridad de datos mediante Foreign Keys y constraints externos.
    /// </summary>
    public partial class FormLogin : Form
    {
        /// <summary>
        /// ID del empleado actualmente autenticado en la sesión de la aplicación.
        /// </summary>
        public static int IdEmpleadoLogueado;
        /// <summary>
        /// Clave única del empleado actualmente autenticado en la sesión.
        /// Se usa como nombre de usuario en consultas internas y auditoría.
        /// </summary>
        public static string ClaveEmpleadoLogueado;
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;";

        public FormLogin()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Genera un hash SHA-256 a partir de un texto plano para validación con MySQL.
        /// Si el texto está vacío o contiene solo espacios, muestra aviso
        /// </summary>
        /// <param name="texto">Texto (contraseña en plano) a convertir a hash.</param>
        /// <returns>Hash hexadecimal SHA-256 si es válido, o cadena vacía si falló validación.</returns>
        private string GenerarHashSHA256(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                MessageBox.Show("La contraseña no puede estar vacía.", "Validación de Contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "";
            }

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Evento del botón Iniciar Sesión.
        /// 
        /// Flujo
        /// 1. Validar campos no vacíos
        /// 2. Consultar usuario en MySQL
        /// 3. Comparar hashes de contraseña
        /// 4. Abrir el formulario principal según rol
        /// </summary>
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // --- Validaciones de usuario ---
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Debe ingresar un usuario.", "Validación Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            // --- Validaciones de contraseña ---
            if (string.IsNullOrWhiteSpace(txtcontrasena.Text))
            {
                MessageBox.Show("Debe ingresar una contraseña.", "Validación Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcontrasena.Focus();
                return;
            }

            try
            {
                using (var conn = new MySqlConnection("Server=localhost;Port=3306;Database=ventas;Uid=root;Pwd=root;"))
                {
                    conn.Open();

                    string sql = @"SELECT id, clave, nombre, contraseña, tipo_usuario
                           FROM empleados
                           WHERE clave = @usuario;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@usuario", MySqlDbType.VarChar).Value = txtUsuario.Text.Trim();

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("El usuario no existe en el sistema.", "Login Fallido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string hashBD = reader["contraseña"].ToString();
                            string hashInput = GenerarHashSHA256(txtcontrasena.Text.Trim());

                            if (hashBD != hashInput)
                            {
                                MessageBox.Show("Contraseña incorrecta.", "Login Fallido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string rol = reader["tipo_usuario"].ToString();


                            IdEmpleadoLogueado = Convert.ToInt32(reader["id"]);
                            ClaveEmpleadoLogueado = reader["clave"].ToString();

                            var principal = new FormPrincipal(rol);
                            principal.Show();
                            this.Hide();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión:\n" + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

