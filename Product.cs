using System;

namespace Program
{
    // Категории товаров (enum вместо "магических" чисел)
    enum ProductCategory { Молочные_продукты, Хлебный_Отдел, Алкогольный_отдел }

    // Товар: название, цена, количество на складе, категория
    class Product
    {
        // Поля-"ящики": значения хранятся здесь, а доступ идёт через свойства
        private int price;
        private int quantity;

        // Автосвойства: читать можно снаружи, менять только внутри класса
        public string Name { get; private set; }
        public ProductCategory Category { get; private set; }

        // Свойство-"охранник": цена должна быть больше нуля
        public int Price
        {
            get { return this.price; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Цена должна быть больше нуля.");
                }
                else
                {
                    this.price = value;
                }
            }
        }

        // Количество не может быть отрицательным: плохое значение заменяем на 0
        public int Quantity
        {
            get { return this.quantity; }
            set
            {
                if (value < 0)
                {
                    this.quantity = 0;
                }
                else
                {
                    this.quantity = value;
                }
            }
        }

        // Конструктор пишет в СВОЙСТВА (Price, Quantity), чтобы сработала проверка
        public Product(string name, int price, int quantity, ProductCategory category)
        {
            this.Name = name;
            this.Price = price;
            this.Quantity = quantity;
            this.Category = category;
        }

        // Печатает информацию о товаре одной строкой
        public void PrintInfo()
        {
            Console.WriteLine($"Название: {this.Name} | Цена: {this.Price} | Кол-во: {this.Quantity} | Категория: {this.Category}");
        }
    }
}
