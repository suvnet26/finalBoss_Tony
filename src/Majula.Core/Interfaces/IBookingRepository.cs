using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IBookingRepository
{
    int MakeBookingOnDb(int guestId, DateTime orderDate);

    int AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal PricePerNight);

    List<QueryRecords.GuestBooking> GetGuestBookings(int guestId);

    List<QueryRecords.BookedRoom> GetBookedRooms(int bookingId);

    public int CheckInRoom(int rTBId, DateTime actualCheckin, int statusId);

    List<QueryRecords.CheckedInRoom> GetCheckedInRooms();

    public bool CheckoutRoom(QueryRecords.CheckedInRoom room);

    public bool LeaveReview(QueryRecords.CheckedInRoom room, string reviewStr, int rating);
}


