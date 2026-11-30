

namespace Majula.Core.Models;

public class QueryRecords
{
    public record AllRooms(int Number, string Name,string Description, decimal Price, bool IsOperational);
}
