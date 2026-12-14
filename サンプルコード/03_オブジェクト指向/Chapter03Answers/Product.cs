namespace Chapter03Answers
{
    /// <summary>商品（演習1〜3）</summary>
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

        public int Stock { get; private set; }

        public Product(int id, string title, decimal price, int stock)
        {
            Id = id;
            Title = title;
            Price = price;   // プロパティ経由で代入するので、ここでもチェックが働く
            Stock = stock;
        }

        /// <summary>入荷する（演習2）</summary>
        public void AddStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "入荷数は1以上にしてください。");
            }
            Stock += quantity;
        }

        /// <summary>出荷する。在庫が足りないときは出荷せずに false を返す（演習2）</summary>
        public bool RemoveStock(int quantity)
        {
            if (quantity <= 0 || quantity > Stock)
            {
                return false;
            }
            Stock -= quantity;
            return true;
        }

        /// <summary>表示用の文字列（演習3）</summary>
        public override string ToString()
        {
            string stockText;
            if (Stock == 0)
            {
                stockText = "在庫切れ";
            }
            else
            {
                stockText = $"在庫 {Stock}";
            }
            return $"【ID:{Id}】{Title} {Price:N2}ドル（{stockText}）";
        }
    }
}
