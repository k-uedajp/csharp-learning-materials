namespace Chapter03
{
    // 派生クラス：大型の商品（家具など）（3-5）
    internal class LargeProduct : Product
    {
        public decimal WeightKg { get; }

        public LargeProduct(int id, string title, decimal price, int stock, decimal weightKg)
            : base(id, title, price, stock)   // 基底クラスのコンストラクタを呼ぶ
        {
            WeightKg = weightKg;
        }

        /// <summary>大型商品は、重さによって送料が変わる</summary>
        public override decimal GetShippingFee()
        {
            return 20m + WeightKg * 0.5m;
        }
    }
}
