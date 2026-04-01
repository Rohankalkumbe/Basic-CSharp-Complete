using System;
using System.Collections.Generic;
using System.Text;

namespace PartOnePractice
{
    internal class Loops_Array
    {
        // WAP to convert a decimal number to binary number using While loop

        internal static void DecimalToBinary()
        {
            Console.WriteLine("Enter a Decimal Number");
            int num = Convert.ToInt32(Console.ReadLine());

            String Binary = " ";
            while (num > 0)
            {
                //int rem = num % 2;
                //Binary = rem + Binary;
                //num = num / 2;

                Binary = (num % 2) + Binary;
                num = num / 2;
            }

            Console.WriteLine(num + " Binary of number is " + Binary);

        }

        // WAP to Convert a binary to decimal numbers using while loop
        internal static void BinaryToDecimal()
        {
            Console.WriteLine("Enter a Decimal Number");

            int num = Convert.ToInt32(Console.ReadLine());

            int b, e = 0, s = 0;

            while (num != 0)
            {
                b = num % 10;
                s = s + b * (int)Math.Pow(2, e);
                num = num / 10;
                e++;
            }
            Console.WriteLine("" +
                "Decimal of this number is " + s);

        }

        /*
        internal static void BinaryToDecimal()
        {
            Console.WriteLine("Enter a Binary Number:");
            int num = Convert.ToInt32(Console.ReadLine());

            int originalNum = num;
            int b, e = 0, s = 0;

            while (num != 0)
            {
                b = num % 10;

                if (b != 0 && b != 1)
                {
                    Console.WriteLine("Invalid Binary Number!");
                    return;
                }

                s = s + b * (int)Math.Pow(2, e);
                num = num / 10;
                e++;
            }

            Console.WriteLine(originalNum + " (Binary) = " + s + " (Decimal)");
        }

        */


        // WAP to calculate the salary of employee where empid start from 1001 to 1020. empid 1003, 1005 and 1007 salary should not be print if salary is above 35K then emp range will be 1001 to 1015.
        internal static void SalaryOfEmployee()
        {
            Console.WriteLine("Enter the Salary of Employee:");
            int salary = Convert.ToInt32(Console.ReadLine());

            for (int empid = 1001; empid <= 1020; empid++)
            {
                if (salary > 35000 && empid > 1015)
                    break;
                else if (empid == 1003 || empid == 1005 || empid == 1007)
                    continue;
                else
                    Console.WriteLine("Employee Id " + empid + " Salary is " + salary);
            }
        }

        // Print Array

        internal static void array()
        {
            int[] arr = { 1, 3, 5, 7, 2 };

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }


        // WAP to find max element and second max element in array?

        internal static void MaxAndSecondMax()
        {
            int[] arr = { 10, 25, 8, 40, 15 };

            int max = int.MinValue;
            int secondMax = int.MinValue;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    secondMax = max;
                    max = arr[i];
                }
                else if (arr[i] > secondMax && arr[i] != max)
                {
                    secondMax = arr[i];
                }
            }

            Console.WriteLine("Max = " + max);
            Console.WriteLine("Second Max = " + secondMax);
        }

        // WAP to display unique elements in array?

        internal static void UniqueElements()
        {
            Console.WriteLine("Enter number of elements:");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[n];

            Console.WriteLine("Enter elements:");
            for (int i = 0; i < n; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Unique elements are:");

            for (int i = 0; i < n; i++)
            {
                bool isUnique = true;

                for (int j = 0; j < n; j++)
                {
                    if (i != j && arr[i] == arr[j])
                    {
                        isUnique = false;
                        break;
                    }
                }

                if (isUnique)
                {
                    Console.WriteLine(arr[i]);
                }
            }
        }

    }
}
