using System;

namespace TriangleTypeIdentifier
{

    class Program
    {

        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("*************************");
                Console.WriteLine("Triangle Type Identifier");
                Console.WriteLine("*************************\n");

                Console.WriteLine("1. Identify type of triangle");
                Console.WriteLine("2. Exit\n");

                Console.Write("Response: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TriangleTypeIdentifier();
                        break;
                    case "2":
                        return;
                    default:
                        Console.WriteLine("INVALID INPUT. Please enter the right response! \n");
                        break;
                }
            }
        }

        // Triangle Type Identifier
        static void TriangleTypeIdentifier()
        {
            Console.WriteLine("Welcome!");

            Console.Write("\nEnter side 1: ");
            bool s1 = double.TryParse(Console.ReadLine(), out double a);

            Console.Write("Enter side 2: ");
            bool s2 = double.TryParse(Console.ReadLine(), out double b);

            Console.Write("Enter side 3: ");
            bool s3 = double.TryParse(Console.ReadLine(), out double c);

            if (s1 && s2 && s3)
            {
                if (a == b && b == c)
                {
                    Console.WriteLine("The triangle is Equilateral.\n");
                }
                else if (a == b || b == c || a == c)
                {
                    Console.WriteLine("The triangle is Isosceles.\n");
                }
                else
                {
                    Console.WriteLine("The triangle is Scalene.\n");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter valid numbers.\n");
            }
        }
    }
}





