using Majula.Core.Models;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Core.Interfaces;

public interface IBookingRepository
{
    /// <summary>
    /// MasterMetod med Transaction som skapar en bokning och sen lägger till ett
    /// rum till bokningen, skulle något faila så körs en Rollback 
    /// inget händer på Dbn och ett fel skickas tillbaka till användaren.
    /// Returnerar en Bool eller ett Exception kastas.
    /// </summary>
    bool CreateBookingWithRoom(int guestId, DateTime orderDate,
                                        int roomId, DateTime checkIn,
                                        DateTime checkOut, decimal pricePerNight);

    /// <summary>
    /// Metod för att addera ett rum till en existerande bokning
    /// Returnerar en bool.
    /// </summary>
    bool AddRoomToBooking(int bookingId,
    int roomId, DateTime checkIn, DateTime checkOut,
    decimal PricePerNight);

    /// <summary>
    /// Hämtar gästens bokningar som innehåller reserverade rum.
    /// Returnerar boknings-ID, antal reserverade rum och
    /// tidigaste planerade incheckningsdatum för dessa rum.
    /// </summary>
    List<QR.GuestBooking> GetGuestBookings(int guestId);

    /// <summary>
    /// Tar in ett bokningsId för att hämta hem alla rum 
    /// på bokningen.
    /// Returnerar en list Booked Rooms
    /// </summary>
    List<QR.BookedRoom> GetBookedRooms(int bookingId);

    /// <summary>
    /// Uppdaterar en rumsbokning med angiven incheckningstidpunkt
    /// och status utifrån rumsbokningens ID.
    /// Returnerar antalet påverkade rader.
    /// </summary>
    int CheckInRoom(int rTBId, DateTime actualCheckin, int statusId);

    /// <summary>
    /// Hämtar hem en lista med alla rum som har
    /// status CheckedIn.
    /// Returnerar List inCheckadeRum
    /// </summary>
    List<QR.CheckedInRoom> GetCheckedInRooms();


    /// <summary>
    /// Tar in ETT room ifrån listan med alla incheckade rum
    /// sätter RTB.status som utcheckad.
    /// Returnerar en bool.
    /// </summary>
    bool CheckoutRoom(QR.CheckedInRoom room, bool paid);


    /// <summary>
    /// Tar in ETT room ifrån listan med alla incheckade rum
    /// för att ha korrekt Booking.Id. Tar även in
    /// en review(string) och en rating (int).
    /// Sätts in i review.
    /// Returnerar en bool. 
    /// </summary>
    bool LeaveReview(QR.CheckedInRoom room, string reviewStr, int rating);


    /// <summary>
    /// Hämtar gästens samtliga bokningar oavsett status.
    /// Visar boknings-ID, antal bokade rum och
    /// tidigaste planerade incheckningsdatum per bokning.
    /// </summary>
    List<QR.GuestBooking> GetGuestAllBookings(int guestId);


    /// <summary>
    /// Hämtar hem ett medelvärde på alla Ratings i Review.
    /// </summary>
    decimal GetRatingScore();


    /// <summary>
    /// Hämtar hem en lista med de 20 senaste inlagda reviews.
    /// Returnerar en lista.
    /// </summary>
    List<QR.Review> GetLatestReviews();

    /// <summary>
    /// Anropar en stored procedure med fyra SELECT-frågor
    /// för att hämta information till receptionens dashboard.
    /// 1. Medelbetyg.
    /// 2. De 20 senaste recensionerna.
    /// 3. Antal lediga rum inatt.
    /// 4. Väntande incheckningar (inklusive försenade).
    ///
    /// Använder Dappers QueryMultiple() för att läsa resultaten
    /// i samma ordning som frågorna i proceduren.
    /// OBS! Ordningen är viktig.
    ///
    /// Samlar resultaten i ett gemensamt DashBoardInfo-record
    /// som sedan returneras.
    /// </summary>
    QR.DashBoardInfo DashBoardInfo();

    /// <summary>
    /// Kontrollerar så att rummet är korrekt utcheckat.
    /// </summary>
    public bool IsNotOccupied(int roomNumber);
}
