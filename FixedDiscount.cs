namespace Program
{
    // Фиксированная скидка: минус определённая сумма
    internal class FixedDiscount : IDiscount
    {
        public int Amount { get; private set; }

        // Отрицательную скидку заменяем на 0
        public FixedDiscount(int amount)
        {
            if (amount < 0)
            {
                this.Amount = 0;
            }
            else
            {
                this.Amount = amount;
            }
        }

        // Цена не может уйти в минус
        public int ApplyDiscount(int price)
        {
            int result = price - Amount;
            if (result < 0)
            {
                return 0;
            }
            return result;
        }
    }
}
