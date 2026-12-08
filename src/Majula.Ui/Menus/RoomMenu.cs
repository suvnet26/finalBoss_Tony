using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Ui.Menus;

public class RoomMenu
{   
    private readonly RoomService _roomService;

    public RoomMenu(RoomService incomingRoomService)
    {
        _roomService = incomingRoomService;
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
            List <QR.AllRooms> allRooms = _roomService.GetAllRooms();
            RoomDisplay.DisplayAllRooms(allRooms);
            break;

        case '2':
            List<QR.FreeRooms> freeRooms = ShowFreeRooms();
            RoomDisplay.DisplayFreeRooms(freeRooms);
            break;
        case '3':
            DateTime checkIn = Helper.AskForDate("Datum Från");
            DateTime checkOut = Helper.AskForDate("Datum Till");
            List<QR.BookedRooms> bookedRoomsForPeriod = _roomService.GetBookedRoomsForPeriod(checkIn,checkOut);
            RoomDisplay.DisplayBookedRooms(bookedRoomsForPeriod);
            break;

        default:
            break;
        }
        Helper.PauseToRead();
    }

    
    internal List<QR.FreeRooms> ShowFreeRooms()
    {
        DateTime checkIn = Helper.AskForDate("Datum Från");
        DateTime checkOut = Helper.AskForDate("Datum Till");
        DateTime orderDate = checkIn;
        List<QR.FreeRooms> freeRoomsForPeriod = _roomService.GetFreeRoomsForPeriod(checkIn,checkOut,orderDate);
        return freeRoomsForPeriod;
    }
 
}
