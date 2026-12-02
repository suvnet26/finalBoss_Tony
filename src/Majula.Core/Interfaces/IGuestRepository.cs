using Majula.Core.Models;

namespace Majula.Core.Interfaces; 

public interface IGuestRepository
{
    bool AddGuest(Guest guest);

    List<Guest> GetGuests();
    
    Guest GetSingleGuest(int guestId);

    bool GuestExist(int guestId);
}
