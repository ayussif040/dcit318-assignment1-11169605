using System;

namespace TicketPriceCalculator
{

    class Program
    {

        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("************************");
                Console.WriteLine("Ticket Price Calculator");
                Console.WriteLine("************************\n");

                Console.WriteLine("1. Sell ticket");
                Console.WriteLine("2. Exit\n");

                Console.Write("Response: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TicketPriceCalculator();
                        break;
                    case "2":
                        return;
                    default:
                        Console.WriteLine("INVALID INPUT. Please enter the right response! \n");
                        break;
                }
            }
        }

        // Ticket Price Calculator
        static void TicketPriceCalculator()
        {
            Console.WriteLine("\nWelcome!");
            Console.Write("Enter your age: ");
            if (int.TryParse(Console.ReadLine(), out int age))
            {
                int price = (age <= 12 || age >= 65) ? 7 : 10;

                Console.WriteLine("=============================");
                Console.WriteLine("Your ticket price is: GHC" + price + "");
                Console.WriteLine("=============================\n");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid age.\n");
            }
        }
    }
}





