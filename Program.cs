using System;
using System.Collections.Generic;

namespace Program
{
    internal class Program
    {
        // Попытка купить: печатает, кто и что купил (или не смог купить)
        static void TryBuy(Shop shop, Customer customer, string productName, IDiscount discount)
        {
            if (shop.Buy(customer, productName, discount))
            {
                Console.WriteLine($"{customer.Name} купил {productName}");
            }
            else
            {
                Console.WriteLine($"{customer.Name} не смог купить {productName}");
            }
        }

        static void Main(string[] args)
        {
            // Товары
            Product milk = new Product("Молоко", 1000, 3, ProductCategory.Молочные_продукты);
            Product bread = new Product("Хлеб", 1000, 3, ProductCategory.Хлебный_Отдел);
            Product beer = new Product("Пивас", 1000, 3, ProductCategory.Алкогольный_отдел);

            // Демонстрация полиморфизма: в одном списке разные виды скидок
            List<IDiscount> discounts = new List<IDiscount>()
            {
                new PercentDiscount(10),   // 900
                new PercentDiscount(150),  // плохой процент -> 0% -> 1000
                new FixedDiscount(200),    // 800
                new FixedDiscount(1500)    // больше цены -> 0
            };
            foreach (IDiscount d in discounts)
            {
                Console.WriteLine($"Цена со скидкой: {d.ApplyDiscount(1000)}");
            }

            // Магазин и склад
            Shop shop = new Shop();
            shop.AddProduct(milk);
            shop.AddProduct(bread);
            shop.AddProduct(beer);

            // Покупатель 1: Алексей
            Customer buyer = new Customer("Алексей", 1500);
            TryBuy(shop, buyer, "Молоко", new FixedDiscount(600)); // цена 400
            TryBuy(shop, buyer, "Сыр", new PercentDiscount(10));   // нет такого товара
            TryBuy(shop, buyer, "Пивас", new FixedDiscount(1000)); // бесплатно (цена 0)

            // Покупатель 2: Евген, скидок нет (0%)
            Customer evgen = new Customer("Евген", 10000);
            TryBuy(shop, evgen, "Молоко", new PercentDiscount(0));
            TryBuy(shop, evgen, "Молоко", new PercentDiscount(0));
            TryBuy(shop, evgen, "Молоко", new PercentDiscount(0)); // молоко закончилось

            // Итоги
            buyer.PrintInfo();
            evgen.PrintInfo();

            Console.WriteLine("Покупки Алексея:");
            buyer.ShowPurchases();
            Console.WriteLine("Покупки Евгена:");
            evgen.ShowPurchases();

            Console.WriteLine("Склад:");
            shop.ShowProducts();

            Console.ReadKey();
        }
    }
}
