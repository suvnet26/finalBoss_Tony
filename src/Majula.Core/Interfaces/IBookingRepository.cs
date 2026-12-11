using Majula.Core.Models;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Core.Interfaces;

public interface IBookingRepository
{
    public bool CreateBookingWithRoom( int guestId,    DateTime orderDate, 
                                            int roomId,     DateTime checkIn, 
                                            DateTime checkOut,  decimal pricePerNight);
    int AddRoomToBooking(int bookingId, 
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal PricePerNight);

    List<QR.GuestBooking> GetGuestBookings(int guestId);

    List<QR.BookedRoom> GetBookedRooms(int bookingId);

    public int CheckInRoom(int rTBId, DateTime actualCheckin, int statusId);

    List<QR.CheckedInRoom> GetCheckedInRooms();

    public bool CheckoutRoom(QR.CheckedInRoom room);

    public bool LeaveReview(QR.CheckedInRoom room, string reviewStr, int rating);

    public List<QR.GuestBooking> GetGuestAllBookings(int guestId);

    public decimal GetRatingScore();

    public List<QR.Review> GetLatestReviews();

    
}
