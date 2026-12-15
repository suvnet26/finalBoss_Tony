using System;
using Majula.Core.Models;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Ui.Presentation;

internal class BookingDisplay
{
    internal static void BookingSummary(
    Guest guest,
    QR.FreeRooms selectedRoom,
    DateTime checkIn,
    DateTime checkOut,
    DateTime orderDate,
    int nightsBooked,
    decimal roomPrice,
    decimal totalCost)

    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("HOTEL MAJULA - BEKRÄFTA BOKNING");
        Console.ResetColor();
        Console.WriteLine(new string('=', 55));

        Console.WriteLine("GÄSTUPPGIFTER");
        Console.WriteLine(new string('-', 55));

        Console.WriteLine($"Gäst-ID:          {guest.Id}");
        Console.WriteLine($"Namn:             {guest.FName} {guest.LName}");
        Console.WriteLine($"Adress:           {guest.Adress}");
        Console.WriteLine($"Ort:              {guest.Home}");
        Console.WriteLine($"Telefon:          {guest.Phone}");
        Console.WriteLine($"E-post:           {guest.Email}");
        Console.WriteLine($"Medlem:           {(guest.Member ? "Ja" : "Nej")}");

        Console.WriteLine(new string('=', 55));
        Console.WriteLine("BOKNINGSUPPGIFTER");
        Console.WriteLine(new string('-', 55));

        Console.WriteLine($"Rums-ID:          {selectedRoom.RoomId}");
        Console.WriteLine($"Rumsnummer:       {selectedRoom.RoomNumber}");
        Console.WriteLine($"Rumstyp:          {selectedRoom.RoomType}");
        Console.WriteLine($"Beskrivning:      {selectedRoom.Description}");
        Console.WriteLine($"Bokningsdatum:    {orderDate:yyyy-MM-dd}");
        Console.WriteLine($"Incheckning:      {checkIn:yyyy-MM-dd}");
        Console.WriteLine($"Utcheckning:      {checkOut:yyyy-MM-dd}");
        Console.WriteLine($"Antal nätter:     {nightsBooked}");

        Console.WriteLine(new string('=', 55));
        Console.WriteLine("PRISUPPGIFTER");
        Console.WriteLine(new string('-', 55));

        Console.WriteLine($"Ordinarie pris:   {selectedRoom.ListPrice:N2} kr/natt");
        Console.WriteLine($"Avtalat pris:     {roomPrice:N2} kr/natt");

