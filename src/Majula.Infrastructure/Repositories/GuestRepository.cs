using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interface;

namespace Majula.Infrastructure.Repositories;

public class CustomerRepository : IGuestRepository
{
	
	private DbConnectionCentral db = new();
	
    //skall lösas .......
	private readonly List<Guest> _guests = new();

	public bool AddGuest(Guest newG)
	{	
		using IDbConnection connection = db.CreateConnection();
        // var newCInfo = new { newC.FName, newC.LName, newC.Adress, newC.Home,newC.Email, newC.Phone,newC.Member };
        string sqlQuery = """
        INSERT INTO Customer (FName,LName,Adress,Home,Email,Phone,Member)
        VALUES (@FName,@LName,@Adress,@Home,@Email,@Phone,@Member)
        """;
        int row = connection.Execute(sqlQuery, newG);

		if (row == 1)
			return true;
		else
			return false;
	}

	public List<Guest> GetGuests()
	{
		using IDbConnection connection = db.CreateConnection();
	
		List<Guest> allC = connection.Query<Guest>(
		"""
		SELECT Id,FName,LName,Adress,Home,Email,Phone,Member
		FROM Customer
		ORDER BY Id Asc
		"""
		).ToList();

        return allC;
	}

}
