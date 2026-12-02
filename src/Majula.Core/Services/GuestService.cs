using Majula.Core.Models;
using Majula.Core.Interfaces;
namespace Majula.Core.Services;

public class GuestService
{
    private readonly IGuestRepository guestRepository;

    public GuestService(IGuestRepository guestRepository)
    {
        this.guestRepository = guestRepository;
    }

    public bool CreateGuest(Guest guest)
    {
        return guestRepository.AddGuest(guest);
    }

    public List<Guest> GetAllGuests()
    {
        return guestRepository.GetGuests();
    }

    public Guest GetSingleGuest(int guestId)
    {
        return guestRepository.GetSingleGuest(guestId);
    }

    public bool GuestExist(int guestId)
    {
        return guestRepository.GuestExist(guestId);
    }


}
