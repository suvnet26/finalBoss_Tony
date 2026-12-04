using Majula.Core.Models;

namespace Majula.Core.Interfaces; 

public interface IGuestRepository
{
    int AddGuest(Guest guest);

    List<Guest> GetGuests();
    
    Guest GetSingleGuest(int guestId);

    bool GuestExist(int guestId);

    public List<Guest> SearchGuestByLastOrFirstName(string search);
}
