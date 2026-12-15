
namespace Majula.Core.Models;


public class QueryRecords
{
    public record AllRooms(
    int Number, string Name,string Description, 
    decimal Price, bool IsOperational, int RoomId, int BookingStatus);

    public record BookedRooms(
    int RoomNumber, string RoomType, int BookingId, 
    string FName, string LName, int GuestId,
    DateTime BookedCheckIn, DateTime BookedCheckout,
    string StatusName, decimal PricePerNight);

    public record FreeRooms(
        int RoomId,
        int RoomNumber, 
        string RoomType,
        string Description,
        decimal ListPrice);

    public record GuestBooking(
        int BookingId, long BokadeRum, DateTime FirstCheckIn);

    public record BookedRoom(
        int RoomNumber, string Description, string Status,
        DateTime BookedCheckIn, DateTime BookedCheckout,
        decimal PricePerNight,
        int RTBId, int StatusId
    );

    public record CheckedInRoom(
        int RTBId, 
        int BookingId, 
        int RoomId,
        string FName, string LName,
        int RoomNumber,
        DateTime BookedCheckIn, DateTime BookedCheckout,
        DateTime ActualCheckIn,
        decimal PricePerNight,
        int StatusId,
        bool Member);

    public record RoomTypesWithPrice(
        int roomTypeId,
        string roomType,
        decimal CurrentPrice,
        string Description );

    public record Review(
        string FName,
        string LName,
        string Comment,
        int Rating,
        DateTime ReviewDate );

    public record DashBoardInfo(
        decimal AverageRating,
        List<Review> Reviews,
        int FreeRooms,
        int ExcpectedCheckIns
    );
}

