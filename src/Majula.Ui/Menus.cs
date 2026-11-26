using System;

namespace Majula.Ui.Menus;

public class MainMenu
{
    public static void ShowReceptionMeny()
    {
        Console.Clear();

        Console.WriteLine("================================");
        Console.WriteLine("       HOTEL MAJULA - RECEPTION");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("1. Skapa bokning");
        Console.WriteLine("2. Hantera bokningar");
        Console.WriteLine("3. Checka in gäst");
        Console.WriteLine("4. Checka ut gäst");
        Console.WriteLine("5. Visa lediga rum");
        Console.WriteLine("6. Hantera kunder");
        Console.WriteLine("7. Hantera rum");
        Console.WriteLine();
        Console.WriteLine("0. Avsluta");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");
    }

    public static void ShowBookingMenu()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("      HOTEL MAJULA - BOKNINGAR");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("1. Skapa bokning");
        Console.WriteLine("2. Visa alla bokningar");
        Console.WriteLine("3. Sök bokning");
        Console.WriteLine("4. Ändra bokning");
        Console.WriteLine("5. Avboka bokning");
        Console.WriteLine();
        Console.WriteLine("0. Tillbaka");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");
    }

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

    public static void ShowRoomMenu()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("        HOTELLET - RUM");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("1. Visa alla rum");
        Console.WriteLine("2. Visa lediga rum");
        Console.WriteLine("3. Visa upptagna rum");
        Console.WriteLine("4. Lägg till rum");
        Console.WriteLine("5. Uppdatera rum");
        Console.WriteLine("6. Ta rum ur drift");
        Console.WriteLine("7. Återaktivera rum");
        Console.WriteLine("8. Hantera rumstyper");
        Console.WriteLine("9. Hantera rumspriser");
        Console.WriteLine();
        Console.WriteLine("0. Tillbaka");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");
    }
}
