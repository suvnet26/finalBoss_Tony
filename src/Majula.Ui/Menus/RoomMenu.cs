using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
namespace Majula.Ui.Menus;

public class RoomMenu
{   
    private readonly RoomService roomService;

    public RoomMenu(RoomService roomService)
    {
        this.roomService = roomService;
    }



    public void ShowRoomMenu()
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
        Console.WriteLine("6. Ta rum ur drift/Återaktivera rum");
        Console.WriteLine("7. Hantera rumstyper");
        Console.WriteLine("8. Hantera rumspriser");
        Console.WriteLine();
        Console.WriteLine("0. Tillbaka");
        Console.WriteLine("================================");
        Console.Write("Välj alternativ: ");

        ConsoleKeyInfo choice  = Console.ReadKey(true);

         switch (choice.KeyChar)
        {
        case '1':
            List <QueryRecords.AllRooms> allRooms = roomService.GetAllRooms();
            DisplayAllRooms(allRooms);
            break;

        default:
            break;
        }

    }
    

   private void DisplayAllRooms(List<QueryRecords.AllRooms> allRooms)
    {
    Console.Clear();
    Console.WriteLine("============================================================");
    Console.WriteLine("                  HOTEL MAJULA - RUMSÖVERSIKT");
    Console.WriteLine("============================================================");

    Console.WriteLine($"{"Rum",-8} {"Typ",-15} {"Pris/natt",-15} {"Status"}");
    Console.WriteLine("------------------------------------------------------------");

    foreach (var room in allRooms)
    {
        Console.Write($"{room.Number,-8} {room.Name,-15} {room.Price,-12:0} kr ");

        if (room.IsOperational)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("I drift");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ur drift");
        }

        Console.ResetColor();
    }

    Console.WriteLine("------------------------------------------------------------");
    Console.WriteLine($"Totalt antal rum: {allRooms.Count}");

    }

}
