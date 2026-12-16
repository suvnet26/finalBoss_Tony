using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;
using QR = Majula.Core.Models.QueryRecords;
using System.ComponentModel;
namespace Majula.Infrastructure.SqlRepositories;

public class BookingSqlRepository : IBookingRepository
{
    private DbConnectionCentral db = new();


    public bool CreateBookingWithRoom(int guestId, DateTime orderDate,
                                        int roomId, DateTime checkIn,
                                        DateTime checkOut, decimal pricePerNight)
    {
        using IDbConnection connection = db.CreateConnection();
        connection.Open();

        using IDbTransaction bookingProcess = connection.BeginTransaction();

        int bookingId;
        int roomAdded;
        try
        {
            int booking = connection.Execute
            ("""
            INSERT INTO Booking (GuestId,OrderDate,Paid)
            VALUES (@guestId,@orderDate,0);
            """, new { guestId, orderDate }, bookingProcess
            );

            if (booking == 1)
            {
                bookingId = connection.QuerySingle<int>("SELECT LAST_INSERT_ID();", transaction: bookingProcess);

                roomAdded = connection.Execute(
                """  
                INSERT INTO     RoomToBooking (BookingId,RoomId,
                                BookedCheckIn,
                                BookedCheckout,
                                price,StatusId)
                VALUES (@bookingId,@roomId,@checkIn,@checkOut,@pricePerNight,1);
                """, new { bookingId, roomId, checkIn, checkOut, pricePerNight }, bookingProcess
                );

                if (roomAdded == 1)
                {
                    bookingProcess.Commit();
                    return true;
                }
                else
                {
                    bookingProcess.Rollback();
                    return false;
                }
            }
            else
            {
                bookingProcess.Rollback();
                return false;
            }
        }
        catch (Exception)
        {
            bookingProcess.Rollback();
            throw;
        }
    }


    public bool AddRoomToBooking(int bookingId,
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal pricePerNight)
    {
        using IDbConnection connection = db.CreateConnection();
        int roomAdded = connection.Execute(
        """  
        INSERT INTO     RoomToBooking (BookingId,RoomId,
                        BookedCheckIn,
                        BookedCheckout,
                        price,StatusId)
        VALUES (@bookingId,@roomId,@checkIn,@checkOut,@pricePerNight,1);
        """, new { bookingId, roomId, checkIn, checkOut, pricePerNight }
        );

        if (roomAdded == 1)
            return true;
        else
            return false;
    }


    public List<QR.GuestBooking> GetGuestBookings(int guestId)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.GuestBooking> bookingsForSingleGuests = connection.Query<QR.GuestBooking>(
        """
        SELECT  Booking.Id AS BookingId, 
                COUNT(RoomToBooking.Id) AS BokadeRum, 
                MIN(RoomToBooking.BookedCheckIn) AS FirstCheckIn 
        FROM    Booking
        JOIN    RoomToBooking ON RoomToBooking.BookingId = Booking.Id
        WHERE   Booking.GuestId = @guestId AND RoomToBooking.StatusId = 1
        GROUP   BY Booking.Id;
        """, new { guestId }
        ).ToList();

