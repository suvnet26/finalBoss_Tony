using System;
using Majula.Core;

namespace Majula.Infrastructure;

public interface ICustomerRepository
{
    bool AddCustomer(Customer customer);

    List<Customer> GetCustomers();
    
}
