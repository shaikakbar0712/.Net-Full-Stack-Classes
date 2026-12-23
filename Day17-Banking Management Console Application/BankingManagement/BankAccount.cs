using System;
using System.Collections.Generic;

namespace BankingManagement
{
    public class BankAccount
    {
        // =====================================
        // INSTANCE VARIABLES
        // =====================================

        public long accountNumber;
        public string accountHolderName;
        public decimal balance;
        public string accountType;
        public int age;
        public char gender;
        public bool isActive;

        private int accountPin;
        private DateTime lockedUntil;

        // =====================================
        // STATIC VARIABLES
        // =====================================

        public static string bankName = "ABC Bank";
        public static int totalAccounts = 0;
        public static int totalTransactions = 0;

        // =====================================
        // CONSTANT AND READONLY FIELDS
        // =====================================

        public const decimal MINIMUM_BALANCE = 500m;
        public const decimal MAXIMUM_WITHDRAWAL = 25000m;

        public readonly DateTime accountCreatedDate =
            DateTime.Today;

        // Transaction history for each account
        private List<Transaction> transactions =
            new List<Transaction>();

        // =====================================
        // CREATE ACCOUNT
        // =====================================

        public void CreateAccount()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("        CREATE BANK ACCOUNT");
            Console.WriteLine("====================================");

            // Account number validation
            while (true)
            {
                accountNumber = InputHelper.ReadLong(
                    "Enter Account Number: "
                );

                if (ValidateAccountNumber(accountNumber))
                {
                    break;
                }

                Console.WriteLine(
                    "Enter a valid 10-digit account number."
                );
            }

            accountHolderName = InputHelper.ReadString(
                "Enter Account Holder Name: "
            );

            // Age validation
            while (true)
            {
                age = InputHelper.ReadInt("Enter Age: ");

                if (age > 0 && age <= 120)
                {
                    break;
                }

                Console.WriteLine("Invalid age.");
            }

            gender = InputHelper.ReadGender();

            // Switch statement for account type
            while (true)
            {
                Console.WriteLine("\nSelect Account Type");
                Console.WriteLine("1. Savings Account");
                Console.WriteLine("2. Current Account");
                Console.WriteLine("3. Salary Account");

                int choice = InputHelper.ReadInt(
                    "Enter your choice: "
                );

                switch (choice)
                {
                    case 1:
                        accountType = "Savings";
                        break;

                    case 2:
                        accountType = "Current";
                        break;

                    case 3:
                        accountType = "Salary";
                        break;

                    default:
                        Console.WriteLine("Invalid account type.");
                        continue;
                }

                break;
            }

            // Initial balance validation
            while (true)
            {
                balance = InputHelper.ReadDecimal(
                    "Enter Initial Deposit: Rs. "
                );

                if (balance >= MINIMUM_BALANCE)
                {
                    break;
                }

                Console.WriteLine(
                    "Minimum balance must be Rs. 500."
                );
            }

            // Create sample PIN
            while (true)
            {
                accountPin = InputHelper.ReadInt(
                    "Create a sample 4-digit PIN: "
                );

                if (accountPin >= 1000 && accountPin <= 9999)
                {
                    break;
                }

                Console.WriteLine("Enter a valid 4-digit PIN.");
            }

            isActive = true;
        }

        // =====================================
        // PIN VERIFICATION
        // WHILE LOOP AND BREAK
        // =====================================

        public bool VerifyPin()
        {
            // if statement
            if (!isActive)
            {
                Console.WriteLine("Warning: Account is inactive.");
                return false;
            }

            if (DateTime.Now < lockedUntil)
            {
                Console.WriteLine("Account Temporarily Locked");

                Console.WriteLine(
                    $"Try again after: {lockedUntil}"
                );

                return false;
            }

            int attempts = 0;
            bool authenticated = false;

            while (attempts < 3)
            {
                Console.Write("Enter Account PIN: ");

                int enteredPin;

                bool validInput = int.TryParse(
                    Console.ReadLine(),
                    out enteredPin
                );

                if (validInput && enteredPin == accountPin)
                {
                    authenticated = true;

                    Console.WriteLine(
                        "Authentication Successful!"
                    );

                    break;
                }

                attempts++;

                Console.WriteLine("Incorrect PIN!");

                Console.WriteLine(
                    $"Remaining Attempts: {3 - attempts}"
                );
            }

            if (!authenticated)
            {
                lockedUntil = DateTime.Now.AddMinutes(1);

                Console.WriteLine("Account Temporarily Locked");

                Console.WriteLine(
                    "Please try again after one minute."
                );
            }

            return authenticated;
        }

