
using System;

namespace VehicleRentalSystem
{
    public class Rental
    {
        public int BookingId { get; set; }
        public Vehicle RentedVehicle { get; set; }
        public Customer RentedCustomer { get; set; }
        public int RentalDays { get; set; }

        public decimal AdditionalCharges { get; set; }
        public decimal DiscountPercentage { get; set; }

        // Computed Property: Price Per Day * Rental Days
        public decimal TotalRentalAmount =>
            RentedVehicle.RentalPricePerDay * RentalDays;

        // Base Rental Amount
        public decimal BaseRentalAmount => TotalRentalAmount;

        // Subtotal includes additional charges
        public decimal Subtotal =>
            TotalRentalAmount + AdditionalCharges;

        public decimal DiscountAmount =>
            Subtotal * DiscountPercentage / 100;

        // GST on base rental amount as specified in computed-property formula
        public decimal GSTAmount =>
            TotalRentalAmount * Vehicle.GST_RATE / 100;

        // GST for the complete invoice, including additional charges and discount
        public decimal InvoiceGSTAmount =>
            (Subtotal - DiscountAmount) * Vehicle.GST_RATE / 100;

        public decimal FinalAmount =>
            Subtotal - DiscountAmount + InvoiceGSTAmount;

        public bool IsReturned { get; set; }

        public Rental(int bookingId, Vehicle vehicle,
            Customer customer, int rentalDays,
            decimal additionalCharges, decimal discountPercentage)
        {
            BookingId = bookingId;
            RentedVehicle = vehicle;
            RentedCustomer = customer;
            RentalDays = rentalDays;
            AdditionalCharges = additionalCharges;
            DiscountPercentage = discountPercentage;

            IsReturned = false;
        }

        public void DisplayInvoice()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("              RENTAL INVOICE");
            Console.WriteLine("========================================");

            Console.WriteLine("Booking ID          : " + BookingId);
            Console.WriteLine("Customer Name       : " + RentedCustomer.CustomerName);
            Console.WriteLine("Vehicle Name        : " + RentedVehicle.VehicleName);
            Console.WriteLine("Rental Days         : " + RentalDays);

            Console.WriteLine("----------------------------------------");

            Console.WriteLine("Base Rental Amount  : Rs. " + BaseRentalAmount);
            Console.WriteLine("Additional Charges  : Rs. " + AdditionalCharges);
            Console.WriteLine("Subtotal            : Rs. " + Subtotal);
            Console.WriteLine("Discount (" + DiscountPercentage +
                "%)      : Rs. " + DiscountAmount);

            Console.WriteLine("Taxable Amount      : Rs. " +
                (Subtotal - DiscountAmount));

            Console.WriteLine("GST (18%)           : Rs. " + InvoiceGSTAmount);

            Console.WriteLine("----------------------------------------");

            Console.WriteLine("Final Rental Amount : Rs. " + FinalAmount);

            Console.WriteLine("----------------------------------------");
        }
    }
}
