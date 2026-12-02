using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IBookingRepository
{
    int MakeBookingOnDb(int guestId, DateTime orderDate);
}
