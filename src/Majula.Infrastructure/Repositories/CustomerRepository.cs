namespace Majula.Infrastructure;
using Majula.Core.Models;

public class CustomerRepository : ICustomerRepository
{

    //skall lösas .......
	private readonly List<Customer> _customers = new();

	public bool AddCustomer(Customer customer)
	{
		return false;
	}

	public List<Customer> GetCustomers()
	{
		return _customers;
	}

}
