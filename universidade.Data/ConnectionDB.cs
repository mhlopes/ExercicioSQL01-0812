using Microsoft.Data.SqlClient;

namespace Universidade.Data;

public static class ConnectionDB
{
    public static string ConnectionString = "Server=DESKTOP-HK40OTJ\\SQLEXPRESS;Database=exercicioUniversidade;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }

}
