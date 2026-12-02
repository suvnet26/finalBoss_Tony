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

    public List<QueryRecords.GetBookedRoomsForPeriod> GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QueryRecords.GetBookedRoomsForPeriod> bookedRooms = connection.Query<QueryRecords.GetBookedRoomsForPeriod>(
            """
            SELECT Room.Number AS RoomNumber,RoomType.Name AS RoomType,Booking.Id AS BookingId, Guest.FName,Guest.LName,
            Guest.Id AS GuestId, RoomToBooking.BookedCheckIn, RoomToBooking.BookedCheckout,
            Status.Name AS StatusName, RoomToBooking.Price AS PricePerNight 
            FROM RoomToBooking
            JOIN Room ON RoomToBooking.RoomId = Room.Id
            JOIN Status On RoomToBooking.StatusId = Status.Id
            JOIN RoomType On RoomType.Id = Room.RoomTypeId
            JOIN Booking ON RoomToBooking.BookingId = Booking.Id
            JOIN Guest ON Booking.GuestId = Guest.Id
            WHERE RoomToBooking.BookedCheckIn < @checkOut AND RoomToBooking.BookedCheckout > @checkIn
            """,
            new {checkIn,checkOut}
        ).ToList();

        return bookedRooms;
    }

    public List<QueryRecords.GetFreeRoomsForPeriod>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QueryRecords.GetFreeRoomsForPeriod> freeRooms = connection.Query<QueryRecords.GetFreeRoomsForPeriod>(
        """
        SELECT Room.Id AS RoomId, Room.Number AS RoomNumber,RoomType.Name AS RoomType,RoomType.Description,RoomPrice.Price AS ListPrice
        FROM Room
        LEFT JOIN RoomToBooking ON RoomToBooking.RoomId = Room.Id AND RoomToBooking.BookedCheckIn < @checkOut AND RoomToBooking.BookedCheckout > @checkIn 
        JOIN RoomType ON Room.RoomTypeId = RoomType.Id
        JOIN RoomPrice ON RoomPrice.RoomTypeId = RoomType.Id
        WHERE RoomToBooking.RoomId IS NULL AND Room.IsOperational = 1
        Order BY Room.Number ASC;
        """, new{checkIn,checkOut}
        ).ToList();
      
        return freeRooms;
    }
}
