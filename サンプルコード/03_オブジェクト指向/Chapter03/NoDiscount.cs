namespace Chapter03
{
    /// <summary>値引きなし（3-6）</summary>
    internal class NoDiscount : IDiscountPolicy
    {
        public decimal Apply(decimal unitPrice, int quantity)
        {
            return unitPrice * quantity;
        }
    }
}
