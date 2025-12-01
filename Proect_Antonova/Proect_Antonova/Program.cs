using System;
using System.Collections.Generic;

namespace Proect_Antonova
{
    class BankAccount
    {
        public string Owner;
        public decimal Balance;
        public List<string> Log = new List<string>();

        public BankAccount(string owner, decimal start = 0)
        {
            Owner = owner;
            Balance = start;
            Log.Add($"[{DateTime.Now:HH:mm}] Счет создан. Баланс: {Balance:C}");
        }

        public bool Deposit(decimal amount)
        {
            if (amount <= 0) return false;
            Balance += amount;
            Log.Add($"+{amount:C} → {Balance:C}");
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            Log.Add($"-{amount:C} → {Balance:C}");
            return true;
        }
    }
    class Program
    {
        static List<BankAccount> accounts = new List<BankAccount>();
        static BankAccount current = null;
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            accounts.Add(new BankAccount("Иванов И.И.", 1000));
            accounts.Add(new BankAccount("Петров П.П.", 500));
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== БАНК ===\n");

                if (current == null)
                {
                    Console.WriteLine("1. Выбрать счет\n2. Новый счет\n3. Все счета\n4. Выход");
                    switch (Console.ReadLine())
                    {
                        case "1": Select(); break;
                        case "2": Create(); break;
                        case "3": ShowAll(); break;
                        case "4": return;
                    }
                }
                else
                {
                    Console.WriteLine($"Владелец: {current.Owner}");
                    Console.WriteLine($"Баланс: {current.Balance:C}\n");
                    Console.WriteLine("1. Пополнить\n2. Снять\n3. История\n4. Выйти");

                    switch (Console.ReadLine())
                    {
                        case "1": Operation(true); break;
                        case "2": Operation(false); break;
                        case "3": ShowLog(); break;
                        case "4": current = null; break;
                    }
                }
            }
        }
        static void Select()
        {
            for (int i = 0; i < accounts.Count; i++)
                Console.WriteLine($"{i + 1}. {accounts[i].Owner} ({accounts[i].Balance:C})");

            if (int.TryParse(Console.ReadLine(), out int n) && n > 0 && n <= accounts.Count)
                current = accounts[n - 1];
        }
        static void Create()
        {
            Console.Write("Имя: ");
            string name = Console.ReadLine();
            Console.Write("Стартовый баланс: ");
            decimal.TryParse(Console.ReadLine(), out decimal bal);
            accounts.Add(new BankAccount(name, bal));
            Console.WriteLine("Счет создан!");
            Console.ReadKey();
        }
        static void Operation(bool isDeposit)
        {
            Console.Write($"Сумма для {(isDeposit ? "пополнения" : "снятия")}: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                bool success = isDeposit ? current.Deposit(amount) : current.Withdraw(amount);
                Console.WriteLine(success ? "Успешно!" : "Ошибка!");
            }
            else Console.WriteLine("Неверная сумма!");
            Console.ReadKey();
        }
        static void ShowLog()
        {
            Console.WriteLine($"\nИстория {current.Owner}:");
            foreach (var entry in current.Log)
                Console.WriteLine(entry);
            Console.ReadKey();
        }
        static void ShowAll()
        {
            Console.WriteLine("\nВсе счета:");
            foreach (var acc in accounts)
                Console.WriteLine($"{acc.Owner}: {acc.Balance:C}");
            Console.ReadKey();
        }
    }
}