

namespace Majula.Core.Models;

public class QueryRecords
{
    public record AllRooms(
    int Number, string Name,string Description, 
    decimal Price, bool IsOperational);

    public record GetBookedRoomsForPeriod(
    int RoomNumber, string RoomType, int BookingId, 
    string FName, string LName, int GuestId,
    DateTime BookedCheckIn, DateTime BookedCheckout,
    string StatusName, decimal PricePerNight);

    public record GetFreeRoomsForPeriod(
        int RoomId,int RoomNumber, 
        string RoomType,
        string Description,
        decimal ListPrice);
}
