using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;

namespace Majula.Infrastructure.Repositories;

public class RoomRepository : IRoomRepository
{
    private DbConnectionCentral db = new();

    public List<QueryRecords.AllRooms> GetAllRooms()
	{
		using IDbConnection connection = db.CreateConnection();
	
		List<QueryRecords.AllRooms> allRooms = connection.Query<QueryRecords.AllRooms>(
        """
        SELECT  Room.Number, RoomType.Name, RoomType.Description,
                RoomPrice.Price, Room.IsOperational
        FROM Room
        JOIN RoomType ON Room.RoomTypeId = RoomType.Id
        JOIN RoomPrice ON RoomPrice.RoomTypeId = RoomType.Id;
        """
        ).ToList();

        return allRooms;
	}
}
