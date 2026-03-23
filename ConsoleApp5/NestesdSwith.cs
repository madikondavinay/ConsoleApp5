using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class NestesdSwith
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            sbyte a = sbyte.Parse(Console.ReadLine());
            switch (a > 0) // outer switch block
            {
                case true:
                    Console.WriteLine("outer switch is exexuted");
                    Console.WriteLine(a + " is a positive number");
                    switch (a % 2 == 0)  //inner switch block
                    {
                        case true:
                            Console.WriteLine("Inner switch block is executed");
                            Console.WriteLine(a + " is an even number");
                            break;
                        case false:
                            Console.WriteLine("Inner switch block is executed");
                            Console.WriteLine(a + " is an odd number");
                            break;
                    }
                    break;
                case false:
                    Console.WriteLine("outer switch block is executed");
                    Console.WriteLine(a + " is a negative number");
                    switch (a % 2 == 0) // inner switch block
                    {
                        case true:
                            Console.WriteLine("Inner switch block is executed");
                            Console.WriteLine(a + " is an even number");
                            break;

                        case false:
                            Console.WriteLine("Inner switch block is executed");
                            break;
                    }
                    break;







            }
        }
    }
}
