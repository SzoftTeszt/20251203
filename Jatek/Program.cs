using System;

namespace MyApp
{
    internal class Program
    {
        static int maxSor = 20;
        static int maxOszlop = 70;
        static void PalyaKiRajzolasa() { 
            Console.Clear();
            //for (int i = 1; i < 255; i++)
            //    Console.WriteLine(""+i+":"+(char)i);
            //Console.Write((char)201);

        }

        static void LovedekHalad(int sor, int oszlop) {
            Console.ForegroundColor = ConsoleColor.Red;
            
            Console.SetCursorPosition(sor + 2, oszlop - 1);
            Console.Write("|");

            for (int i = oszlop - 2; i >= 0; i--) {
                Console.SetCursorPosition(sor + 2, i);
                Console.Write("|");
                System.Threading.Thread.Sleep(50);
                Console.SetCursorPosition(sor + 2, i+1);
                Console.Write(" ");
            }

            Console.ForegroundColor = ConsoleColor.Green;
        }
        static void Main(string[] args)
        {
            PalyaKiRajzolasa();


            int x = 10;
            int y = 5;
            Console.SetCursorPosition(x, y);
            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Green;
            //Console.Write("*");

            Console.SetCursorPosition(x, y);
            Console.Write("OOOOO");

            ConsoleKeyInfo key = new ConsoleKeyInfo();
            do
            {
                int oldX = x;
                int oldY = y;

                if (Console.KeyAvailable)
                {
                    key = Console.ReadKey(true);
                }
                else
                {
                    continue;
                }

                if (key.Key == ConsoleKey.RightArrow)
                    if (x < maxOszlop - 6) x++;

                if (key.Key == ConsoleKey.LeftArrow)
                    if (x > 0) x--;

                if (key.Key == ConsoleKey.UpArrow)
                    if (y > 0) y--;

                if (key.Key == ConsoleKey.DownArrow)
                    if (y < maxSor - 1) y++;

                if (key.Key == ConsoleKey.Spacebar) LovedekHalad(x,y);

                Console.SetCursorPosition(oldX, oldY);
                Console.Write("     ");
                Console.SetCursorPosition(x, y);
                Console.Write("OOOOO");



            } while (key.Key != ConsoleKey.Escape);


        }
    }
}