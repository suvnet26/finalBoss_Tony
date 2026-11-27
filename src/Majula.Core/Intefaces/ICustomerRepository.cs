using Majula.Core.Models;

namespace Majula.Core.Interface; 

public interface ICustomerRepository
{
    bool AddCustomer(Customer customer);

    List<Customer> GetCustomers();
    
}