        return bookingsForSingleGuests;
    }


    public List<QR.BookedRoom> GetBookedRooms(int bookingId)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.BookedRoom> bookedRooms = connection.Query<QR.BookedRoom>
        (
        """
        SELECT  Room.Number AS RoomNumber,
                RoomType.Description,
                Status.Name AS Status,
                RoomToBooking.BookedCheckIn, 
                RoomToBooking.BookedCheckout, 
                RoomToBooking.Price AS PricePerNight,
                RoomToBooking.Id AS RTBId, 
                RoomToBooking.StatusId
        FROM    RoomToBooking
        JOIN    Status ON Status.Id = RoomToBooking.StatusId
        JOIN    Room ON Room.Id = RoomToBooking.RoomId
        JOIN    RoomType ON RoomType.Id = Room.RoomTypeId
        WHERE   RoomToBooking.BookingId = @bookingId;
        """, new { bookingId }
        ).ToList();

        return bookedRooms;
    }


    public int CheckInRoom(int rTBId, DateTime actualCheckin, int statusId)
    {
        using IDbConnection connection = db.CreateConnection();

        int checkinRows = connection.Execute
        ("""
        UPDATE  RoomToBooking
        SET     RoomToBooking.ActualCheckIn = @actualCheckin, 
                RoomToBooking.StatusId = @statusId
        WHERE   RoomToBooking.Id = @rTBId;
        """, new { rTBId, actualCheckin, statusId }
        );

        return checkinRows;
    }


    public List<QR.CheckedInRoom> GetCheckedInRooms()
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.CheckedInRoom> allCheckedInRooms = connection.Query<QueryRecords.CheckedInRoom>
        (
            """
            SELECT  RoomToBooking.Id AS RTBId, 
                    RoomToBooking.BookingId, 
                    RoomToBooking.RoomId, 
                    Guest.FName, Guest.LName, 
                    Room.Number AS RoomNumber, 
                    RoomToBooking.BookedCheckIn, 
                    RoomToBooking.BookedCheckout, 
                    RoomToBooking.ActualCheckIn, 
                    RoomToBooking.Price AS PricePerNight,
                    RoomToBooking.StatusId,
                    Guest.Member
            FROM    RoomToBooking
            JOIN    Booking On Booking.Id = RoomToBooking.BookingId
            JOIN    Guest ON Guest.Id = Booking.GuestId
            JOIN    Room ON Room.Id = RoomToBooking.RoomId
            WHERE   StatusId = 2
            ORDER BY BookedCheckout ASC;
            """
        ).ToList();

        return allCheckedInRooms;
    }


    public bool CheckoutRoom(QR.CheckedInRoom room, bool paid)
    {
        using IDbConnection connection = db.CreateConnection();
        int RTBId = room.RTBId;
        DateTime actualCheckOut = DateTime.Today;

        int checkedOut = connection.Execute
        (
            """
            UPDATE  RoomToBooking
            JOIN    Booking ON Booking.Id = RoomToBooking.BookingId
            SET     StatusId = 3,  
                    ActualCheckOut = @ActualCheckOut, Paid = @paid
            WHERE   RoomToBooking.Id = @RTBId AND RoomToBooking.StatusId = 2;
            """, new { RTBId, actualCheckOut, paid }
        );

        if (checkedOut != 0)
            return true;
        else
            return false;
    }


    public bool LeaveReview(QR.CheckedInRoom room, string reviewStr, int rating)

    {
        using IDbConnection connection = db.CreateConnection();

        int bookingId = room.BookingId;
        DateTime reviewDate = room.BookedCheckout;
        int reviewMade = connection.Execute
        (
            """
            INSERT INTO Review (BookingId,Comment,Rating,ReviewDate)
            VALUES (@bookingId, @reviewStr, @rating , @reviewDate)
            """, new { bookingId, reviewStr, rating, reviewDate }
        );

        if (reviewMade == 1)
            return true;
        else
            return false;
    }


    public List<QR.GuestBooking> GetGuestAllBookings(int guestId)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.GuestBooking> bookingsForSingleGuests = connection.Query<QR.GuestBooking>(
        """
        SELECT  Booking.Id AS BookingId, 
                COUNT(RoomToBooking.Id) AS BokadeRum, 
                MIN(RoomToBooking.BookedCheckIn) AS FirstCheckIn 
        FROM    Booking
        JOIN    RoomToBooking ON RoomToBooking.BookingId = Booking.Id
        WHERE   Booking.GuestId = @guestId 
        GROUP   BY Booking.Id;
        """, new { guestId }
        ).ToList();

        return bookingsForSingleGuests;
    }


    public decimal GetRatingScore()
    {
        using IDbConnection connection = db.CreateConnection();

        decimal? avgRating = connection.QuerySingle<decimal?>(
        """
        SELECT AVG (Review.Rating) AS Medelbetyg
        FROM Review;
        """);

        if (avgRating == null)
            return 0;
        else
            return avgRating.Value;
    }


    public List<QR.Review> GetLatestReviews()
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.Review> reviews = connection.Query<QR.Review>(
        """
        SELECT Guest.FName, Guest.LName, Review.Comment, Review.Rating, Review.ReviewDate
        FROM Guest
        JOIN Booking On Booking.GuestId = Guest.Id
        JOIN Review On Review.BookingId = Booking.Id
        ORDER BY  ReviewDate DESC, Review.BookingId DESC 
        LIMIT 20;
        """
        ).ToList();

        return reviews;
    }

    public QR.DashBoardInfo DashBoardInfo()
    {
        using IDbConnection connection = db.CreateConnection();
        var result = connection.QueryMultiple("GetReceptionDashboard", commandType: CommandType.StoredProcedure);

        decimal averageR = result.ReadSingle<decimal>();
        List<QR.Review> reviews = result.Read<QR.Review>().ToList();
        int freeRooms = result.ReadSingle<int>();
        int excpectedCheckIns = result.ReadSingle<int>();

        QR.DashBoardInfo dasboard = new(averageR, reviews, freeRooms, excpectedCheckIns);

        return dasboard;
    }

    public bool IsNotOccupied(int roomNumber)
    {
        using IDbConnection connection = db.CreateConnection();

        int isOccupied = connection.QuerySingle<int>(
        """
        SELECT Count(*)
        FROM RoomToBooking
        JOIN Room ON Room.Id = RoomToBooking.RoomId
        WHERE StatusId = 2 AND Number = @roomNumber;
        """, new {roomNumber}  
        );

        if(isOccupied == 0)
            return true;
        else
            return false;
    }
}
