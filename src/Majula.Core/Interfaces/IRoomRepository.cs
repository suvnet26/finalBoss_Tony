using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IRoomRepository
{
   List<QueryRecords.AllRooms> GetAllRooms();
   List<QueryRecords.BookedRooms>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut);
   List<QueryRecords.FreeRooms>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut);

}