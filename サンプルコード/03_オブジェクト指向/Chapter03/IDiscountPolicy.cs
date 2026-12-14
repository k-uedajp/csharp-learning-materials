namespace Chapter03
{
    /// <summary>値引きのルール（3-6）</summary>
    internal interface IDiscountPolicy
    {
        /// <summary>値引き後の金額を計算する</summary>
        decimal Apply(decimal unitPrice, int quantity);
    }
}
