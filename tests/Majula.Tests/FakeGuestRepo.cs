using System;
using Majula.Core.Interfaces;
using Majula.Core.Models;

namespace Majula.Tests.Fakes;

public class FakeGuestRepo : IGuestRepository
{
    
	public int AddGuest(Guest guest) => throw new NotImplementedException();

	public List<Guest> GetAllGuests() => throw new NotImplementedException();

	public Guest GetSingleGuest(int id) => throw new NotImplementedException();

	public bool GuestExist(int id)
    {
        List<Guest> testGuests = new List<Guest>();
        Guest g1 = new Guest();
        g1.Id = 1;
        testGuests.Add(g1);

        Guest g2 = new Guest();
        g2.Id = 2;
        testGuests.Add(g2);

        foreach (var item in testGuests)
        {
            if(item.Id == id)
                return true;
        }
        return false;
    }

	public List<Guest> SearchGuests(string search) => throw new NotImplementedException();
}
