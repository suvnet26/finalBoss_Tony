using System;
using HelperLib;
using QR = Majula.Core.Models.QueryRecords;
using Majula.Core.Enums;
namespace Majula.Ui;

internal class RoomDisplay
{
    internal static void FreeRooms(List<QR.FreeRooms> freeRooms, DateTime checkIn, DateTime checkOut, DateTime orderDate)
    {
        Console.Clear();
        Console.WriteLine("================================================================================");
        Console.WriteLine("                        HOTEL MAJULA - LEDIGA RUM");
        Console.WriteLine("================================================================================");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Incheckning: {checkIn:yyyy.MM.dd}    Utcheckning: {checkOut:yyyy.MM.dd}");
        Console.WriteLine($"Antal nätter: {(checkOut.Date - checkIn.Date).Days}");
        Console.ResetColor();

        Console.WriteLine($"Listpriser gäller per: {orderDate:yyyy.MM.dd}");
        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine();

        Console.WriteLine($"{"Val",-5} {"Rum",-8} {"Typ",-15} {"Beskrivning",-30} {"Pris/natt"}");
        Console.WriteLine("--------------------------------------------------------------------------------");

        for (int i = 0; i < freeRooms.Count; i++)
        {
            Console.Write($"{$"[{i + 1}]",-5}");
            Console.Write($"{freeRooms[i].RoomNumber,-8} ");
            Console.Write($"{freeRooms[i].RoomType,-15} ");
            Console.Write($"{freeRooms[i].Description,-30} ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{freeRooms[i].ListPrice:0.00} kr");
            Console.ResetColor();
        }

        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine($"Antal lediga rum under hela vistelsen: {freeRooms.Count}");
        Console.WriteLine("[0] Avbryt");
        if (freeRooms.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Inga lediga rum under vald period.");
            Console.ResetColor();
        }
        Helper.PauseToRead();
    }

    internal static void AllRooms(List<QR.AllRooms> allRooms)
{
    Console.Clear();
    Console.WriteLine(new string('=', 80));
    Console.WriteLine("                  HOTEL MAJULA - RUMSÖVERSIKT");
    Console.WriteLine(new string('=', 80));

    Console.WriteLine($"{"Val",-6} {"Rum",-8} {"Typ",-15} {"Pris/natt",-15} {"Driftstatus",-12} {"Bokningsstatus"}");
    Console.WriteLine(new string('-', 80));

    int index = 1;

    foreach (var room in allRooms)
    {
        Console.Write($"{$"[{index}]",-6} {room.Number,-8} {room.Name,-15} {room.Price,-12:0} kr ");

        // Driftstatus
        if (room.IsOperational)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"{"I drift",-12}");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{"Ur drift",-12}");
        }

            Console.ResetColor();

                // Bokningsstatus
                switch ((BookingStatus)room.BookingStatus)
        {
                case BookingStatus.Reserved:
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Reserverat");
                break;

                case BookingStatus.CheckedIn:
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Incheckad");
                break;

                case BookingStatus.CheckedOut:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Utcheckad");
                break;

                case BookingStatus.Cancelled:
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Avbokad");
                break;

                default:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Ledigt");
                break;
            }

            Console.ResetColor();
            index++;
        }

        Console.WriteLine(new string('-', 80));
        Console.WriteLine($"Totalt antal rum: {allRooms.Count}");
        Helper.PauseToRead();
    }

    internal static void BookedRooms(List<QR.BookedRooms> bookedRooms)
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
        Helper.PauseToRead();
    }

    internal static void RoomTypesWithPrice(List<QR.RoomTypesWithPrice> roomTypes)
    {
        Console.Clear();
        Console.WriteLine("================================================");
        Console.WriteLine("      HOTEL MAJULA - AKTUELLA LISTPRISER");
        Console.WriteLine("================================================");

        Console.WriteLine($"{"ID",-5} {"Rumstyp",-20} {"Pris/natt"}");
        Console.WriteLine("------------------------------------------------");

        foreach (var room in roomTypes)
        {
            Console.Write($"{room.roomTypeId,-5} ");
            Console.Write($"{room.roomType,-20} ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{room.CurrentPrice:0.00} kr");
            Console.ResetColor();
        }

        Console.WriteLine("------------------------------------------------");
        Console.WriteLine("[0] Avbryt");
        Console.WriteLine("================================================");
    }

    internal static void ConfirmRoomPrice(
    QR.RoomTypesWithPrice room, decimal newPrice, DateTime startDate)
    {
        Console.Clear();
        Console.WriteLine("================================================");
        Console.WriteLine("       HOTEL MAJULA - BEKRÄFTA NYTT PRIS");
        Console.WriteLine("================================================");
        Console.WriteLine($"Rumstyp:       {room.roomType}");
        Console.WriteLine($"Aktuellt pris: {room.CurrentPrice:F2} kr/natt");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nytt pris:     {newPrice:F2} kr/natt");
        Console.ResetColor();

        Console.WriteLine($"Gäller från:   {startDate:yyyy-MM-dd}");
        Console.WriteLine("================================================");
    }

}
