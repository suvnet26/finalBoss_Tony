using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IRoomRepository
{
   List<QueryRecords.AllRooms> GetAllRooms();
}