        // =====================================
        // DEPOSIT
        // IF AND IF-ELSE
        // =====================================

        public void Deposit(decimal amount)
        {
            if (!isActive)
            {
                Console.WriteLine("Warning: Account is inactive.");
                return;
            }

            if (amount > 0)
            {
                decimal previousBalance = balance;

                // ref parameter demonstration
                UpdateBalance(ref balance, amount);

                totalTransactions++;

                AddTransaction(
                    totalTransactions,
                    "Deposit",
                    amount
                );

                DisplayTransactionDetails(
                    "Deposit",
                    amount,
                    previousBalance
                );
            }
            else
            {
                Console.WriteLine(
                    "Deposit amount must be greater than zero."
                );
            }
        }

        // =====================================
        // WITHDRAW
        // NESTED IF-ELSE
        // =====================================

        public void Withdraw(decimal amount)
        {
            if (isActive)
            {
                if (amount > 0)
                {
                    if (amount <= MAXIMUM_WITHDRAWAL)
                    {
                        if (amount <= balance)
                        {
                            if (balance - amount >= MINIMUM_BALANCE)
                            {
                                decimal previousBalance = balance;

                                UpdateBalance(ref balance, -amount);

                                totalTransactions++;

                                AddTransaction(
                                    totalTransactions,
                                    "Withdrawal",
                                    amount
                                );

                                DisplayTransactionDetails(
                                    "Withdrawal",
                                    amount,
                                    previousBalance
                                );
                            }
                            else
                            {
                                Console.WriteLine(
                                    "Minimum balance of Rs. 500 must be maintained."
                                );
                            }
                        }
                        else
                        {
                            Console.WriteLine(
                                "Insufficient Balance!"
                            );
                        }
                    }
                    else
                    {
                        Console.WriteLine(
                            "Maximum withdrawal limit is Rs. 25000."
                        );
                    }
                }
                else
                {
                    Console.WriteLine(
                        "Withdrawal amount must be greater than zero."
                    );
                }
            }
            else
            {
                Console.WriteLine(
                    "Warning: Account is inactive."
                );
            }
        }

        // =====================================
        // CHECK BALANCE
        // METHOD WITH RETURN VALUE
        // =====================================

        public decimal CheckBalance()
        {
            return balance;
        }

        // =====================================
        // CUSTOMER CATEGORY
        // ELSE-IF STATEMENT
        // =====================================

        public string GetCustomerCategory()
        {
            if (balance >= 100000m)
            {
                return "Platinum";
            }
            else if (balance >= 50000m)
            {
                return "Gold";
            }
            else if (balance >= 10000m)
            {
                return "Silver";
            }
            else
            {
                return "Regular";
            }
        }

        // =====================================
        // DISPLAY ACCOUNT DETAILS
        // =====================================

        public void DisplayAccountDetails()
        {
            string status;

            if (isActive)
            {
                status = "Active";
            }
            else
            {
                status = "Inactive";
            }

            Console.WriteLine("====================================");
            Console.WriteLine("         BANK ACCOUNT DETAILS");
            Console.WriteLine("====================================");

            Console.WriteLine($"Bank Name       : {bankName}");
            Console.WriteLine($"Account Number  : {accountNumber}");
            Console.WriteLine($"Account Holder  : {accountHolderName}");
            Console.WriteLine($"Account Type    : {accountType}");
            Console.WriteLine($"Age             : {age}");
            Console.WriteLine($"Gender          : {gender}");
            Console.WriteLine($"Account Balance : Rs. {balance}");
            Console.WriteLine($"Account Status  : {status}");
            Console.WriteLine($"Customer Type   : {GetCustomerCategory()}");
            Console.WriteLine($"Created Date    : {accountCreatedDate}");

            if (!isActive)
            {
                Console.WriteLine(
                    "Warning: Account is inactive."
                );
            }
        }

