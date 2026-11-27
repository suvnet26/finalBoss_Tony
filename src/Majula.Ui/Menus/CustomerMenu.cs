using HelperLib;
using Majula.Core.Models;
using Majula.Infrastructure;
namespace Majula.Ui.Menus;


public class CustomerMenu
{
    
    public static void ShowCustomerMenu()
    {
        CustomerMenu cMenu = new();
        CustomerRepository addCdB = new();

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
                Customer newC = cMenu.CreateNewCustomer();
                bool hej = addCdB.AddCustomer(newC);
                Console.WriteLine(hej);
                Helper.PauseToRead();
                break;

            default:
                break;
        }
    }

    public Customer CreateNewCustomer()
    {
        Console.WriteLine("Ange:");
        Customer c = new();
        c.FName     = Helper.AskForNonEmptyString("Förnamn:");
        c.LName     = Helper.AskForNonEmptyString("Efternamn:");
        c.Adress    = Helper.AskForNonEmptyString("Adress");
        c.Email     = Helper.AskForEmail("Email");
        c.Phone     = Helper.AskForNonEmptyString("Telefon");
        c.Member    = Helper.AskForYesOrNo("Medlem");
        return c;
    }
}
