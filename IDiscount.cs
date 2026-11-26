namespace Program
{
    // Контракт "скидка": получает цену, возвращает цену после скидки.
    // Как именно считать, решает каждая реализация.
    internal interface IDiscount
    {
        int ApplyDiscount(int price);
    }
}
