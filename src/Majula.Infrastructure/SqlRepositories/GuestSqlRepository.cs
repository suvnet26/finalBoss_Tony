using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;
using QR = Majula.Core.Models.QueryRecords;
using System.IO.Pipelines;
namespace Majula.Infrastructure.SqlRepositories;

public class GuestSqlRepository : IGuestRepository
{
	private DbConnectionCentral db = new();

	public int AddGuest(Guest newG)
	{	
		using IDbConnection connection = db.CreateConnection();
		connection.Open();
        string sqlQuery = """
        INSERT INTO Guest (FName,LName,Adress,Home,Email,Phone,Member)
        VALUES (@FName,@LName,@Adress,@Home,@Email,@Phone,@Member)
        """;
        connection.Execute(sqlQuery, newG);

		int guestId = connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
        return guestId;
	}

	public List<Guest> GetAllGuests()
	{
		using IDbConnection connection = db.CreateConnection();
	
		List<Guest> allG = connection.Query<Guest>(
		"""
		Call AllGuests;
		"""
		).ToList();

        return allG;
	}

	public Guest GetSingleGuest(int guestId)
	{
		using IDbConnection connection = db.CreateConnection();
		Guest guest = connection.QuerySingle<Guest>(
		"""
		SELECT * 
		FROM Guest
		WHERE Id = @guestId;
		""", new {guestId});
		return guest;
	}

	public bool GuestExist(int guestId)
	{
		using IDbConnection connection = db.CreateConnection();
		int isThereAGuest = connection.QuerySingle<int>(
		"""
		SELECT Count(*)
		FROM Guest
		WHERE Id = @guestId
		""",new {guestId}
		);
		if(isThereAGuest == 1)
			return true;
		else
			return false;
	}

	public List<Guest> SearchGuests(string search)

	{
		using IDbConnection connection = db.CreateConnection();

		List<Guest> foundGuests = connection.Query<Guest>(
		"""
		SELECT *
		FROM Guest
		WHERE Guest.FName LIKE @search OR Guest.LName LIKE @search;
		""", new {search = $"%{search}%"}
		).ToList();

		return foundGuests;
	}


}
