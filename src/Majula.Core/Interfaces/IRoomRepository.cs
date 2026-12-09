using Majula.Core.Models;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Core.Interfaces;

public interface IRoomRepository
{
   List<QR.AllRooms> GetAllRooms();

   List<QR.BookedRooms>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut);

   List<QR.FreeRooms>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut, DateTime orderDate);

   public bool SetRoomPrice(int roomTypeId, decimal price, DateTime startDate);

   public List<QR.RoomTypesWithPrice> GetAllRoomTypesWithPrice();

   public int InsertNewRoom(int roomTypeId, int roomNumber);
    
   public int UpdateDescription(int roomTypeId, string newDescription);
}