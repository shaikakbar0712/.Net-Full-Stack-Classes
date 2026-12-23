using System;

namespace BankingManagement
{
    public class Transaction
    {
        public int transactionId;
        public string transactionType;
        public decimal transactionAmount;
        public DateTime transactionDateTime;
        public decimal remainingBalance;

        // Constructor
        public Transaction(
            int id,
            string type,
            decimal amount,
            decimal balance)
        {
            transactionId = id;
            transactionType = type;
            transactionAmount = amount;
            transactionDateTime = DateTime.Now;
            remainingBalance = balance;
        }

        // Non-static method
        public void DisplayTransaction()
        {
            Console.WriteLine("------------------------------------");

            Console.WriteLine(
                $"Transaction ID    : {transactionId}"
            );

            Console.WriteLine(
                $"Transaction Type  : {transactionType}"
            );

            Console.WriteLine(
                $"Transaction Amount: Rs. {transactionAmount}"
            );

            Console.WriteLine(
                $"Date and Time     : {transactionDateTime}"
            );

            Console.WriteLine(
                $"Remaining Balance : Rs. {remainingBalance}"
            );
        }
    }
}