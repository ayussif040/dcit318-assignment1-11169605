using System;

namespace GradeCalculator
{

    class Program
    {

        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("************************");
                Console.WriteLine("Grade Calculator Program");
                Console.WriteLine("************************\n");

                Console.WriteLine("1. Grade a test score");
                Console.WriteLine("2. Exit\n");

                Console.Write("Response: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        GradeCalculator();
                        break;
                    case "2":
                        return;
                    default:
                        Console.WriteLine("INVALID INPUT. Please enter a number! \n");
                        break;
                }
            }
        }

        static void GradeCalculator()
        {
            //Accept user input
            Console.WriteLine("Welcome to Grade Calculator!");
            Console.Write("Enter your numeric test score(0-100): ");

            //Assign grades
            if (int.TryParse(Console.ReadLine(), out int testScore))
            {
                string grade = " ";
                if (testScore >= 90)
                {
                    grade = "A";
                }
                else if (testScore >= 80)
                {
                    grade = "B";
                }
                else if (testScore >= 70)
                {
                    grade = "C";
                }
                else if (testScore >= 60)
                {
                    grade = "D";
                }
                else
                {
                    grade = "F";
                }
                Console.WriteLine("Your grade is: " + grade);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("INVALID INPUT!. Please enter a number.");
            }
        }
    }
}







