namespace Program
{
    // Процентная скидка, например 10 = минус 10%
    internal class PercentDiscount : IDiscount
    {
        public int Percent { get; private set; }

        // Плохой процент (меньше 0 или больше 100) заменяем на 0: скидка ничего не меняет
        public PercentDiscount(int percent)
        {
            if (percent < 0 || percent > 100)
            {
                this.Percent = 0;
            }
            else
            {
                this.Percent = percent;
            }
        }

        // Сначала умножаем, потом делим: иначе целые числа дадут 0
        public int ApplyDiscount(int price)
        {
            return price - (price * Percent / 100);
        }
    }
}
