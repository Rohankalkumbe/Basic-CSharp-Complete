using System;
using System.Collections.Generic;
using System.Text;

namespace PartOnePractice
{
    internal class DateDiff
    {
        internal static void DateDiffYears()
        {
            Console.WriteLine("Enter the first Date in DDMMYYYY Format");
            String date1 = Console.ReadLine();

            Console.WriteLine("Enter a Second Date in DDMMYYYY Format");
            String date2 = Console.ReadLine();

            //String date1 = "01012022";
            //String date2 = "01012026";

            int d1 = Convert.ToInt32(date1);
            int d2 = Convert.ToInt32(date2);

            int y1 = d1 % 10000;
            int y2 = d2 % 10000;

            Console.WriteLine("Date Difference of year is {0}", y2 - y1);

        }

        // Sum Of date Digits

        internal static void SumOfDateDigits()
        {
            Console.WriteLine("Enter the Date");
            String date = Console.ReadLine();

            int d = Convert.ToInt32(date);

            int Sum = 0;
            while (d != 0)
            {
                //int first = d % 10;
                //d = d / 10;

                //Sum = Sum + first;

                Sum = Sum + (d % 10);
                d = d / 10;
            }
            Console.WriteLine("Sum Of Date Digits is {0}", Sum);

        }


    }
}
