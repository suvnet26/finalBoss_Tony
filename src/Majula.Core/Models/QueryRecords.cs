

namespace Majula.Core.Models;

public class QueryRecords
{
    public record AllRooms(
    int Number, string Name,string Description, 
    decimal Price, bool IsOperational);

    public record BookedRooms(
    int RoomNumber, string RoomType, int BookingId, 
    string FName, string LName, int GuestId,
    DateTime BookedCheckIn, DateTime BookedCheckout,
    string StatusName, decimal PricePerNight);

    public record FreeRooms(
        int RoomId,int RoomNumber, 
        string RoomType,
        string Description,
        decimal ListPrice);

    public record BookingsForSingleGuest(
        int BookingId, long BokadeRum, DateTime FirstCheckIn);

    public record SingleRoomsInRoomToBooking(
        int RoomNumber, string Description, string Status,
        DateTime BookedCheckIn, DateTime BookedCheckout,
        decimal PricePerNight,
        int RTBId, int StatusId
    );
}
