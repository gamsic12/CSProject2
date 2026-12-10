using System;
using System.Collections.Generic;
using System.Text;

namespace CSPractice
{
    internal class PrintScreen
    {

        public static void Print()
        {
            bool grondColor = true;
            while (true)
            {
                Thread.Sleep(1000);

                Console.Clear();

                if (!grondColor)
                {
                    Console.ForegroundColor = ConsoleColor.Green;

                    Console.WriteLine("======================");

                    Console.ForegroundColor = ConsoleColor.Blue;

                    Console.WriteLine("      My Game       ");

                    Console.ForegroundColor = ConsoleColor.Green;

                    Console.WriteLine("======================");

                    Console.ForegroundColor = ConsoleColor.White;

                    grondColor = true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("======================");

                    Console.ForegroundColor = ConsoleColor.Blue;

                    Console.WriteLine("      My Game       ");

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("======================");
                    Console.ForegroundColor = ConsoleColor.White;
                    grondColor = false;


                }


            }


            Console.ForegroundColor = ConsoleColor.White;

        }

        static void 녹색으로간다()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
        }

        static void 노랑으로간다()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
    }
}
