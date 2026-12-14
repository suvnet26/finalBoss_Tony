using HelperLib;
using Majula.Core.Models;
using Majula.Core.Services;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Ui.Menus;

public class RoomMenu
{
    private readonly RoomService _roomService;

    private readonly BookingService _bookingService;

    public RoomMenu(RoomService incomingRoomService, BookingService incomingBookingService)
    {
        _roomService = incomingRoomService;
        _bookingService = incomingBookingService;
    }


    public void ShowRoomMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("        HOTELLET - RUM");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("1. Visa alla rum");
            Console.WriteLine("2. Visa lediga rum");
            Console.WriteLine("3. Visa alla bokade rum");
            Console.WriteLine("4. Lägg till nytt rum");
            Console.WriteLine("5. Ändra beskrivning i rumstyp");
            Console.WriteLine("6. Ta rum ur drift/Återaktivera rum");
            Console.WriteLine("7. Hantera rumstyper");
            Console.WriteLine("8. Ändra rumspriser");
            Console.WriteLine();
            Console.WriteLine("0. Tillbaka");
            Console.WriteLine("================================");
            Console.Write("Välj alternativ: ");


            ConsoleKeyInfo choice = Console.ReadKey(true);

            switch (choice.KeyChar)
            {
                case '1':
                    List<QR.AllRooms> allRooms = _roomService.GetAllRooms();
                    RoomDisplay.DisplayAllRooms(allRooms);
                    break;

                case '2':
                    var freeRooms = SelectPeriod();
                    RoomDisplay.DisplayFreeRooms(freeRooms.rooms, freeRooms.checkIn, freeRooms.checkOut, freeRooms.checkIn);
                    break;

                case '3':
                    var rooms = SelectPeriod();
                    List<QR.BookedRooms> bookedRoomsForPeriod = _roomService.GetBookedRoomsForPeriod(rooms.checkIn, rooms.checkOut);
                    RoomDisplay.DisplayBookedRooms(bookedRoomsForPeriod);
                    break;

                case '4':
                    AddNewRoomFlow();
                    break;

                case '5':
                    UpdateRoomDescriptionFlow();
                    break;

                case '6':
                    ManageRoomOperationalStatus();
                    break;

                case '8':
                    bool? updatePrice = ChangeRoomPrice();
                    if (updatePrice == true)
                        Console.WriteLine("Pris Uppdaterat");
                    break;

                case '0':
                    return;

                default:
                    break;
            }
        }
    }


    internal (List<QR.FreeRooms> rooms, DateTime checkIn, DateTime checkOut) SelectPeriod()
    {
        Console.Clear();
        DateTime checkIn;
        DateTime checkOut;
        Console.Clear();
        bool checkIntoday = Helper.AskForYesOrNo($"Ange CheckIn datum till dagens datum: {DateTime.Today:yyyy.MM.dd}");
        if (checkIntoday == true)
            checkIn = DateTime.Today;
        else
        {
            while (true)
            {
                checkIn = Helper.AskForDate("CheckIn Datum:");
                bool validcheckInDate = _bookingService.IsDateTodayOrLater(checkIn);
                if (validcheckInDate == false)
                {
                    Console.WriteLine($"Tidigast tillåtna CheckIn:{DateTime.Today:yyyy.MM.dd}");
                    continue;
                }
                else
                    break;
            }
        }

        while (true)
        {
            checkOut = Helper.AskForDate("CheckOut Datum:");
            bool validCheckoutDate = _bookingService.ValidDateCheck(checkIn, checkOut);
            if (validCheckoutDate == false)
            {
                Console.WriteLine($"Du har valt ett datum som ligger innan valt CheckIn");
                continue;
            }
            else
                break;
        }

        List<QR.FreeRooms> freeRoomsForPeriod = _roomService.GetFreeRoomsForPeriod(checkIn, checkOut, checkIn);
        return (freeRoomsForPeriod, checkIn, checkOut);

    }

    private bool? ChangeRoomPrice()
    {
        Console.Clear();
        int roomTypeId;
        List<QR.RoomTypesWithPrice> rooms = _roomService.GetAllRoomTypesWithPrice();
        RoomDisplay.DisplayRoomTypesWithPrice(rooms);
        int selectedRoom = Helper.AskForIntInRange("Välj Rum:", 0, rooms.Count);
        if (selectedRoom == 0)
            return null;

        while (true)
        {
            Console.Clear();
            decimal newPrice = Helper.AskForDecimal($"Ange: Nytt Rums pris för {rooms[selectedRoom - 1].roomType}");
            DateTime startDate = Helper.AskForDate("Ange: Datum när pris skall börja gälla");

            bool dateCheck = _bookingService.IsDateTodayOrLater(startDate);
            bool newPriceCheck = _bookingService.CheckPrice(newPrice);

            if (dateCheck == true && newPriceCheck == true)
            {
                RoomDisplay.ConfirmRoomPrice(rooms[selectedRoom - 1], newPrice, startDate);
                bool confirmNewPrice = Helper.AskForYesOrNo("Korrekt Pris?");
                if (confirmNewPrice == true)
                {
                    roomTypeId = rooms[selectedRoom - 1].roomTypeId;
                    bool setprice = _roomService.SetRoomPrice(roomTypeId, newPrice, startDate);
                    return setprice;
                }
                else
                    return null;
            }
            else if (dateCheck == false)
                Console.WriteLine($"Tidigast tillåtna datum: {DateTime.Today:yyyy.MM.dd}");
            else
                Console.WriteLine($"Pris kan ej vara under 0 kr");
        }

    }

    public void AddNewRoomFlow()
    {
        while (true)
        {
            Console.Clear();
            List<QR.RoomTypesWithPrice> rooms = _roomService.GetAllRoomTypesWithPrice();
            RoomDisplay.DisplayRoomTypesWithPrice(rooms);
            int roomType = Helper.AskForIntInRange("Välj typ av rum", 0, rooms.Count);
            if (roomType == 0)
                break;
            int roomNumber = Helper.AskForIntInRange("Sätt ett Rumsnummer:", 100, 999);
            int roomInserted = _roomService.InsertNewRoom(roomType, roomNumber);
            if (roomInserted == 1)
            {
                Console.WriteLine("Nytt Rum Inlagt");
                break;
            }
            else
            {
                Console.WriteLine("Rum EJ Inlagt");
                bool newTry = Helper.AskForYesOrNo("Nytt försök ?");
                if (newTry == false)
                    break;
            }
        }
    }

    public void UpdateRoomDescriptionFlow()
    {
        while (true)
        {
            Console.Clear();
            List<QR.RoomTypesWithPrice> rooms = _roomService.GetAllRoomTypesWithPrice();
            RoomDisplay.DisplayRoomTypesWithPrice(rooms);
            int roomType = Helper.AskForIntInRange("Välj typ av rum", 0, rooms.Count);
            if (roomType == 0)
                break;
            QR.RoomTypesWithPrice selectedType = rooms[roomType - 1];

            string newDescription = Helper.AskForNonEmptyString(
            $"Rumstyp: {selectedType.roomType}\n" +
            $"Nuvarande beskrivning: {selectedType.Description}\n" +
            "Ange ny Beskrivning:");

            bool updateRoom = Helper.AskForYesOrNo($"Ny Beskrivning: {newDescription}\nSpara:");
            if (updateRoom == true)
                _roomService.UpdateDescription(roomType, newDescription);
            break;
        }
    }


    private void ManageRoomOperationalStatus()
    {
        List<QR.AllRooms> r = _roomService.GetAllRooms();
        RoomDisplay.DisplayAllRooms(r);
        int sRoom = Helper.AskForIntInRange("Välj Rum:", 0, r.Count);
        _roomService.ChangeRoomOperationalStatus(r[sRoom - 1].Number, r[sRoom - 1].IsOperational);
        List<QR.AllRooms> room = _roomService.GetAllRooms();
        Console.WriteLine($"\nRum {r[sRoom - 1].Number} | Ny status: {(room[sRoom - 1].IsOperational ? "I drift" : "Ur drift")}");
        Helper.PauseToRead();
    }

}
