using System;
using System.Collections.Generic;
using System.Text;

namespace PartOnePractice
{
    internal class Lecture_Seven
    {
        // Switch Statement Program - WAP to check Vowel or Consonent

        internal static void VowelConsonent()
        {
            Console.WriteLine("Enter a Albhabets");
            char ch = Convert.ToChar(Console.ReadLine());

            switch (ch)
            {
                case 'a':
                case 'A':
                case 'e':
                case 'E':
                case 'i':
                case 'I':
                case 'o':
                case 'O':
                case 'u':
                case 'U':

                    Console.WriteLine(ch + " is vowel Alphabet");
                    break;

                default:
                    Console.WriteLine(ch + " is Consonent Alphabets");
                    break;
            }
                
        }

        // Loop Statements Entry control or Exit Control


        //  For Loop - WAP to print table of any entered number

        internal static void ForLoopTable()
        {
            Console.WriteLine("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());

            for (int i = 10; i >= 1; i--)
            {
                int table = num * i;
                Console.WriteLine(num + " * " + i + " = " + num * i);
            }
        }

        // Factorial Of a number using For Loop

        internal static void FactNumber()
        {
            Console.WriteLine("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());

            int fact = 1;

            for (int i = num; i > 1; i--)
            {
                fact = fact * i;
             
            }
            Console.WriteLine("Factorial of " + num + " is " + fact);
        }

        //  While Loop - WAP to Print Reverse of a number


        internal static void ReverseNumber() 
        {
            Console.WriteLine("Enter a Number");
            int num = Convert.ToInt32(Console.ReadLine());

            String Str = "";

            while (num != 0)
            {
                 Str = Str + (num % 10);
                num = num / 10;
            }
            Console.WriteLine("Reverse Number is " + Str);
        }

    }
}
