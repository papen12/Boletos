using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Boletos
{
    public class UserController
    {
        public bool VerificarUsuario(string usuario, string contrasena)
        {
            bool existe = false;

            try
            {
                ConexionDB.AbrirConexion();
                SqlConnection con = ConexionDB.ObtenerConexion();

                string query = "SELECT COUNT(*) FROM Usuario WHERE Usuario = @usuario AND Contrasena = @contrasena";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);

                    int resultado = (int)cmd.ExecuteScalar();
                    existe = resultado > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar usuario: " + ex.Message);
            }
            finally
            {
                ConexionDB.CerrarConexion();
            }

            return existe;
        }

        public bool CrearUsuario(string usuario, string contrasena)
        {
            bool creado = false;

            try
            {
                ConexionDB.AbrirConexion();
                SqlConnection con = ConexionDB.ObtenerConexion();

                string query = "INSERT INTO Usuario (Usuario, Contrasena) VALUES (@usuario, @contrasena)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contrasena);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    creado = filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear usuario: " + ex.Message);
            }
            finally
            {
                ConexionDB.CerrarConexion();
            }

            return creado;
        }
    }
}
