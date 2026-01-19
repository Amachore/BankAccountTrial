/*Problem: Create a program that manages a bank account system. • 	Users can create an account with a name and starting balance. • 	They can deposit money, withdraw money, and check their balance. • 	The system should prevent withdrawals that exceed the balance. • 	Show all accounts with their current balances. */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BankAccountTrial
{
    class BankAccount
    {
        public string Owner { get; }
        public decimal Balance { get; private set; }

        public BankAccount(string owner, decimal balance)
        {
            Owner = owner;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= Balance) Balance -= amount;
            else Console.WriteLine("Insufficient funds");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<BankAccount> accounts = new List<BankAccount>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nWelcome to Vaughn's Bank!");
                Console.WriteLine("-------------------------");
                Console.WriteLine("What would you like to do today?");
                Console.WriteLine("1. Create Account\n2. Deposit Money\n3. Withdraw Money\n4. Check Balance\n5. Show All Accounts\n6. Exit");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Enter account owner: ");
                    string owner = Console.ReadLine();
                    Console.Write("Enter starting balance: ");
                    decimal balance = decimal.Parse(Console.ReadLine());
                    accounts.Add(new BankAccount(owner, balance));
                    Console.WriteLine("Account created successfully.");
                }
                else if (choice == "2")
                {
                    Console.Write("Enter account owner: ");
                    string owner = Console.ReadLine();
                    BankAccount acc = accounts.FirstOrDefault(a => a.Owner == owner);
                    if (acc != null)
                    {
                        Console.Write("Enter deposit amount: ");
                        decimal amount = decimal.Parse(Console.ReadLine());
                        acc.Deposit(amount);
                        Console.WriteLine("Deposit successful.");
                    }
                    else Console.WriteLine("Account not found.");
                }
                else if (choice == "3")
                {
                    Console.Write("Enter account owner: ");
                    string owner = Console.ReadLine();
                    BankAccount acc = accounts.FirstOrDefault(a => a.Owner == owner);
                    if (acc != null)
                    {
                        Console.Write("Enter withdrawal amount: ");
                        decimal amount = decimal.Parse(Console.ReadLine());
                        acc.Withdraw(amount);
                    }
                    else Console.WriteLine("Account not found.");
                }
                else if (choice == "4")
                {
                    Console.Write("Enter account owner: ");
                    string owner = Console.ReadLine();
                    BankAccount acc = accounts.FirstOrDefault(a => a.Owner == owner);
                    if (acc != null) Console.WriteLine($"{acc.Owner} - Balance: {acc.Balance}");
                    else Console.WriteLine("Account not found.");
                }
                else if (choice == "5")
                {
                    foreach (BankAccount acc in accounts.OrderBy(a => a.Owner))
                    {
                        Console.WriteLine($"{acc.Owner} - Balance: {acc.Balance}");
                    }
                }
                else if (choice == "6")
                {
                    Console.WriteLine("Goodbye!");
                    running = false;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }
    }
}