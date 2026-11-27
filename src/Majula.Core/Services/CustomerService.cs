using Majula.Core.Models;
using Majula.Core.Interface;
namespace Majula.Core.Service;

public class CustomerService
{
    private readonly ICustomerRepository customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        this.customerRepository = customerRepository;
    }

    public bool CreateCustomer(Customer customer)
    {
        return customerRepository.AddCustomer(customer);
    }

    public List<Customer> GetAllCustomers()
    {
        return customerRepository.GetCustomers();
    }


}
