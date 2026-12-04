using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class GuestService
{
    private readonly IGuestRepository _guestRepo;

    public GuestService(IGuestRepository incomingRepo)
    {
        _guestRepo = incomingRepo;
    }

    public int AddGuest(Guest guest)
    {
        return _guestRepo.AddGuest(guest);
    }

    public List<Guest> GetAllGuests()
    {
        return _guestRepo.GetGuests();
    }

    public Guest GetSingleGuest(int guestId)
    {
        return _guestRepo.GetSingleGuest(guestId);
    }

    public bool GuestExist(int guestId)
    {
        return _guestRepo.GuestExist(guestId);
    }

    public List<Guest> SearchGuestByLastOrFirstName(string search)
    {
        return _guestRepo.SearchGuestByLastOrFirstName(search);
    }

}
