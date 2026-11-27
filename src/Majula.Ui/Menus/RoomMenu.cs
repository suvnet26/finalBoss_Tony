using System;

namespace Majula.Ui.Menus;

public class RoomMenu
{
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
