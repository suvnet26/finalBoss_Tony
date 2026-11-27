using HelperLib;
using Majula.Core.Models;
using Majula.Core.Service;
namespace Majula.Ui.Menus;

public class CustomerMenu
{   
    private readonly CustomerService customerService;

    public CustomerMenu(CustomerService customerRepository)
    {
        this.customerService = customerRepository;
    }

    public void ShowCustomerMenu()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("       HOTEL MAJULA - KUNDER");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("1. Registrera ny kund");
        Console.WriteLine("2. Visa alla kunder");
        Console.WriteLine("3. Sök kund");
        Console.WriteLine("4. Uppdatera kunduppgifter");
        Console.WriteLine("5. Ta bort kund");
        Console.WriteLine();
        Console.WriteLine("0. Tillbaka");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");

        ConsoleKeyInfo choice  = Console.ReadKey(true);

        switch (choice.KeyChar)
        {
        case '1':
            Customer newC = CreateNewCustomer();
            bool success = customerService.CreateCustomer(newC);
            Console.WriteLine($"Customer added :{success}");
            break;

        case '2':
            List <Customer> allCustomer = customerService.GetAllCustomers();
            DisplayCustomers(allCustomer);
            break;

        default:
            break;
        }
    }

    private Customer CreateNewCustomer()
    {
        Customer c  = new();
        Console.WriteLine("Ange:");
        c.FName     = Helper.AskForNonEmptyString("Förnamn:");
        c.LName     = Helper.AskForNonEmptyString("Efternamn:");
        c.Adress    = Helper.AskForNonEmptyString("Adress");
        c.Home      = Helper.AskForNonEmptyString("Hemstad");
        c.Email     = Helper.AskForEmail("Email");
        c.Phone     = Helper.AskForNonEmptyString("Telefon");
        c.Member    = Helper.AskForYesOrNo("Medlem");
        return c;
    }

    private void DisplayCustomers(List<Customer> customers)
    {
         Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("                  HOTEL MAJULA - KUNDREGISTER");
            Console.WriteLine("==============================================================");
            Console.WriteLine();

            Console.WriteLine($"{"ID",-5} {"Förnamn",-15} {"Efternamn",-20} {"Hemort",-15} {"Medlem",-8}");
            Console.WriteLine(new string('-', 67));

            foreach (var customer in customers)
            {
                Console.WriteLine(
                    $"{customer.Id,-5} " +
                    $"{customer.FName,-15} " +
                    $"{customer.LName,-20} " +
                    $"{customer.Home,-15} " +
                    $"{(customer.Member ? "Ja" : "Nej"),-8}");
            }

            Console.WriteLine(new string('-', 67));
            Console.WriteLine($"Totalt antal registrerade kunder: {customers.Count}");
            Console.WriteLine();
    }
}
