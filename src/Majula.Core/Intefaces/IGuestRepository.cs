using Majula.Core.Models;

namespace Majula.Core.Interface; 

public interface IGuestRepository
{
    bool AddGuest(Guest guest);

    List<Guest> GetGuests();
    
}
