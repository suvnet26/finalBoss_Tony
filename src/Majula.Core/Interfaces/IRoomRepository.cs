using Majula.Core.Models;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Core.Interfaces;

public interface IRoomRepository
{
   List<QR.AllRooms> GetAllRooms();

   List<QR.BookedRooms>GetBookedRoomsForPeriod(DateTime checkIn, DateTime checkOut);

   List<QR.FreeRooms>GetFreeRoomsForPeriod(DateTime checkIn, DateTime checkOut, DateTime orderDate);

}