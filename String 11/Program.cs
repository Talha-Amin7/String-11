using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace String_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Loop File - 11 (Strings)";

            //-------------------------- Question 1 ----------------------------

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Question 1 ");
            Console.ResetColor();





            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();




            //-------------------------- Question 1----------------------------

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Question 1");
            Console.ResetColor();


            Console.Write("Please enter string to convert into ascii code : ");
            string str=Console.ReadLine();

            int a = 0;

            while(a<str.Length)
            {
                int ascii = str[a];

                Console.WriteLine($"{str[a]} \t:\t {ascii}");

                a++;
            }


            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();


            //-------------------------- Question 2----------------------------

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Question 2 ");
            Console.ResetColor();


            Console.Write("Please Enter String to count speacial character : ");
            string str1=Console.ReadLine();

            int b = 0;

            int specialCount = 0;

            while (b<str1.Length)
            {
                if ((str1[b] >= 33 && str1[b] <=47) || (str1[b] >= 58 && str1[b] <= 64) || (str1[b] >= 91 && str1[b] <= 96) || (str1[b] >= 123 && str1[b] <= 126))
                {
                    specialCount++;

                }

                b++;
            }

            Console.WriteLine($"Special Symbols : {specialCount}");




            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();





            Console.ReadLine();
        }
    }
}
