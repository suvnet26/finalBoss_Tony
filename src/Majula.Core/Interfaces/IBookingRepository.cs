using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IBookingRepository
{
    int MakeBookingOnDb(int guestId, DateTime orderDate);

    int AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal PricePerNight);

    List<QueryRecords.BookingsForSingleGuest> GetBookingsByGuestId(int guestId);

    List<QueryRecords.SingleRoomsInRoomToBooking> GetAllRoomsInSingleBooking(int bookingId);

    public int CheckInSingleRoom(int rTBId, DateTime actualCheckin, int statusId);
}


