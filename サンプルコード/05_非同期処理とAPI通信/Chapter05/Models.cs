namespace Chapter05
{
    // ---------- 5-4 クラスで書いた型 ----------

    /// <summary>zipcloud のレスポンス全体</summary>
    internal class ZipCloudResponseClass
    {
        public int Status { get; set; }
        public string? Message { get; set; }
        public List<ZipCloudAddressClass>? Results { get; set; }
    }

    /// <summary>住所1件</summary>
    internal class ZipCloudAddressClass
    {
        public string Zipcode { get; set; } = "";
        public string Address1 { get; set; } = "";
        public string Address2 { get; set; } = "";
        public string Address3 { get; set; } = "";
    }

    // ---------- 5-4 レコード型で書き直した型 ----------

    /// <summary>zipcloud のレスポンス全体</summary>
    internal record ZipCloudResponse(int Status, string? Message, List<ZipCloudAddress>? Results);

    /// <summary>住所1件</summary>
    internal record ZipCloudAddress(string Zipcode, string Address1, string Address2, string Address3);

    // ---------- 5-5 商品 ----------

    /// <summary>商品</summary>
    internal record Product(int Id, string Title, string Category, decimal Price, int Stock);

    /// <summary>商品一覧の1ページ分</summary>
    internal record ProductPage(List<Product> Products, int Total, int Skip, int Limit);

    // ---------- 5-6 データを送る ----------

    /// <summary>追加する商品（POST で送る内容）</summary>
    internal record NewProduct(string Title, string Category, decimal Price, int Stock);

    /// <summary>更新する内容（PUT で送る内容）</summary>
    internal record ProductUpdate(decimal Price, int Stock);

    /// <summary>削除の結果</summary>
    internal record DeletedProduct(int Id, string Title, bool IsDeleted, DateTime DeletedOn);

    // ---------- 5-7 ログイン ----------

    /// <summary>ログインのリクエスト</summary>
    internal record LoginRequest(string Username, string Password, int ExpiresInMins);

    /// <summary>ログインのレスポンス（必要な項目だけ）</summary>
    internal record LoginResponse(int Id, string Username, string FirstName, string LastName, string AccessToken, string RefreshToken);

    /// <summary>ログイン中のユーザー</summary>
    internal record UserInfo(int Id, string Username, string FirstName, string LastName, string Email);
}
