using System;
using System.Collections.Generic;
using System.Text;

namespace PartOnePractice
{
    internal class Operators_IfLoops
    {
        // Ternary Operator Program Leap year or not

        internal static void TernaryLeapYear()
        {
            Console.WriteLine("Enter a Year");
            String Year = Console.ReadLine();

            int y = Convert.ToInt32(Year);

            String result = (y % 400 == 0 || (y % 4 == 0 && y % 100 != 0)) ? "Leap Year" : "Not Leap Year";

            Console.WriteLine("Year is " + result);
        }


        // If Loops Programs

        // If-Else Program - WAP to calculate square if number is even and cube if number is odd

        internal static void IfElseEvenOdd()
        {
            int num = 12;

            if (num % 2 == 0)
            {
                int number = num * num;
                Console.WriteLine(num +" number is even and Square is " + number);

            }

            else
            {
                int number = num * num * num;
                Console.WriteLine(num + " number is odd and Cube is " + number);
            }
        }

        // Ladder If Program - WAP to check year is Leap or not

        internal static void ElseIfLeapYear()
        {
            String Y = "2026";
            int Year = Convert.ToInt32(Y);

            if (Year % 400 == 0)
                Console.WriteLine("Condition one based this is Leap Year");

            else if (Year % 4 == 0 && Year % 100 != 0)
                Console.WriteLine("Condition two based this is Leap Year");

            else
                Console.WriteLine("Not Leap Year");
        }

    }
}
