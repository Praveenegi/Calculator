using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator.Utilities
{
    internal class InputHelper
    {
        public static int ReadInt()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Invalid input. Try again:");
            }
        }

        public static string ReadString()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Input cannot be empty:");
            }
        }
    }
}
