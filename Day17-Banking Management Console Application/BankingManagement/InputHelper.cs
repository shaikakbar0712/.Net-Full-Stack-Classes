using System;

namespace BankingManagement
{
    public class InputHelper
    {
        public static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }

                Console.WriteLine("Invalid integer input.");
            }
        }

        public static long ReadLong(string message)
        {
            long value;

            while (true)
            {
                Console.Write(message);

                if (long.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }

                Console.WriteLine("Invalid numeric input.");
            }
        }

        public static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }

                Console.WriteLine("Invalid amount.");
            }
        }

        public static string ReadString(string message)
        {
            string value;

            while (true)
            {
                Console.Write(message);
                value = Console.ReadLine();

                if (value != null && value != "")
                {
                    return value;
                }

                Console.WriteLine("Input cannot be empty.");
            }
        }

        public static char ReadGender()
        {
            while (true)
            {
                Console.Write("Enter Gender (M/F/O): ");

                // Console.Read returns an integer
                int ch = Console.Read();

                Console.ReadLine();

                // Explicit type casting
                char gender = (char)ch;

                Console.WriteLine(
                    $"Integer Value: {ch}"
                );

                if (gender == 'M' || gender == 'F' ||
                    gender == 'O' || gender == 'm' ||
                    gender == 'f' || gender == 'o')
                {
                    return gender;
                }

                Console.WriteLine("Invalid gender.");
            }
        }

        public static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}