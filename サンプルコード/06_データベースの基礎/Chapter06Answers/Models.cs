namespace Chapter06Answers
{
    // ---------- 6-4 商品 ----------

    /// <summary>商品</summary>
    internal record Product(int Id, string Title, string Category, decimal Price, int Stock, string? Note);

    // ---------- 6-5 在庫の履歴 ----------

    /// <summary>在庫の履歴（出荷はマイナス、入荷はプラスの数量）</summary>
    internal record StockHistory(int Id, int ProductId, int Quantity, DateTime ChangedAt);

    // ---------- 演習5 DummyJSON から受け取る型 ----------

    /// <summary>DummyJSON の商品（この部の Product と名前がぶつからないように ApiProduct にしている）</summary>
    internal record ApiProduct(int Id, string Title, string Category, decimal Price, int Stock);

    /// <summary>DummyJSON の商品一覧の1ページ分</summary>
    internal record ApiProductPage(List<ApiProduct> Products, int Total, int Skip, int Limit);
}
