using System;
using System.Collections.Generic;
using System.Text;

namespace PartOnePractice
{
    internal class Nested_Loop
    {
        // 1) Simple Nested Loop Program - WAP to print a pattern


        /*
        12345
        1234
        123
        12
        1
         */

        internal static void Pattern()
        {
            for (int i = 1; i <= 5; i++) // Rows
            {
                for (int j = 1; j <= 6-i; j++) // Columns
                {
                    Console.Write(j);
                }
                Console.WriteLine(); // new Line

            }
        }

        // 2) WAP to print a patten

        /*
        A B C D E
        A B C D
        A B C
        A B
        A
         */

        internal static void Pattern1()
        {
            for (int i = 1; i <= 5; i++) // Rows
            {
                char ch = 'A';

                for (int j = 1; j <= 6 - i; j++) // Columns
                {
                    Console.Write(ch++ + " ");
                }
                Console.WriteLine(); // new Line

            }
        }

        // 3) WAP to print a pattern
/*
1 2 3 4 5
5 4 3 2
1 2 3
5 4
1
*/

        internal static void Pattern3()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 6-i; j++)
                {
                    if (i % 2 != 0)
                        Console.Write(j + " ");

                    else
                        Console.Write(6 - j + " ");
                }
                Console.WriteLine();
            }
        }

        // 4) WAP to print a pattern

        /*
        A a B b C
        A a B b
        A a B
        A a
        A
         */

        internal static void Pattern4()
        {
            for (int i = 1; i <= 5; i++)
            {
                char ch = 'A';

                for (int j = 1; j <= 6 - i; j++)
                {
                    if (j % 2 != 0)
                    {
                        Console.Write(ch + " ");
                    }

                    else
                    {
                        Console.Write((char)(ch + 32) + " ");
                        ch++;
                    }
                        

                }
                Console.WriteLine();
            }

        }

        // 5) WAP to print a pattern


        /*
        1 2 3 4 5
         1 2 3 4
          1 2 3
           1 2
            1

12345
 1234
  123
   12
    1

         */

        internal static void Pattern5()
        {
            for (int i=1; i <= 5; i++) 
            {
                for (int space = 1; space < i; space++)
                {
                    Console.Write(" ");

                }
                for (int j = 1; j <= 6 - i; j++)
                {
                    Console.Write(j + " ");
                }
                
                Console.WriteLine();
            }
        }

        // 6) WAP to print pattern

        /*
          *
         ***
        *****
         */

        internal static void Pattern6()
        {
            for (int i = 1; i <= 3; i++)
            {
                for (int space = 2; space >= i; space--)
                {
                    Console.Write(" ");

                }
                for (int j = 1; j <= (2*i-1); j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }


        // 7) WAP to print Pattern

        /*
        1 0 1 0 1
        1 0 1 0
        1 0 1
        1 0
        1
         */

        internal static void Pattern7()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 6 - i; j++)
                {
                    //if (j % 2 != 0)

                    if (j%2 == 1)
                        Console.Write(" 1 ");
                    else
                        Console.Write(" 0 ");
                }
                Console.WriteLine();
            }
        }


        // 8) WAP to print Pattern

        /*
        1 1 1 2 2
          1 2 1 2
            1 1 2
              1 2
                1

            12121
             1212
              121
               12
                1
         */

        internal static void Pattern8()
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int space = 1; space < i; space++)
                {
                    Console.Write("  ");
                }



                for (int j = 1; j <= (5 - i + 1); j++)
                {
                    if (i % 2 == 0)
                    {
                        if (j % 2 == 0)
                            Console.Write("2 ");
                        else
                            Console.Write("1 ");
                    }


                    else
                    {
                        if (j <= ((5 - i + 1) + 1) / 2)
                            Console.Write("1 ");
                        else
                            Console.Write("2 ");
                    }
                }
                Console.WriteLine();
            }
        }

        //internal static void Pattern8()
        //{
        //    int n = 5;

        //    for (int i = 1; i <= n; i++)
        //    {
        //        // spaces
        //        for (int s = 1; s < i; s++)
        //        {
        //            Console.Write(" ");
        //        }

        //        int count = n - i + 1;

        //        for (int j = 1; j <= count; j++)
        //        {
        //            if (i % 2 == 0) // even row → alternate
        //            {
        //                if (j % 2 == 0)
        //                    Console.Write("2 ");
        //                else
        //                    Console.Write("1 ");
        //            }
        //            else // odd row → first half 1, rest 2
        //            {
        //                if (j <= (count + 1) / 2)
        //                    Console.Write("1 ");
        //                else
        //                    Console.Write("2 ");
        //            }
        //        }

        //        Console.WriteLine();
        //    }
        //}


        // 9) WAP to print Pattern

        /*
        2 3 5 7 11
          2 3 5 7
            3 5 7
              3 5 
                3
         */

        internal static void Pattern9()
        {
            int[] prime = { 2, 3, 5, 7, 11 };

            for (int i = 0; i < prime.Length; i++)
            {
                // spaces
                for (int s = 0; s < i; s++)
                {
                    Console.Write("  ");
                }

                // manually control start
                int start = 0;
                if (i >= 2)
                {
                    start = 1;
                }

                // end decreases every row
                int end = prime.Length - i - 1;

                for (int j = start; j <= end; j++)
                {
                    Console.Write(prime[j] + " ");
                }

                Console.WriteLine();
            }
        }




        // 10) WAP to print Pattern

        /*
        R O H A N
          O H A N
            H A N
              A N 
                N
         */

        internal static void Pattern10()
        {
            char[] arr = { 'R', 'O', 'H', 'A', 'N' };
            int n = arr.Length;

            for (int i = 0; i < n; i++)
            {
                // spaces
                for (int s = 0; s < i; s++)
                {
                    Console.Write("  ");
                }

                // characters
                for (int j = i; j < n; j++)
                {
                    Console.Write(arr[j] + " ");
                }

                Console.WriteLine();
            }
        }

        // 11) WAP to print pattern

        /*
          *
         ***
        *****
         ***
          *
         */

        internal static void Pattern11()
        {
            int n = 3; // height of upper half

            // Upper part
            for (int i = 1; i <= n; i++)
            {
                // spaces
                for (int s = 1; s <= n - i; s++)
                {
                    Console.Write(" ");
                }

                // stars
                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            // Lower part
            for (int i = n - 1; i >= 1; i--)
            {
                // spaces
                for (int s = 1; s <= n - i; s++)
                {
                    Console.Write(" ");
                }

                // stars
                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }
    }
}
