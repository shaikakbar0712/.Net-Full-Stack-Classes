using System;
using System.Collections.Generic;

namespace BankingManagement
{
    public class Program
    {
        // List to store BankAccount objects
        private static List<BankAccount> accounts =
            new List<BankAccount>();

        public static void Main(string[] args)
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("         WELCOME TO ABC BANK");
            Console.WriteLine("====================================");

            // Access static method using class name
            BankAccount.DisplayBankName();

            Console.WriteLine(
                "\nUse sample account information only."
            );

            Console.WriteLine(
                "\nCreate two bank accounts to start."
            );

            // Creating first BankAccount object
            Console.WriteLine("\nFirst Bank Account");

            BankAccount firstAccount = CreateBankAccount();

            InputHelper.Pause();
            Console.Clear();

            // Creating second BankAccount object
            Console.WriteLine("\nSecond Bank Account");

            BankAccount secondAccount = CreateBankAccount();

            // Demonstrate instance and static variables
            DemonstrateVariables(
                firstAccount,
                secondAccount
            );

            InputHelper.Pause();

            int choice;

            // Do-while loop
            do
            {
                Console.Clear();

                BankAccount.DisplayMenu();

                choice = InputHelper.ReadInt(
                    "Enter your choice: "
                );

                Console.Clear();

                // Switch statement
                switch (choice)
                {
                    case 1:
                        CreateBankAccount();
                        break;

                    case 2:
                        DepositOperation();
                        break;

                    case 3:
                        WithdrawOperation();
                        break;

                    case 4:
                        CheckBalanceOperation();
                        break;

                    case 5:
                        DisplayAccountOperation();
                        break;

                    case 6:
                        DisplayTransactionOperation();
                        break;

                    case 7:
                        InterestOperation();
                        break;

                    case 8:
                        TransferOperation();
                        break;

                    case 9:
                        BankAccount.DisplayBankStatistics();
                        break;

                    case 10:
                        Console.WriteLine(
                            "Thank you for using ABC Bank!"
                        );

                        break;

                    default:
                        Console.WriteLine(
                            "Invalid menu option."
                        );

                        break;
                }

                // Break statement to exit menu
                if (choice == 10)
                {
                    break;
                }

                InputHelper.Pause();

            } while (choice != 10);
        }

        // =====================================
        // CREATE BANK ACCOUNT
        // =====================================

        private static BankAccount CreateBankAccount()
        {
            BankAccount account = new BankAccount();

            account.CreateAccount();

            // Duplicate account number validation
            while (FindAccount(account.accountNumber) != null)
            {
                Console.WriteLine(
                    "Account number already exists."
                );

                long number = InputHelper.ReadLong(
                    "Enter another account number: "
                );

                if (BankAccount.ValidateAccountNumber(number))
                {
                    account.accountNumber = number;
                }
                else
                {
                    Console.WriteLine(
                        "Invalid account number."
                    );
                }
            }

            accounts.Add(account);

            BankAccount.totalAccounts++;

            Console.WriteLine(
                "\nBank Account Created Successfully!"
            );

            account.DisplayAccountDetails();

            return account;
        }

        // =====================================
        // FIND ACCOUNT
        // FOREACH LOOP
        // =====================================

        private static BankAccount FindAccount(long number)
        {
            foreach (BankAccount account in accounts)
            {
                if (account.accountNumber == number)
                {
                    return account;
                }
            }

            return null;
        }

        // =====================================
        // SELECT ACCOUNT AND VERIFY PIN
        // =====================================

        private static BankAccount SelectAccount()
        {
            long number = InputHelper.ReadLong(
                "Enter Account Number: "
            );

            if (!BankAccount.ValidateAccountNumber(number))
            {
                Console.WriteLine("Invalid account number.");
                return null;
            }

            BankAccount account = FindAccount(number);

            if (account == null)
            {
                Console.WriteLine("Account Not Found!");
                return null;
            }

            if (!account.VerifyPin())
            {
                return null;
            }

            return account;
        }

        // =====================================
        // DEPOSIT OPERATION
        // FOR LOOP AND CONTINUE
        // =====================================

        private static void DepositOperation()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("           DEPOSIT AMOUNT");
            Console.WriteLine("====================================");

            BankAccount account = SelectAccount();

