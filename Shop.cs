using System;
using System.Collections.Generic;

namespace Program
{
    // Магазин: хранит товары на складе и продаёт их покупателям
    internal class Shop
    {
        // Склад ("полка" с товарами)
        private List<Product> warehouse = new List<Product>();

        // Положить товар на склад
        public void AddProduct(Product product)
        {
            warehouse.Add(product);
        }

        // Показать все товары на складе
        public void ShowProducts()
        {
            foreach (Product p in warehouse)
            {
                p.PrintInfo();
            }
        }

        // Продать товар покупателю. true = куплено, false = не вышло.
        // Порядок проверок важен: сначала наличие, и только потом деньги,
        // чтобы не списать деньги за товар, которого нет.
        public bool Buy(Customer customer, string productName, IDiscount discount)
        {
            // 1. Ищем товар по названию ("пустая рука" = null, пока ничего не нашли)
            Product foundProduct = null;
            foreach (Product p in warehouse)
            {
                if (p.Name == productName)
                {
                    foundProduct = p;
                    break; // нашли, дальше искать не нужно
                }
            }

            // 2. Не нашли
            if (foundProduct == null)
            {
                Console.WriteLine("Ничего не найдено!");
                return false;
            }

            // 3. Товар закончился
            if (foundProduct.Quantity == 0)
            {
                Console.WriteLine("Товар закончился!");
                return false;
            }

            // 4. Считаем цену со скидкой и просим покупателя заплатить
            int finalPrice = discount.ApplyDiscount(foundProduct.Price);
            if (!customer.Spend(finalPrice))
            {
                return false; // не хватило денег
            }

            // 5. Всё удалось: уменьшаем остаток и записываем покупку покупателю
            foundProduct.Quantity -= 1;
            customer.AddPurchase(foundProduct);
            return true;
        }
    }
}
