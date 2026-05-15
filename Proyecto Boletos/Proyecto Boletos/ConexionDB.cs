using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Boletos
{
    public static class ConexionDB
    {
        private static readonly string _connectionString =
            "Server=TU_SERVIDOR;Database=TU_BASE_DE_DATOS;User Id=TU_USUARIO;Password=TU_PASSWORD;";

        private static SqlConnection _conexion;

        public static SqlConnection ObtenerConexion()
        {
            if (_conexion == null)
            {
                _conexion = new SqlConnection(_connectionString);
            }
            return _conexion;
        }

        public static void AbrirConexion()
        {
            if (_conexion == null)
            {
                _conexion = new SqlConnection(_connectionString);
            }

            if (_conexion.State == System.Data.ConnectionState.Closed)
            {
                _conexion.Open();
            }
        }

        public static void CerrarConexion()
        {
            if (_conexion != null && _conexion.State == System.Data.ConnectionState.Open)
            {
                _conexion.Close();
            }
        }
    }
}
