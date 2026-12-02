using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IRoomRepository
{
   List<QueryRecords.AllRooms> GetAllRooms();
   List<QueryRecords.GetBookedRoomsForPeriod>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut);
   List<QueryRecords.GetFreeRoomsForPeriod>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut);

}