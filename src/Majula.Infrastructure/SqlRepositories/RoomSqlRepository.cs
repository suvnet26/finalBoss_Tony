using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Infrastructure.SqlRepositories;

public class RoomSqlRepository : IRoomRepository
{
    private DbConnectionCentral db = new();

    public List<QR.AllRooms> GetAllRooms()
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.AllRooms> allRooms = connection.Query<QR.AllRooms>(
        """
        SELECT  Room.Number, 
        RoomType.Name, 
        RoomType.Description,
        RoomPrice.Price, 
        Room.IsOperational,
        Room.Id AS RoomId,
        COALESCE(RoomToBooking.StatusId, 0) AS BookingStatus
        FROM Room
        LEFT JOIN RoomToBooking ON RoomToBooking.RoomId = Room.Id
        AND (RoomToBooking.StatusId = 2
        OR (
            RoomToBooking.StatusId = 1
            AND RoomToBooking.BookedCheckIn <= CURDATE()
            AND RoomToBooking.BookedCheckout > CURDATE()
            )
        )
        JOIN RoomType ON Room.RoomTypeId = RoomType.Id
        JOIN RoomPrice ON RoomPrice.RoomTypeId = RoomType.Id
        WHERE RoomPrice.StartDate = (   SELECT MAX(StartDate)
                                        FROM RoomPrice
                                        WHERE StartDate <= CURDATE()
                                        AND RoomTypeId = RoomType.Id)   
        Order by Room.Number ASC ;
        """
        ).ToList();

        return allRooms;
    }

    public List<QR.BookedRooms> GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut)
    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.BookedRooms> bookedRooms = connection.Query<QR.BookedRooms>(
            """
            SELECT  Room.Number AS RoomNumber,
                    RoomType.Name AS RoomType,
                    Booking.Id AS BookingId, 
                    Guest.FName,Guest.LName,
                    Guest.Id AS GuestId, 
                    RoomToBooking.BookedCheckIn, 
                    RoomToBooking.BookedCheckout,
                    Status.Name AS StatusName, 
                    RoomToBooking.Price AS PricePerNight 
            FROM RoomToBooking
            JOIN Room ON RoomToBooking.RoomId = Room.Id
            JOIN Status On RoomToBooking.StatusId = Status.Id
            JOIN RoomType On RoomType.Id = Room.RoomTypeId
            JOIN Booking ON RoomToBooking.BookingId = Booking.Id
            JOIN Guest ON Booking.GuestId = Guest.Id
            WHERE RoomToBooking.BookedCheckIn < @checkOut AND RoomToBooking.BookedCheckout > @checkIn
            """,
            new { checkIn, checkOut }
        ).ToList();

        return bookedRooms;
    }

    public List<QR.FreeRooms> GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut, DateTime orderDate)

    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.FreeRooms> freeRooms = connection.Query<QR.FreeRooms>(
        """
        SELECT  Room.Id AS RoomId, 
                Room.Number AS RoomNumber,
                RoomType.Name AS RoomType,
                RoomType.Description,
                RoomPrice.Price AS ListPrice
        FROM    Room
        LEFT    JOIN RoomToBooking ON RoomToBooking.RoomId = Room.Id 
        AND RoomToBooking.BookedCheckIn < @checkOut 
        AND RoomToBooking.BookedCheckout > @checkIn
        AND RoomToBooking.StatusId IN (1,2)  
        JOIN    RoomType ON Room.RoomTypeId = RoomType.Id
        JOIN    RoomPrice ON RoomPrice.RoomTypeId = RoomType.Id
        WHERE   RoomToBooking.RoomId IS NULL AND Room.IsOperational = 1 
                AND RoomPrice.StartDate = ( SELECT MAX(StartDate)
                                            FROM RoomPrice
                                            WHERE StartDate <= @orderDate
                                            AND RoomTypeId = RoomType.Id)    
        Order BY Room.Number ASC;
        """, new { checkIn, checkOut, orderDate }
        ).ToList();

        return freeRooms;
    }

    public bool SetRoomPrice(int roomTypeId, decimal price, DateTime startDate)

    {
        using IDbConnection connection = db.CreateConnection();

        int newPrice = connection.Execute(
        """
        INSERT INTO RoomPrice (RoomTypeId,Price,StartDate)
        VALUES (@roomTypeId,@price,@startDate);
        """, new { roomTypeId, price, startDate }
        );

        if (newPrice == 1)
            return true;
        else
            return false;
    }

    public List<QR.RoomTypesWithPrice> GetAllRoomTypesWithPrice()

    {
        using IDbConnection connection = db.CreateConnection();

        List<QR.RoomTypesWithPrice> allTypes = connection.Query<QR.RoomTypesWithPrice>(
        """
        SELECT  RoomType.Id AS roomTypeId,
                RoomType.Name AS roomType, 
                RoomPrice.Price AS CurrentPrice,
                RoomType.Description
        FROM RoomType
        JOIN RoomPrice ON RoomPrice.RoomTypeId = RoomType.Id
        WHERE RoomPrice.StartDate = 
                        (SELECT MAX(StartDate)
                        FROM RoomPrice
                        WHERE StartDate <= CURDATE()
                        AND RoomTypeId = RoomType.Id)
        ORDER BY RoomType.Id ASC ;
        """
        ).ToList();

        return allTypes;

    }

    public int InsertNewRoom(int roomTypeId, int roomNumber)
    {
        using IDbConnection connection = db.CreateConnection();
        int insertComplete = connection.Execute(
        """
        INSERT INTO Room (Number, RoomTypeId, IsOperational)
        SELECT @roomNumber, @RoomTypeId, 1
        WHERE NOT EXISTS (
        SELECT 1
        FROM Room
        WHERE Number = @roomNumber );
        """, new { roomTypeId, roomNumber }
        );

        return insertComplete;
    }

    public int UpdateDescription(int roomTypeId, string newDescription)

    {
        using IDbConnection connection = db.CreateConnection();
        int updateRows = connection.Execute(
        """
        UPDATE RoomType
        SET Description = @newDescription
        WHERE RoomType.Id = @roomTypeId;
        """, new { roomTypeId, newDescription }
        );

        return updateRows;
    }

    public bool HasActiveBookings(int roomNumber)
    {
        using IDbConnection connection = db.CreateConnection();

        int activeBooking = connection.QuerySingle<int>(
        """
        SELECT  Count(*)
        FROM    Room
        JOIN    RoomToBooking ON RoomToBooking.RoomId = Room.Id
        WHERE   RoomToBooking.StatusId IN (1,2) 
                AND Room.Number = @roomNumber;
        """, new {roomNumber}
        );

        if (activeBooking != 0)
            return true;
        else
            return false;
    }

    public bool ToggleRoomOperational(int roomNumber)
    {
        using IDbConnection connection = db.CreateConnection();

        int affectedRows = connection.Execute(
            """
            UPDATE Room
            SET IsOperational = NOT IsOperational
            WHERE Number = @roomNumber;
            """, new {roomNumber}
        );

        if(affectedRows == 1)
            return true;
        else    
            return false;
    }
}
