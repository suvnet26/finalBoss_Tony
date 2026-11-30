using Majula.Core.Models;

namespace Majula.Core.Interfaces;

public interface IBookingRepository
{
    bool MakeBooking(Guest guest);
}