        // =====================================
        // ADD TRANSACTION
        // =====================================

        private void AddTransaction(
            int id,
            string type,
            decimal amount)
        {
            Transaction transaction = new Transaction(
                id,
                type,
                amount,
                balance
            );

            transactions.Add(transaction);
        }

        // =====================================
        // DISPLAY TRANSACTION DETAILS
        // =====================================

        private void DisplayTransactionDetails(
            string type,
            decimal amount,
            decimal previousBalance)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("         TRANSACTION DETAILS");
            Console.WriteLine("====================================");

            Console.WriteLine($"Transaction Type : {type}");
            Console.WriteLine($"{type} Amount : Rs. {amount}");
            Console.WriteLine($"Previous Balance : Rs. {previousBalance}");
            Console.WriteLine($"Updated Balance  : Rs. {balance}");

            Console.WriteLine(
                "\nTransaction Completed Successfully!"
            );
        }

        // =====================================
        // TRANSACTION HISTORY
        // FOREACH LOOP
        // =====================================

        public void DisplayTransactions()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("        TRANSACTION HISTORY");
            Console.WriteLine("====================================");

            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Account Holder: {accountHolderName}");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions available.");
                return;
            }

            foreach (Transaction transaction in transactions)
            {
                transaction.DisplayTransaction();
            }

            Console.WriteLine("------------------------------------");

            Console.WriteLine(
                $"Total Account Transactions: {transactions.Count}"
            );
        }

        // =====================================
        // SWITCH EXPRESSION
        // =====================================

        public decimal GetInterestRate()
        {
            decimal interestRate = accountType switch
            {
                "Savings" => 4m,
                "Current" => 0m,
                "Salary" => 3.5m,
                _ => 0m
            };

            return interestRate;
        }

        // =====================================
        // PASS BY VALUE
        // =====================================

        public static decimal CalculateAnnualInterest(
            decimal balance,
            decimal interestRate)
        {
            decimal interestAmount =
                (balance * interestRate) / 100m;

            return interestAmount;
        }

        // =====================================
        // CALCULATE INTEREST
        // FOR LOOP
        // =====================================

        public void CalculateInterest()
        {
            decimal interestRate = GetInterestRate();

            decimal interestAmount = CalculateAnnualInterest(
                balance,
                interestRate
            );

            Console.WriteLine("====================================");
            Console.WriteLine("        INTEREST CALCULATION");
            Console.WriteLine("====================================");

            Console.WriteLine($"Balance         : Rs. {balance}");
            Console.WriteLine($"Interest Rate   : {interestRate}%");
            Console.WriteLine($"Interest Amount : Rs. {interestAmount}");
            Console.WriteLine($"Original Balance: Rs. {balance}");

            Console.WriteLine(
                "\nPass by Value: Original balance remains unchanged."
            );

            decimal projectedBalance = balance;

            Console.WriteLine("\n5-Year Compound Interest Projection");
            Console.WriteLine("------------------------------------");

            for (int year = 1; year <= 5; year++)
            {
                decimal interest = CalculateAnnualInterest(
                    projectedBalance,
                    interestRate
                );

                projectedBalance = projectedBalance + interest;

                Console.WriteLine(
                    $"Year {year}: Rs. {projectedBalance}"
                );
            }

            Console.WriteLine(
                $"\nActual Account Balance: Rs. {balance}"
            );
        }

        // =====================================
        // REF PARAMETER
        // =====================================

        public static void UpdateBalance(
            ref decimal balance,
            decimal transactionAmount)
        {
            balance = balance + transactionAmount;
        }

        // =====================================
        // OUT PARAMETERS
        // =====================================

        public static void CalculateLoanDetails(
            decimal loanAmount,
            decimal annualInterestRate,
            int loanDuration,
            out decimal totalInterest,
            out decimal totalRepayment,
            out decimal monthlyInstallment)
        {
            totalInterest =
                (loanAmount * annualInterestRate * loanDuration)
                / 100m;

            totalRepayment = loanAmount + totalInterest;

            monthlyInstallment =
                totalRepayment / (loanDuration * 12m);
        }

        // =====================================
        // FUND TRANSFER
        // =====================================

        public void TransferAmount(
            BankAccount receiver,
            decimal amount)
        {
            if (receiver == null)
            {
                Console.WriteLine("Receiver account not found.");
                return;
            }

            if (!ValidateAccountNumber(accountNumber) ||
                !ValidateAccountNumber(receiver.accountNumber))
            {
                Console.WriteLine("Invalid account number.");
                return;
            }

            if (!isActive || !receiver.isActive)
            {
                Console.WriteLine(
                    "Sender or receiver account is inactive."
                );

                return;
            }

            if (accountNumber == receiver.accountNumber)
            {
                Console.WriteLine(
                    "Cannot transfer to the same account."
                );

                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine(
                    "Transfer amount must be greater than zero."
                );

                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Insufficient Balance!");
                return;
            }

            if (balance - amount < MINIMUM_BALANCE)
            {
                Console.WriteLine(
                    "Minimum balance of Rs. 500 must be maintained."
                );

                return;
            }

            decimal previousBalance = balance;

            // Deduct amount from sender
            UpdateBalance(ref balance, -amount);

            // Add amount to receiver
            UpdateBalance(ref receiver.balance, amount);

            totalTransactions++;

            int transactionId = totalTransactions;

            // Sender transaction history
            AddTransaction(
                transactionId,
                "Transfer (Sent)",
                amount
            );

            // Receiver transaction history
            receiver.AddTransaction(
                transactionId,
                "Transfer (Received)",
                amount
            );

            Console.WriteLine("====================================");
            Console.WriteLine("          FUND TRANSFER DETAILS");
            Console.WriteLine("====================================");

            Console.WriteLine($"Transaction ID  : {transactionId}");
            Console.WriteLine($"Sender Account  : {accountNumber}");
            Console.WriteLine($"Receiver Account: {receiver.accountNumber}");
            Console.WriteLine($"Receiver Name   : {receiver.accountHolderName}");
            Console.WriteLine($"Transfer Amount : Rs. {amount}");
            Console.WriteLine($"Previous Balance: Rs. {previousBalance}");
            Console.WriteLine($"Updated Balance : Rs. {balance}");

            Console.WriteLine(
                "\nFund Transfer Completed Successfully!"
            );
        }

        // =====================================
        // STATIC METHOD - DISPLAY BANK NAME
        // =====================================

        public static void DisplayBankName()
        {
            Console.WriteLine($"Bank Name: {bankName}");
        }

        // =====================================
        // STATIC METHOD - BANK STATISTICS
        // =====================================

        public static void DisplayBankStatistics()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("           BANK STATISTICS");
            Console.WriteLine("====================================");

            Console.WriteLine($"Bank Name          : {bankName}");
            Console.WriteLine($"Total Accounts     : {totalAccounts}");
            Console.WriteLine($"Total Transactions : {totalTransactions}");
        }

        // =====================================
        // STATIC METHOD - ACCOUNT VALIDATION
        // =====================================

        public static bool ValidateAccountNumber(long number)
        {
            if (number >= 1000000000L &&
                number <= 9999999999L)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // =====================================
        // STATIC METHOD - DISPLAY MENU
        // =====================================

        public static void DisplayMenu()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("     BANKING MANAGEMENT SYSTEM");
            Console.WriteLine("====================================");

            Console.WriteLine("1. Create Bank Account");
            Console.WriteLine("2. Deposit Amount");
            Console.WriteLine("3. Withdraw Amount");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Display Account Details");
            Console.WriteLine("6. Display Transaction History");
            Console.WriteLine("7. Calculate Interest");
            Console.WriteLine("8. Transfer Amount");
            Console.WriteLine("9. Display Bank Statistics");
            Console.WriteLine("10. Exit");

            Console.WriteLine("====================================");
        }
    }
}