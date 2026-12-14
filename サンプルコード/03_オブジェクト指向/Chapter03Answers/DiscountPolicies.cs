namespace Chapter03Answers
{
    /// <summary>値引きのルール</summary>
    internal interface IDiscountPolicy
    {
        /// <summary>値引き後の金額を計算する</summary>
        decimal Apply(decimal unitPrice, int quantity);
    }

    /// <summary>値引きなし</summary>
    internal class NoDiscount : IDiscountPolicy
    {
        public decimal Apply(decimal unitPrice, int quantity)
        {
            return unitPrice * quantity;
        }
    }

    /// <summary>全品◯%引き</summary>
    internal class PercentDiscount : IDiscountPolicy
    {
        private readonly decimal _rate;

        public PercentDiscount(decimal rate)
        {
            _rate = rate;
        }

        public decimal Apply(decimal unitPrice, int quantity)
        {
            return unitPrice * quantity * (1 - _rate);
        }
    }

    /// <summary>まとめ買い割引：10個以上で5%引き（演習4で追加したクラス）</summary>
    internal class BulkDiscount : IDiscountPolicy
    {
        public decimal Apply(decimal unitPrice, int quantity)
        {
            const int MinQuantity = 10;
            const decimal Rate = 0.05m;

            decimal total = unitPrice * quantity;
            if (quantity < MinQuantity)
            {
                return total;
            }
            return total * (1 - Rate);
        }
    }
}
