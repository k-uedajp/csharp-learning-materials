namespace Chapter04Answers
{
    /// <summary>商品</summary>
    internal class Product
    {
        public int Id { get; }
        public string Title { get; }
        public string Category { get; }
        public decimal Price { get; }
        public int Stock { get; }

        public Product(int id, string title, string category, decimal price, int stock)
        {
            Id = id;
            Title = title;
            Category = category;
            Price = price;
            Stock = stock;
        }

        public override string ToString()
        {
            return $"【ID:{Id}】{Title} {Price:N2}ドル（在庫 {Stock}）";
        }
    }
}
