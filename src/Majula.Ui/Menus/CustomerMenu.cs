using HelperLib;
using Majula.Core.Models;
using Majula.Core.Service;
using Majula.Infrastructure.Repositories;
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

            default:
                break;
        }
    }

    public Customer CreateNewCustomer()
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
}
