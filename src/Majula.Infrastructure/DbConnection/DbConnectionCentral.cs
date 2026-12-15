using System.Data;
using MySqlConnector;

namespace Majula.Infrastructure.DbConnection;

internal class DbConnectionCentral
{
    private static string connectionString = File.ReadLines("../../connectionstring.txt").First();

    internal IDbConnection CreateConnection()
    {
        IDbConnection connection = new MySqlConnection(connectionString);
        return connection;
    }
}
