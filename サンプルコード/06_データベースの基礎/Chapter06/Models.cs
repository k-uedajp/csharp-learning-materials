namespace Chapter06
{
    // ---------- 6-4 商品 ----------

    /// <summary>商品</summary>
    internal record Product(int Id, string Title, string Category, decimal Price, int Stock, string? Note);

    // ---------- 6-5 在庫の履歴 ----------

    /// <summary>在庫の履歴（出荷はマイナス、入荷はプラスの数量）</summary>
    internal record StockHistory(int Id, int ProductId, int Quantity, DateTime ChangedAt);
}
