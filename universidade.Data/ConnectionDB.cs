using Microsoft.Data.SqlClient;

namespace Universidade.Data;

public static class ConnectionDB
{
    public static string ConnectionString = "Data Source=179.108.107.183;User ID=interacao;Password=SqlServer@2026;TrustServerCertificate=True;Database=MatheusLopes";

    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }

}