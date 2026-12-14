namespace Chapter07Answers
{
    /// <summary>商品（画面とつなぐので public にする）</summary>
    public record Product(int Id, string Title, string Category, decimal Price, int Stock);

    /// <summary>DummyJSON の商品一覧の1ページ分</summary>
    public record ProductPage(List<Product> Products, int Total, int Skip, int Limit);

    // ---------- 演習4 zipcloud から受け取る型（第5部と同じ形） ----------

    /// <summary>zipcloud の検索結果</summary>
    public record ZipCloudResponse(int Status, string? Message, List<ZipCloudAddress>? Results);

    /// <summary>zipcloud の住所1件分</summary>
    public record ZipCloudAddress(string Zipcode, string Address1, string Address2, string Address3);
}
