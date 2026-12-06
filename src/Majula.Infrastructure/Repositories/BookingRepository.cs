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
        connection.Open();
        int booking = connection.Execute
        ("""
        INSERT INTO Booking (GuestId,OrderDate,Paid)
        VALUES (@guestId,@orderDate,0);
        """, new {guestId,orderDate }
        );

        if(booking == 1)
        {
            int bookingId = connection.QuerySingle<int>("SELECT LAST_INSERT_ID();");
            return bookingId;
        } 
        else
            return 0;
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

    public int AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal pricePerNight)
    {
        using IDbConnection connection = db.CreateConnection();
        int roomAdded = connection.Execute(
        """  
        INSERT INTO RoomToBooking (BookingId,RoomId,
        BookedCheckIn,BookedCheckout,price,StatusId)
        VALUES (@bookingId,@roomId,@checkIn,@checkOut,@pricePerNight,1);
        """,new {bookingId,roomId,checkIn,checkOut,pricePerNight}  
        );

        return roomAdded;
    }

    public List<QueryRecords.BookingsForSingleGuest> GetBookingsByGuestId(int guestId)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QueryRecords.BookingsForSingleGuest> bookingsForSingleGuests = connection.Query<QueryRecords.BookingsForSingleGuest>(
        """
        SELECT Booking.Id AS BookingId, COUNT(RoomToBooking.Id) AS BokadeRum, MIN(RoomToBooking.BookedCheckIn) AS FirstCheckIn 
        FROM Booking
        JOIN RoomToBooking ON RoomToBooking.BookingId = Booking.Id
        WHERE Booking.GuestId = @guestId
        GROUP BY Booking.Id;
        """, new {guestId}    
        ).ToList();

        return bookingsForSingleGuests;
    }

    public List<QueryRecords.SingleRoomsInRoomToBooking> GetAllRoomsInSingleBooking(int bookingId)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QueryRecords.SingleRoomsInRoomToBooking> allRoomsInSinleBooking = connection.Query<QueryRecords.SingleRoomsInRoomToBooking>
        (
        """
        SELECT Room.Number AS RoomNumber,RoomType.Description,Status.Name AS Status,
        RoomToBooking.BookedCheckIn, RoomToBooking.BookedCheckout, 
        RoomToBooking.Price AS PricePerNight,
        RoomToBooking.Id AS RTBId, RoomToBooking.StatusId
        FROM RoomToBooking
        JOIN Status ON Status.Id = RoomToBooking.StatusId
        JOIN Room ON Room.Id = RoomToBooking.RoomId
        JOIN RoomType ON RoomType.Id = Room.RoomTypeId
        WHERE RoomToBooking.BookingId = 11;
        """, new {bookingId}
        ).ToList();

        return allRoomsInSinleBooking;
    }

    public int CheckInSingleRoom(int rTBId, DateTime actualCheckin, int statusId)
    {
        using IDbConnection connection = db.CreateConnection();

        int checkinRows = connection.Execute
        ("""
        UPDATE RoomToBooking
        SET RoomToBooking.ActualCheckIn = @actualCheckin , RoomToBooking.StatusId = @statusId
        WHERE  RoomToBooking.Id = @rTBId;
        """, new {rTBId, actualCheckin, statusId}
        );

        return checkinRows;
    }





    

}
