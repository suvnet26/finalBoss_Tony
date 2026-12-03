using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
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
            List <QueryRecords.AllRooms> allRooms = _roomService.GetAllRooms();
            DisplayAllRooms(allRooms);
            break;

        case '2':
            List<QueryRecords.FreeRooms> freeRooms = ShowFreeRooms();
            DisplayFreeRooms(freeRooms);
            break;
        case '3':
            DateTime checkIn = Helper.AskForDate("Datum Från");
            DateTime checkOut = Helper.AskForDate("Datum Till");
            List<QueryRecords.BookedRooms> bookedRoomsForPeriod = _roomService.GetBookedRoomsForPeriod(checkIn,checkOut);
            DisplayBookedRooms(bookedRoomsForPeriod);
            break;

        default:
            break;
        }
        Helper.PauseToRead();
    }


    internal List<QueryRecords.FreeRooms> ShowFreeRooms()
    {
        DateTime checkIn = Helper.AskForDate("Datum Från");
        DateTime checkOut = Helper.AskForDate("Datum Till");
        List<QueryRecords.FreeRooms> freeRoomsForPeriod = _roomService.GetFreeRoomsForPeriod(checkIn,checkOut);
        return freeRoomsForPeriod;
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

    internal void DisplayBookedRooms(List<QueryRecords.BookedRooms> bookedRooms)
    {
        Console.Clear();
        Console.WriteLine("==============================================================================================================");
        Console.WriteLine("                                  HOTEL MAJULA - BOKADE RUM");
        Console.WriteLine("==============================================================================================================");

        Console.WriteLine($"{"Rum",-6} {"Typ",-12} {"Bok.ID",-7} {"Gäst.ID",-8} {"Gästnamn",-22} {"Incheckning",-12} {"Utcheckning",-12} {"Pris/natt",-12} {"Status"}");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------------");

        foreach (var room in bookedRooms)
        {
            string guestName = $"{room.FName} {room.LName}";

            Console.Write($"{room.RoomNumber,-6} {room.RoomType,-12} ");
            Console.Write($"{room.BookingId,-7} {room.GuestId,-8} ");
            Console.Write($"{guestName,-22} ");
            Console.Write($"{room.BookedCheckIn,-12:yyyy-MM-dd} ");
            Console.Write($"{room.BookedCheckout,-12:yyyy-MM-dd} ");
            Console.Write($"{room.PricePerNight,-8:0} kr  ");

            switch (room.StatusName)
            {
                case "Reserved":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;

                case "CheckedIn":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;

                case "CheckedOut":
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;

                case "Cancelled":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }

            Console.WriteLine(room.StatusName);
            Console.ResetColor();
        }

        Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Totalt antal bokade rumsposter: {bookedRooms.Count}");
    }

    internal static void DisplayFreeRooms(List<QueryRecords.FreeRooms> freeRooms)
    {
        Console.Clear();
        Console.WriteLine("================================================================================");
        Console.WriteLine("                        HOTEL MAJULA - LEDIGA RUM");
        Console.WriteLine("================================================================================");

        Console.WriteLine($"{"ID",-5} {"Rum",-8} {"Typ",-15} {"Beskrivning",-30} {"Pris/natt"}");
        Console.WriteLine("--------------------------------------------------------------------------------");

        foreach (var room in freeRooms)
        {
            Console.Write($"{room.RoomId,-5} ");
            Console.Write($"{room.RoomNumber,-8} ");
            Console.Write($"{room.RoomType,-15} ");
            Console.Write($"{room.Description,-30} ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{room.ListPrice:0.00} kr");
            Console.ResetColor();
        }

        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine($"Totalt antal lediga rumsposter: {freeRooms.Count}");

        if (freeRooms.Count == 0)
        {
            Console.WriteLine("Inga lediga rum under vald period.");
        }
    }

}