            if (account == null)
            {
                return;
            }

            int depositCount;

            while (true)
            {
                depositCount = InputHelper.ReadInt(
                    "Enter number of deposits: "
                );

                if (depositCount > 0)
                {
                    break;
                }

                Console.WriteLine(
                    "Number of deposits must be greater than zero."
                );
            }

            for (int i = 1; i <= depositCount; i++)
            {
                Console.WriteLine($"\nDeposit {i}");

                Console.Write("Enter Deposit Amount: Rs. ");

                decimal amount;

                if (!decimal.TryParse(
                    Console.ReadLine(),
                    out amount))
                {
                    Console.WriteLine(
                        "Invalid numeric input. Deposit skipped."
                    );

                    continue;
                }

                if (amount <= 0)
                {
                    Console.WriteLine(
                        "Invalid deposit amount. Deposit skipped."
                    );

                    continue;
                }

                // Calling instance method using object
                account.Deposit(amount);
            }

            Console.WriteLine(
                $"\nFinal Balance: Rs. {account.CheckBalance()}"
            );
        }

        // =====================================
        // WITHDRAW OPERATION
        // =====================================

        private static void WithdrawOperation()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("          WITHDRAW AMOUNT");
            Console.WriteLine("====================================");

            BankAccount account = SelectAccount();

            if (account == null)
            {
                return;
            }

            decimal amount = InputHelper.ReadDecimal(
                "Enter Withdrawal Amount: Rs. "
            );

            account.Withdraw(amount);
        }

        // =====================================
        // CHECK BALANCE OPERATION
        // =====================================

        private static void CheckBalanceOperation()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("           CHECK BALANCE");
            Console.WriteLine("====================================");

            BankAccount account = SelectAccount();

            if (account == null)
            {
                return;
            }

            decimal currentBalance = account.CheckBalance();

            Console.WriteLine(
                $"Account Holder: {account.accountHolderName}"
            );

            Console.WriteLine(
                $"Current Balance: Rs. {currentBalance}"
            );
        }

        // =====================================
        // DISPLAY ACCOUNT OPERATION
        // =====================================

        private static void DisplayAccountOperation()
        {
            BankAccount account = SelectAccount();

            if (account == null)
            {
                return;
            }

            account.DisplayAccountDetails();
        }

        // =====================================
        // DISPLAY TRANSACTION OPERATION
        // =====================================

        private static void DisplayTransactionOperation()
        {
            BankAccount account = SelectAccount();

            if (account == null)
            {
                return;
            }

            account.DisplayTransactions();
        }

        // =====================================
        // INTEREST OPERATION
        // =====================================

        private static void InterestOperation()
        {
            BankAccount account = SelectAccount();

            if (account == null)
            {
                return;
            }

            account.CalculateInterest();

            // Loan calculation without adding
            // another option to the banking menu

            Console.WriteLine(
                "\nDo you want to calculate loan details?"
            );

            Console.Write("Enter Y or N: ");

            string choice = Console.ReadLine();

            if (choice == "Y" || choice == "y")
            {
                LoanCalculationOperation();
            }
        }

        // =====================================
        // LOAN CALCULATION
        // OUT PARAMETER DEMONSTRATION
        // =====================================

        private static void LoanCalculationOperation()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("          LOAN CALCULATION");
            Console.WriteLine("====================================");

            decimal loanAmount;
            decimal interestRate;
            int duration;

            while (true)
            {
                loanAmount = InputHelper.ReadDecimal(
                    "Enter Loan Amount: Rs. "
                );

                if (loanAmount > 0)
                {
                    break;
                }

                Console.WriteLine("Invalid loan amount.");
            }

            while (true)
            {
                interestRate = InputHelper.ReadDecimal(
                    "Enter Annual Interest Rate (%): "
                );

                if (interestRate >= 0)
                {
                    break;
                }

                Console.WriteLine("Invalid interest rate.");
            }

            while (true)
            {
                duration = InputHelper.ReadInt(
                    "Enter Loan Duration in Years: "
                );

                if (duration > 0)
                {
                    break;
                }

                Console.WriteLine("Invalid loan duration.");
            }

            decimal totalInterest;
            decimal totalRepayment;
            decimal monthlyInstallment;

            // Static method with out parameters
            BankAccount.CalculateLoanDetails(
                loanAmount,
                interestRate,
                duration,
                out totalInterest,
                out totalRepayment,
                out monthlyInstallment
            );

            Console.WriteLine("====================================");
            Console.WriteLine("             LOAN DETAILS");
            Console.WriteLine("====================================");

            Console.WriteLine(
                $"Loan Amount         : Rs. {loanAmount}"
            );

            Console.WriteLine(
                $"Annual Interest Rate: {interestRate}%"
            );

            Console.WriteLine(
                $"Loan Duration       : {duration} Years"
            );

            Console.WriteLine(
                $"Total Interest      : Rs. {totalInterest}"
            );

            Console.WriteLine(
                $"Total Repayment     : Rs. {totalRepayment}"
            );

            Console.WriteLine(
                $"Monthly Installment : Rs. {monthlyInstallment}"
            );
        }

        // =====================================
        // FUND TRANSFER OPERATION
        // =====================================

        private static void TransferOperation()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("            FUND TRANSFER");
            Console.WriteLine("====================================");

            Console.WriteLine("Enter Sender Account Information");

            BankAccount sender = SelectAccount();

            if (sender == null)
            {
                return;
            }

            long receiverNumber = InputHelper.ReadLong(
                "Enter Receiver Account Number: "
            );

            BankAccount receiver = FindAccount(receiverNumber);

            if (receiver == null)
            {
                Console.WriteLine(
                    "Receiver Account Not Found!"
                );

                return;
            }

            decimal amount = InputHelper.ReadDecimal(
                "Enter Transfer Amount: Rs. "
            );

            sender.TransferAmount(receiver, amount);
        }

        // =====================================
        // VARIABLE DEMONSTRATION
        // =====================================

        private static void DemonstrateVariables(
            BankAccount firstAccount,
            BankAccount secondAccount)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("      INSTANCE VARIABLE DEMO");
            Console.WriteLine("====================================");

            Console.WriteLine("\nFirst Account Object");

            Console.WriteLine(
                $"Account Number: {firstAccount.accountNumber}"
            );

            Console.WriteLine(
                $"Account Holder: {firstAccount.accountHolderName}"
            );

            Console.WriteLine(
                $"Balance: Rs. {firstAccount.balance}"
            );

            Console.WriteLine("\nSecond Account Object");

            Console.WriteLine(
                $"Account Number: {secondAccount.accountNumber}"
            );

            Console.WriteLine(
                $"Account Holder: {secondAccount.accountHolderName}"
            );

            Console.WriteLine(
                $"Balance: Rs. {secondAccount.balance}"
            );

            Console.WriteLine(
                "\nInstance variables have separate copies."
            );

            // Static variables demonstration
            Console.WriteLine("====================================");
            Console.WriteLine("       STATIC VARIABLE DEMO");
            Console.WriteLine("====================================");

            Console.WriteLine(
                $"Shared Bank Name: {BankAccount.bankName}"
            );

            Console.WriteLine(
                $"Total Accounts: {BankAccount.totalAccounts}"
            );

            Console.WriteLine(
                $"Total Transactions: {BankAccount.totalTransactions}"
            );

            Console.WriteLine(
                "Static variables have a single shared copy."
            );

            // Value type demonstration
            Console.WriteLine("====================================");
            Console.WriteLine("          VALUE TYPE DEMO");
            Console.WriteLine("====================================");

            decimal copiedBalance = firstAccount.balance;

            copiedBalance = copiedBalance + 100m;

            Console.WriteLine(
                $"Original Balance: Rs. {firstAccount.balance}"
            );

            Console.WriteLine(
                $"Copied Balance: Rs. {copiedBalance}"
            );

            Console.WriteLine(
                "Changing the copied value does not affect the original."
            );

            // Reference type demonstration
            Console.WriteLine("====================================");
            Console.WriteLine("        REFERENCE TYPE DEMO");
            Console.WriteLine("====================================");

            BankAccount accountReference = firstAccount;

            Console.WriteLine(
                $"Original Object: {firstAccount.accountNumber}"
            );

            Console.WriteLine(
                $"Reference Object: {accountReference.accountNumber}"
            );

            if (firstAccount == accountReference)
            {
                Console.WriteLine(
                    "Both references point to the same object."
                );
            }
        }
    }
}