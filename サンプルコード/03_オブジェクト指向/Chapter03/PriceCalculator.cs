namespace Chapter03
{
    /// <summary>価格の計算（3-4）</summary>
    internal static class PriceCalculator
    {
        public const decimal TaxRate = 0.10m;

        /// <summary>ドルの価格を円に換算する</summary>
        public static decimal ConvertToYen(decimal priceUsd, decimal usdJpy)
        {
            return Math.Round(priceUsd * usdJpy, 0, MidpointRounding.AwayFromZero);
        }
    }
}
