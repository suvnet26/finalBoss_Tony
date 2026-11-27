using System;

namespace Majula.Ui.Menus;

public class ReceptionMeny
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

        // ConsoleKeyInfo choice  = Console.ReadKey(true);

        // switch (choice.KeyChar)
        // {
        //     case '1':
        //         
        //         break;

        //     default:
        //         break;
        // }
}
