namespace Chapter05Answers
{
    /// <summary>zipcloud のレスポンス全体</summary>
    internal record ZipCloudResponse(int Status, string? Message, List<ZipCloudAddress>? Results);

    /// <summary>住所1件</summary>
    internal record ZipCloudAddress(string Zipcode, string Address1, string Address2, string Address3);

    /// <summary>商品</summary>
    internal record Product(int Id, string Title, string Category, decimal Price, int Stock);

    /// <summary>商品一覧の1ページ分</summary>
    internal record ProductPage(List<Product> Products, int Total, int Skip, int Limit);

    /// <summary>追加する商品（POST で送る内容）</summary>
    internal record NewProduct(string Title, string Category, decimal Price, int Stock);

    /// <summary>ログインのリクエスト</summary>
    internal record LoginRequest(string Username, string Password, int ExpiresInMins);

    /// <summary>ログインのレスポンス（必要な項目だけ）</summary>
    internal record LoginResponse(int Id, string Username, string FirstName, string LastName, string AccessToken, string RefreshToken);

    /// <summary>ログイン中のユーザー</summary>
    internal record UserInfo(int Id, string Username, string FirstName, string LastName, string Email);
}
