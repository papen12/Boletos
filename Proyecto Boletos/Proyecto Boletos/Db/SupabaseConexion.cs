using Npgsql;
using System.Data;

namespace Proyecto_Boletos.Db
{
    /*
     https://www.weweb.io/blog/supabase-connection-string-guide-ports-pooling 
        LA CONEXION TIENE QUE HACERSE CON LA CADENA DE POOLING USANDO POSTGRES NATIVO
     */
    public static class SupabaseConexion
    {
        private static readonly string connectionString =
            "Host=db.TU-PROYECTO.supabase.co;" +
            "Port=5432;" +
            "Database=postgres;" +
            "Username=postgres;" +
            "Password=TU_PASSWORD;" +
            "SSL Mode=Require;" +
            "Trust Server Certificate=true;" +
            "Pooling=true;" +
            "MinPoolSize=5;" +
            "MaxPoolSize=100;" +
            "Timeout=15;" +
            "CommandTimeout=60;";

        public static NpgsqlConnection ObtenerConexion()
        {
            return new NpgsqlConnection(connectionString);
        }

        public static bool ProbarConexion()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    conexion.Open();
                    return conexion.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}