using Majula.Core.Models;
using System.Data;
using Dapper;
using Majula.Infrastructure.DbConnection;
using Majula.Core.Interfaces;

namespace Majula.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private DbConnectionCentral db = new();

    public bool MakeBooking(Guest guest)
    {
        //lite sql kod kod här då för en bokning 
        //Behöver egentligen bara guest.id här för bokningen
        throw new NotImplementedException();
    }
}
