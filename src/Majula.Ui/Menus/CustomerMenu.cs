using HelperLib;
using Majula.Core.Models;
namespace Majula.Ui.Menus;

public class CustomerMenu
{
    public static void ShowCustomerMenu()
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
    }

    public Customer CreateNewCustomer()
    {
        Console.WriteLine("Ange:");
        Customer c = new();
        c.FName     = Helper.AskForNonEmptyString("Förnamn:");
        c.LName     = Helper.AskForNonEmptyString("Efternamn:");
        c.Adress    = Helper.AskForNonEmptyString("Adress");
        c.Email     = Helper.AskForNonEmptyString("Email");
        c.Phone     = Helper.AskForNonEmptyString("Telefon");
        c.Member    = Helper.AskForYesOrNo("Medlem");
        return c;
    }
}
