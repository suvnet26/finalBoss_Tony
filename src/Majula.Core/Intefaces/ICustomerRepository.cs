using System;
using Majula.Core.Models;

namespace Majula.Infrastructure;

public interface ICustomerRepository
{
    bool AddCustomer(Customer customer);

    List<Customer> GetCustomers();
    
}
