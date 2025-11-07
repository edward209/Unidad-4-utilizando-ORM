using Microsoft.Data.SqlClient;

namespace AppVentasWinForms.Data
{
    public static class Conexion
    {
        // Cambia Data Source si no usas LocalDB.
        private static readonly string _cn =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=AppVentas_DB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cn);
        }
    }
}

