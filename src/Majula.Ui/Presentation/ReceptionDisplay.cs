using System;
using HelperLib;
using QR = Majula.Core.Models.QueryRecords;
namespace Majula.Ui;

internal class ReceptionDisplay
{
    internal static void RandomReview(List<QR.Review> reviews)
    {
        int randomNr;
        // QR.DashBoardInfo allinfo = _bookingService.DashBoardInfo();
        // List<QR.Review> reviews = allinfo.Reviews;
        if (reviews.Count == 0)
            Console.WriteLine("Inga recensioner funna :( ");
        else
        {
            randomNr = Helper.RandomNumber(0, reviews.Count - 1);
            QR.Review review = reviews[randomNr];

            Console.WriteLine("=====================================");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("            RÖSTER FRÅN VÅRA GÄSTER");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" {new string('★', review.Rating)}{new string('☆', 5 - review.Rating)}");
            Console.ResetColor();

            int maxWidth = 37;
            string line = " \"";

            foreach (string word in review.Comment.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (line.Length + word.Length + 1 > maxWidth)
                {
                    Console.WriteLine(line.TrimEnd());
                    line = "  ";
                }

                line += word + " ";
            }

            Console.WriteLine(line.TrimEnd() + "\"");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($" - {review.FName} {review.LName}");
            Console.WriteLine($"   {review.ReviewDate:yyyy-MM-dd}");
            Console.ResetColor();

            Console.WriteLine("=====================================");
        }
    }

    internal static void Rating(decimal avgRating, int freeRooms, int expectedCheckIns)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        if (avgRating == 0)
            Console.WriteLine("       Inga recensioner ännu");
        else
            Console.WriteLine($"       ★ Gästbetyg: {avgRating:0.0} / 5");

        Console.ForegroundColor = freeRooms > 0
            ? ConsoleColor.Green
            : ConsoleColor.Red;

        Console.WriteLine($"       Lediga rum inatt: {freeRooms}");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"       Väntande incheckningar: {expectedCheckIns}");

        Console.ResetColor();
    }

    internal static void CheckInConfirmation(string firstName, DateTime bookedCheckout)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nINCHECKNING BEKRÄFTAD");
        Console.ResetColor();

        Console.WriteLine(new string('=', 45));
        Console.WriteLine($"Välkommen {firstName}!");
        Console.WriteLine($"Planerad utcheckning: {bookedCheckout:yyyy-MM-dd}");
        Console.WriteLine(new string('=', 45));
    }



}
