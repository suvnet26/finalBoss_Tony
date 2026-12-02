using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;

namespace Majula.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private DbConnectionCentral db = new();

    public int MakeBookingOnDb(int guestId,DateTime orderDate)
    {
        using IDbConnection connection = db.CreateConnection();
        int booking = connection.Execute
        ("""
        INSERT INTO Booking (GuestId,OrderDate,Paid)
        VALUES (@guestId,@orderDate,'0');
        """, new {guestId,orderDate }
        );

        int bookingId = connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
         
        return bookingId;
    }

    public decimal GetRoomPricePerNight(int bookingId,int roomNumber)
    {
        using IDbConnection connection = db.CreateConnection();
        decimal price = connection.QuerySingle<decimal>(
        """
        SELECT RoomToBooking.Price
        FROM RoomToBooking
        WHERE RoomToBooking.BookingId = @bookingId AND Room.Number = @roomNumber;
        """,new {bookingId,roomNumber});

        return price;
    }

}
