using System;
namespace upg6._12
{
    class Program
    {
        static void Triangel(int storlek)
        {
            for (int i = 0; i < storlek; i++)
            {
                for (int j = 0; j < storlek - i - 1; j++)
                {
                    Console.Write(" ");
                }

                for(int x = 0; x < i * 2 + 1; x++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Vilken storlek ska triangeln ha?");
            int stor = int.Parse(Console.ReadLine());

            Triangel(stor);
        }
    }
}