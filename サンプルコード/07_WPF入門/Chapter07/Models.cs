namespace Chapter07
{
    /// <summary>商品（画面とつなぐので public にする）</summary>
    public record Product(int Id, string Title, string Category, decimal Price, int Stock);

    /// <summary>DummyJSON の商品一覧の1ページ分（7-7）</summary>
    public record ProductPage(List<Product> Products, int Total, int Skip, int Limit);
}
