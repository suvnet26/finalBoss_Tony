using Majula.Core.Models;

namespace Majula.Core.Interfaces; 

public interface IGuestRepository
{
    int AddGuest(Guest guest);

    List<Guest> GetAllGuests();
    
    Guest GetSingleGuest(int guestId);

    bool GuestExist(int guestId);

    public List<Guest> SearchGuests(string search);
}
