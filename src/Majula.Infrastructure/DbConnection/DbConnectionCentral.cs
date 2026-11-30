using System.Data;
using MySqlConnector;

namespace Majula.Infrastructure.DbConnection;

public class DbConnectionCentral
{
    private static string connectionString = File.ReadLines("../../connectionstring.txt").First();

    public IDbConnection CreateConnection()
    {
        IDbConnection connection = new MySqlConnection(connectionString);
        return connection;
    }
}
