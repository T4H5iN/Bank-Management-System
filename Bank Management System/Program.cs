using Bank_Management_System;
using System;

namespace Bank_Management_System
{
    class Program
    {
        public static void Main(String[] args)
        {
            Jsonier jsn=new Jsonier();

            while (true)
            {
                Console.WriteLine("\nBank Management System\n");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Show Single Account");
                Console.WriteLine("3. Show All Accounts");
                Console.WriteLine("4. Withdraw Money");
                Console.WriteLine("5. Deposit Money");
                Console.WriteLine("6. Remove Account");
                Console.WriteLine("7. Transaction History");
                Console.WriteLine("8. Exit");
                Console.Write("Select an option: ");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        jsn.AddAccount();
                        break;
                    case "2":
                        jsn.ReadOneAccount();
                        break;
                    case "3":
                        jsn.ReadAllAccounts();
                        break;
                    case "4":
                        jsn.SubMoney();
                        break;
                    case "5":
                        jsn.AddMoney();
                        break;
                    case "6":
                        jsn.RemoveCustomer();
                        break;
                    case "7":
                        jsn.ShowTransactionHistory();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Invalid selection.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}