        if (guest.Member)
        {       
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Medlemsrabatt:    Tillämpad");
            Console.ResetColor();
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"TOTALPRIS:        {totalCost:N2} kr");
        Console.ResetColor();
    }


    internal static void FoundBookings(List<QR.GuestBooking> bookings, Guest guest)

    {
        Console.Clear();
        Console.WriteLine("\n====== GÄSTENS BOKNINGAR ======");
        Console.WriteLine($"Gäst: {guest.FName} {guest.LName}");
        Console.WriteLine($"Antal bokningar: {bookings.Count}\n");

        for (int i = 0; i < bookings.Count; i++)
        {
            var booking = bookings[i];

            Console.WriteLine(
                $"[{i + 1}] Bokning: {booking.BookingId} | " +
                $"Antal rum: {booking.BokadeRum} | " +
                $"Ankomst: {booking.FirstCheckIn:yyyy-MM-dd}");
        }

        Console.WriteLine("\n[0] Avbryt");
        Console.WriteLine("==============================");
    }

    internal static void BookedRooms(
    List<QR.BookedRoom> rooms)
    {
        Console.WriteLine("\n====== BOKADE RUM ======");
        Console.WriteLine($"Antal rum: {rooms.Count}\n");

        for (int i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];

            Console.WriteLine($"[{i + 1}] Rum {room.RoomNumber}");
            Console.WriteLine($"    {room.Description}");
            Console.WriteLine($"    Status: {room.Status}");
            Console.WriteLine($"    Ankomst: {room.BookedCheckIn:yyyy-MM-dd}");
            Console.WriteLine($"    Avresa:  {room.BookedCheckout:yyyy-MM-dd}");
            Console.WriteLine($"    Pris:    {room.PricePerNight:F2} kr/natt");
            Console.WriteLine();
        }

        Console.WriteLine("[0] Avbryt");
        Console.WriteLine("========================");
    }


    internal static void CheckInSummary(
    Guest guest, QR.BookedRoom room)
    {
        Console.Clear();
        Console.WriteLine("\n================================");
        Console.WriteLine("         HOTEL MAJULA");
        Console.WriteLine("       BEKRÄFTA INCHECKNING");
        Console.WriteLine("================================");
        Console.WriteLine($"Gäst:     {guest.FName} {guest.LName}");
        Console.WriteLine($"Rum:      {room.RoomNumber}");
        Console.WriteLine($"Rumstyp:  {room.Description}");
        Console.WriteLine($"Ankomst:  {room.BookedCheckIn:yyyy-MM-dd}");
        Console.WriteLine($"Avresa:   {room.BookedCheckout:yyyy-MM-dd}");
        Console.WriteLine($"Pris:     {room.PricePerNight:F2} kr/natt");
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Nuvarande status: {room.Status}");
        Console.WriteLine("Ny status:        CheckedIn");
        Console.WriteLine("================================");
    }

    internal static void CheckedInRooms(List<QR.CheckedInRoom> rooms)

    {
        Console.WriteLine("\n====== INCHECKADE RUM ======");
        Console.WriteLine($"Antal incheckade rum: {rooms.Count}\n");

        for (int i = 0; i < rooms.Count; i++)
        {
            var room = rooms[i];

            Console.WriteLine($"[{i + 1}] Rum {room.RoomNumber}");
            Console.WriteLine($"    Gäst:    {room.FName} {room.LName}");
            Console.WriteLine($"    Bokning: #{room.BookingId}");
            Console.WriteLine($"    Ankomst: {room.ActualCheckIn:yyyy-MM-dd}");
            Console.WriteLine($"    Avresa:  {room.BookedCheckout:yyyy-MM-dd}");
            Console.WriteLine($"    Pris:    {room.PricePerNight:F2} kr/natt");
            Console.WriteLine();
        }

        Console.WriteLine("[0] Avbryt");
        Console.WriteLine("============================");
    }

    internal static void CheckOutSummary(QR.CheckedInRoom room)

    {
        Console.Clear();
        Console.WriteLine("\n================================");
        Console.WriteLine("         HOTEL MAJULA");
        Console.WriteLine("       BEKRÄFTA UTCHECKNING");
        Console.WriteLine("================================");
        Console.WriteLine($"Gäst:     {room.FName} {room.LName}");
        Console.WriteLine($"Bokning:  #{room.BookingId}");
        Console.WriteLine($"Rum:      {room.RoomNumber}");
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Incheckad:     {room.ActualCheckIn:yyyy-MM-dd}");
        Console.WriteLine($"Bokad avresa:  {room.BookedCheckout:yyyy-MM-dd}");
        Console.WriteLine($"Pris/natt:     {room.PricePerNight:F2} kr");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Nuvarande status: CheckedIn");
        Console.WriteLine("Ny status:        CheckedOut");
        Console.WriteLine("================================");
    }

    internal static void Receipt(QR.CheckedInRoom room, int nights, decimal totalPrice, bool paid)
    {
        Console.Clear();
        Console.WriteLine("\n========================================");
        Console.WriteLine("              HOTEL MAJULA");
        Console.WriteLine(paid ? "          KVITTO"
                                : "          FAKTURA");
        Console.WriteLine("========================================");
        Console.WriteLine($"Bokningsnummer:  {room.BookingId}");
        Console.WriteLine($"Gäst:            {room.FName} {room.LName}");
        Console.WriteLine($"Rum:             {room.RoomNumber}");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Incheckning:     {room.ActualCheckIn:yyyy-MM-dd}");
        Console.WriteLine($"Utcheckning:     {room.BookedCheckout:yyyy-MM-dd}");
        Console.WriteLine($"Antal nätter:    {nights}");
        Console.WriteLine($"Pris per natt:   {room.PricePerNight:F2} kr");

        if (room.Member)
            Console.WriteLine("Medlemsrabatt:   Tillämpad");

        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"TOTALT:          {totalPrice:F2} kr");
        Console.WriteLine($"Betalstatus:     {(paid ? "Betald" : "Obetald")}");

        if (!paid)
            Console.WriteLine($"Förfallodatum:   {DateTime.Today.AddDays(30):yyyy-MM-dd}");

        Console.WriteLine("========================================");
        Console.WriteLine("       Tack för ditt besök hos oss!");
        Console.WriteLine("          Varmt välkommen åter!");
        Console.WriteLine("========================================");
    }

}
