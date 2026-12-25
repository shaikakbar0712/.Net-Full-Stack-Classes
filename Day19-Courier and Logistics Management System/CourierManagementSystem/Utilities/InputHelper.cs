using System;
using CourierManagement.Exceptions;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        public static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);

                string value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    return int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid integer.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is outside the allowed range.");
                }
            }
        }

        public static double ReadPositiveDouble(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    double value = double.Parse(Console.ReadLine());

                    if (double.IsNaN(value) ||
                        double.IsInfinity(value) ||
                        value <= 0)
                    {
                        Console.WriteLine(
                            "Enter a number greater than zero."
                        );

                        continue;
                    }

                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is outside the allowed range.");
                }
            }
        }

        public static double ReadWeight()
        {
            while (true)
            {
                try
                {
                    double weight = ReadPositiveDouble("Package Weight: ");

                    if (weight > 50)
                    {
                        throw new InvalidWeightException(
                            "Package weight must be greater than 0 and not exceed 50 kg."
                        );
                    }

                    return weight;
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine(
                        "InvalidWeightException: " + ex.Message
                    );

                    Console.WriteLine(
                        "Please enter a valid package weight."
                    );
                }
            }
        }

        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    return decimal.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid amount.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Amount is outside the allowed range.");
                }
            }
        }
    }
}