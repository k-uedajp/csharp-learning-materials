namespace Chapter03
{
    /// <summary>商品（3-3で作り、3-5で送料と ToString を追加した完成形）</summary>
    internal class Product
    {
        private decimal _price;

        public int Id { get; }
        public string Title { get; }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "価格は0以上にしてください。");
                }
                _price = value;
            }
        }

        public int Stock { get; private set; }  // 外からは読み取りだけ

        public Product(int id, string title, decimal price, int stock)
        {
            if (stock < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stock), "在庫は0以上にしてください。");
            }
            Id = id;
            Title = title;
            Price = price;   // プロパティ経由で代入するので、ここでも価格のチェックが働く
            Stock = stock;
        }

        /// <summary>入荷する</summary>
        public void AddStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "入荷数は1以上にしてください。");
            }
            Stock += quantity;
        }

        /// <summary>出荷する。在庫が足りないときは出荷せずに false を返す。</summary>
        public bool RemoveStock(int quantity)
        {
            if (quantity <= 0 || quantity > Stock)
            {
                return false;
            }
            Stock -= quantity;
            return true;
        }

        /// <summary>送料を計算する（通常の商品は一律5ドル）</summary>
        public virtual decimal GetShippingFee()
        {
            return 5m;
        }

        public override string ToString()
        {
            return $"【ID:{Id}】{Title} {Price:N2}ドル（在庫 {Stock}）";
        }
    }
}
