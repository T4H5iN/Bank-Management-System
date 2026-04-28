using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Bank_Management_System
{
    internal class Jsonier
    {
        private string jsonFile = @"C:\Users\000\source\repos\Bank Management System\Bank Management System\data.json";

        public void CreateJSON()
        {
            if (!File.Exists(jsonFile))
            {
                String demo = "{\n \"accounts\":[]\n}";
                File.WriteAllText(jsonFile, demo);
            }
        }

        public void ReadAllAccounts()
        {
            CreateJSON();

            var json = File.ReadAllText(jsonFile);
            try
            {
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                if (accArray != null && accArray.Count > 0)
                {
                    Console.WriteLine("Accounts");
                    foreach (var account in accArray)
                    {
                        Console.WriteLine("\nAccount Number: " + account["accountNumber"]);
                        Console.WriteLine("Account Holder: " + account["accountHolderName"]);
                        Console.WriteLine("Balance       : " + account["balance"]);
                    }
                }
                else
                {
                    Console.WriteLine("No accounts found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to read JSON: " + ex.Message);
            }
        }

        public void ReadOneAccount()
        {
            Console.WriteLine("Enter Account Number: ");
            string targetAccountNumber = Console.ReadLine();

            CreateJSON();

            var json = File.ReadAllText(jsonFile);
            try
            {
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                if (accArray != null && accArray.Count > 0)
                {
                    bool accountFound = false;

                    foreach (var account in accArray)
                    {
                        if (account["accountNumber"].ToString() == targetAccountNumber)
                        {
                            Console.WriteLine("\nAccount Details for " + targetAccountNumber);
                            Console.WriteLine("Account Number: " + account["accountNumber"]);
                            Console.WriteLine("Account Holder: " + account["accountHolderName"]);
                            Console.WriteLine("Balance       : " + account["balance"]);

                            accountFound = true;
                            break;
                        }
                    }

                    if (!accountFound)
                    {
                        Console.WriteLine("Account number '" + targetAccountNumber + "' was not found.");
                    }
                }
                else
                {
                    Console.WriteLine("No accounts found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to read JSON: " + ex.Message);
            }
        }

        public void AddAccount()
        {
            CreateJSON();

            Console.WriteLine("Enter Account Number: ");
            var accNumber = Console.ReadLine();

            try
            {
                var json = File.ReadAllText(jsonFile);
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                bool accountExists = false;
                if (accArray != null)
                {
                    foreach (var account in accArray)
                    {
                        if (account["accountNumber"].ToString() == accNumber)
                        {
                            accountExists = true;
                            break;
                        }
                    }
                }

                if (accountExists)
                {
                    Console.WriteLine("Error: An account with the number '" + accNumber + "' already exists!");
                    Console.WriteLine("Please try again.");
                    return;
                }

                Console.WriteLine("Enter Account Holder Name: ");
                var accName = Console.ReadLine();

                Console.WriteLine("Enter Initial Deposit: ");
                double balance = 0;
                double.TryParse(Console.ReadLine(), out balance);

                var newAcc = new JObject();

                newAcc["accountNumber"] = accNumber;
                newAcc["accountHolderName"] = accName;
                newAcc["balance"] = balance;
                newAcc["transactions"] = new JArray();

                accArray.Add(newAcc);
                jObject["accounts"] = accArray;

                string newJsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(jObject, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(jsonFile, newJsonResult);

                Console.WriteLine("\nSuccess! Customer added to the database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Add Error: " + ex.Message);
            }
        }

        public void AddMoney()
        {
            CreateJSON();

            Console.Write("Enter Account Number: ");
            string accNumber = Console.ReadLine();

            Console.Write("Enter Amount to Add: ");
            if (!double.TryParse(Console.ReadLine(), out double amountToAdd) || amountToAdd <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            try
            {
                var json = File.ReadAllText(jsonFile);
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                bool accountFound = false;

                foreach (var account in accArray)
                {
                    if (account["accountNumber"].ToString() == accNumber)
                    {
                        double currentBalance = (double)account["balance"];
                        account["balance"] = currentBalance + amountToAdd;

                        var transactionsArray = account["transactions"] as JArray;
                        if (transactionsArray == null)
                        {
                            transactionsArray = new JArray();
                            account["transactions"] = transactionsArray;
                        }

                        var newTransaction = new JObject();

                        newTransaction["date"]= DateTime.Now.ToString("s");
                        newTransaction["type"] = "Deposit";
                        newTransaction["amount"] = amountToAdd;
                        
                        transactionsArray.Add(newTransaction);

                        Console.WriteLine("Success! Added " + amountToAdd);
                        accountFound = true;
                        break;
                    }
                }

                if (accountFound)
                {
                    string newJsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(jObject, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(jsonFile, newJsonResult);
                }
                else
                {
                    Console.WriteLine("\nAccount not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void SubMoney()
        {
            CreateJSON();

            Console.Write("Enter Account Number: ");
            string accNumber = Console.ReadLine();

            Console.Write("Enter Amount to Withdraw: ");
            if (!double.TryParse(Console.ReadLine(), out double amountToSub) || amountToSub <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            try
            {
                var json = File.ReadAllText(jsonFile);
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                bool accountFound = false;

                foreach (var account in accArray)
                {
                    if (account["accountNumber"].ToString() == accNumber)
                    {
                        double currentBalance = (double)account["balance"];

                        if (currentBalance >= amountToSub)
                        {
                            account["balance"] = currentBalance - amountToSub;

                            var transactionsArray = account["transactions"] as JArray;
                            if (transactionsArray == null)
                            {
                                transactionsArray = new JArray();
                                account["transactions"] = transactionsArray;
                            }

                            var newTransaction = new JObject();

                            newTransaction["date"] = DateTime.Now.ToString("s");
                            newTransaction["type"] = "Deposit";
                            newTransaction["amount"] = amountToSub;

                            transactionsArray.Add(newTransaction);

                            Console.WriteLine("Success! Withdrawn " + amountToSub);
                            accountFound = true;
                        }
                        else
                        {
                            Console.WriteLine("\nInsufficient funds!");
                            return;
                        }
                        break;
                    }
                }

                if (accountFound)
                {
                    string newJsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(jObject, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(jsonFile, newJsonResult);
                }
                else
                {
                    Console.WriteLine("\nAccount not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void RemoveCustomer()
        {
            CreateJSON();

            Console.Write("Enter Account Number: ");
            string accNumber = Console.ReadLine();

            try
            {
                var json = File.ReadAllText(jsonFile);
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                if (accArray != null)
                {
                    JToken accountToRemove = null;

                    foreach (var account in accArray)
                    {
                        if (account["accountNumber"].ToString() == accNumber)
                        {
                            accountToRemove = account;
                            break;
                        }
                    }

                    if (accountToRemove != null)
                    {
                        accountToRemove.Remove();

                        string newJsonResult = Newtonsoft.Json.JsonConvert.SerializeObject(jObject, Newtonsoft.Json.Formatting.Indented);
                        File.WriteAllText(jsonFile, newJsonResult);

                        Console.WriteLine("Success! Account deleted.");
                    }
                    else
                    {
                        Console.WriteLine("Error: Account number not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        public void ShowTransactionHistory()
        {
            CreateJSON();

            Console.Write("Enter Account Number: ");
            string accNumber = Console.ReadLine();

            try
            {
                var json = File.ReadAllText(jsonFile);
                var jObject = JObject.Parse(json);
                var accArray = jObject["accounts"] as JArray;

                bool accountFound = false;

                if (accArray != null)
                {
                    foreach (var account in accArray)
                    {
                        if (account["accountNumber"].ToString() == accNumber)
                        {
                            accountFound = true;

                            Console.WriteLine();
                            Console.WriteLine($"Transaction History for {account["accountHolderName"]} ({accNumber})");

                            var transactions = account["transactions"] as JArray;

                            if (transactions != null && transactions.Count > 0)
                            {
                                foreach (var txn in transactions)
                                {
                                    DateTime date = DateTime.Parse(txn["date"].ToString());

                                    Console.WriteLine($"Date: {date:yyyy-MM-dd hh:mm tt}\nType: {txn["type"]}\nAmount:{txn["amount"]}\n");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No transactions found.");
                            }

                            Console.WriteLine();
                            break;
                        }
                    }
                }

                if (!accountFound)
                {
                    Console.WriteLine("\nError: Account number not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}