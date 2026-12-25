
using System;

namespace VehicleRentalSystem
{
    public class Customer
    {
        // Auto-Implemented Properties
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }

        public int Age { get; set; }
        public string City { get; set; }

        private string customerPin;

        // Write-Only Property
        public string CustomerPin
        {
            set
            {
                bool valid = value != null && value.Length == 4;

                if (valid)
                {
                    foreach (char digit in value)
                    {
                        if (digit < '0' || digit > '9')
                        {
                            valid = false;
                            break;
                        }
                    }
                }

                if (valid)
                {
                    customerPin = value;
                    Console.WriteLine("Customer PIN saved successfully.");
                }
                else
                {
                    customerPin = "";
                    Console.WriteLine("PIN must contain exactly four digits.");
                }
            }
        }

        // Parameterless Constructor
        public Customer()
        {
            CustomerName = "Unknown";
            CustomerEmail = "Not Provided";
            PhoneNumber = "Not Provided";
            Age = 18;
            City = "Not Provided";
        }

        // Parameterized Constructor
        public Customer(string customerName, string email,
            string phoneNumber, int age, string city)
        {
            CustomerName = customerName;
            CustomerEmail = email;
            PhoneNumber = phoneNumber;
            Age = age;
            City = city;
        }

        // Named Arguments Demonstration
        public static Customer RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            Customer customer = new Customer(
                customerName, email, phoneNumber, age, city);

            Console.WriteLine("\nCustomer Registered Successfully!");
            customer.DisplayCustomerDetails();

            return customer;
        }

        public void DisplayCustomerDetails()
        {
            Console.WriteLine("\nCustomer Name  : " + CustomerName);
            Console.WriteLine("Customer Email : " + CustomerEmail);
            Console.WriteLine("Phone Number   : " + PhoneNumber);
            Console.WriteLine("Age            : " + Age);
            Console.WriteLine("City           : " + City);

            // PIN is intentionally never displayed.
        }
    }
}
