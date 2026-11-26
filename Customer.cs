using System;
using System.Collections.Generic;

namespace Program
{
    // Покупатель: имя, баланс (деньги) и список купленных товаров
    internal class Customer
    {
        private int balance;

        // Список покупок: сюда магазин кладёт товар после успешной покупки
        private List<Product> purchases = new List<Product>();

        public string Name { get; private set; }

        // Баланс не может быть отрицательным
        public int Balance
        {
            get { return this.balance; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Баланс не может быть меньше нуля.");
                }
                else
                {
                    this.balance = value;
                }
            }
        }

        public Customer(string name, int balance)
        {
            this.Name = name;
            this.Balance = balance;
        }

        // Пополнить баланс (сумма должна быть больше нуля)
        public void AddMoney(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма пополнения должна быть больше нуля!");
            }
            else
            {
                Console.WriteLine("Успешно пополнили баланс");
                this.Balance += amount;
            }
        }

        // Списать деньги. true = получилось, false = не получилось.
        // 0 разрешён (товар может стать бесплатным по скидке), отрицательные суммы нельзя.
        public bool Spend(int amount)
        {
            if (amount < 0 || amount > Balance)
            {
                Console.WriteLine("Не хватает средств!");
                return false;
            }

            Balance -= amount;
            Console.WriteLine("Покупка успешно совершена!");
            return true;
        }

        // Запомнить купленный товар (вызывает магазин после удачной покупки)
        public void AddPurchase(Product product)
        {
            purchases.Add(product);
        }

        // Показать всё, что купил покупатель
        public void ShowPurchases()
        {
            foreach (Product p in purchases)
            {
                p.PrintInfo();
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {this.Name} | Баланс: {this.Balance}");
        }
    }
}
