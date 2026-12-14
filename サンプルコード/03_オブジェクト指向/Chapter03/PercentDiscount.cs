namespace Chapter03
{
    /// <summary>全品◯%引き（3-6）</summary>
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
}
