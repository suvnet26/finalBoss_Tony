using Majula.Core.Models;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Core.Interfaces;

public interface IRoomRepository
{
   /// <summary>
   /// Hämtar samtliga rum med dagens aktulla priser. 
   /// </summary>
   List<QR.AllRooms> GetAllRooms();


   /// <summary>
   /// Hämtar alla Rum som har bokning på sig
   /// under ett angivet sökintervall.
   /// Returnerar en list med funna rum.
   /// </summary>
   List<QR.BookedRooms> GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut);


   /// <summary>
   /// Hämtar alla rum som är lediga under angivet 
   /// sökintervall, samt visar priser sorterat på orderdate.
   /// Returnerar en list med funna rum
   /// </summary>
   List<QR.FreeRooms> GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut, DateTime orderDate);


   /// <summary>
   /// Sätter ett nytt pris, registreras från angivet datum samt
   /// att prishistoriken bevaras.
   /// </summary>
   bool SetRoomPrice(int roomTypeId, decimal price, DateTime startDate);


   /// <summary>
   /// Hämtar alla rumstyper med aktuella priser.
   /// </summary>
   List<QR.RoomTypesWithPrice> GetAllRoomTypesWithPrice();


   /// <summary>
   /// Registrerar ett nytt rum och returnerar antalet påverkade rader.
   /// </summary>
   int InsertNewRoom(int roomTypeId, int roomNumber);


   /// <summary>
   /// Uppdaterar rumstypens beskrivning, vilket påverkar samtliga rum av den typen.
   /// </summary>
   int UpdateDescription(int roomTypeId, string newDescription);


   /// <summary>
   /// Kollar om rummet har en aktiv bokning just nu.
   /// </summary>
   public bool HasActiveBookings(int roomNumber);


   /// <summary>
   /// Ändrar status för IsOperational som en strömbrytare av/på..
   /// </summary>   
   public bool ToggleRoomOperational(int roomNumber);
}