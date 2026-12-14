namespace Chapter03Answers
{
    /// <summary>複数の商品をまとめて管理する（演習5）</summary>
    internal class Inventory
    {
        private readonly List<Product> _products = new List<Product>();

        public void Add(Product product)
        {
            _products.Add(product);
        }

        /// <summary>IDで商品を探す。見つからなければ null を返す。</summary>
        public Product? FindById(int id)
        {
            foreach (Product product in _products)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            return null;
        }

        /// <summary>「価格 × 在庫」の合計を返す</summary>
        public decimal GetTotalValue()
        {
            decimal total = 0m;
            foreach (Product product in _products)
            {
                total += product.Price * product.Stock;
            }
            return total;
        }
    }
}
