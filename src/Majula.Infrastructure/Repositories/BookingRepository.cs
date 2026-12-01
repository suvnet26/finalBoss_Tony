using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;

namespace Majula.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private DbConnectionCentral db = new();

    public bool MakeBooking(Guest guest)
    {
        //lite sql kod kod här då för en bokning 
        //Behöver egentligen bara guest.id här för bokningen
        //med guest.Id skapa en booking för att få fram nästa Id i kedjan
        //med booking id kan man sen skapa RTB 
        throw new NotImplementedException();
    }

    public decimal GetRoomPricePerNight(int bookingId,int roomNumber)
    {
        //Skall ändra denna just nu hårdkodad med korrekta uppgifter
        using IDbConnection connection = db.CreateConnection();
        decimal price = connection.QuerySingle<decimal>(
        """
        SELECT RoomToBooking.Price
        FROM RoomToBooking
        WHERE RoomToBooking.BookingId = 1 AND Room.Number = 303;
        """);

        return price;
    }

}
