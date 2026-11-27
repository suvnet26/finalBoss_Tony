using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interface;

namespace Majula.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
	
	private DbConnectionCentral db = new();
	
    //skall lösas .......
	private readonly List<Customer> _customers = new();

	public bool AddCustomer(Customer newC)
	{	
		using IDbConnection connection = db.CreateConnection();
        // var newCInfo = new { newC.FName, newC.LName, newC.Adress, newC.Home,newC.Email, newC.Phone,newC.Member };
        string sqlQuery = """
        INSERT INTO Customer (FName,LName,Adress,Home,Email,Phone,Member)
        VALUES (@FName,@LName,@Adress,@Home,@Email,@Phone,@Member)
        """;
        int row = connection.Execute(sqlQuery, newC);

		if (row == 1)
			return true;
		else
			return false;
	}

	public List<Customer> GetCustomers()
	{
		using IDbConnection connection = db.CreateConnection();
	
		List<Customer> allC = connection.Query<Customer>(
		"""
		SELECT Id,FName,LName,Adress,Home,Email,Phone,Member
		FROM Customer
		ORDER BY Id Asc
		"""
		).ToList();

        return allC;
	}

}
