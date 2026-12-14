namespace ProductManager.Models
{
    // ------------------------------------------------------------
    // APIやデータベースとやり取りするデータは、すべてレコード型で書く（5-4）。
    // JSONの項目名（camelCase）とプロパティ名（PascalCase）の違いは、
    // JsonSerializerDefaults.Web の設定で自動的に対応づけられる。
    // 画面に表示するので public にする（7-2）。
    // ------------------------------------------------------------

    /// <summary>ログインのリクエスト（POST auth/login に送る内容）</summary>
    public record LoginRequest(string Username, string Password, int ExpiresInMins);

    /// <summary>ログインのレスポンス（必要な項目だけ受け取る）</summary>
    public record LoginResponse(int Id, string Username, string FirstName, string LastName, string AccessToken, string RefreshToken);

    /// <summary>ログイン中のユーザー（GET auth/me のレスポンス）</summary>
    public record UserInfo(int Id, string Username, string FirstName, string LastName);

    /// <summary>商品</summary>
    public record Product(int Id, string Title, string Description, string Category, decimal Price, int Stock, string? Brand);

    /// <summary>商品一覧の1ページ分（GET products などのレスポンス）</summary>
    public record ProductPage(List<Product> Products, int Total, int Skip, int Limit);

    /// <summary>商品の検索条件</summary>
    public record ProductQuery(int Skip, int Limit, string Keyword, string CategorySlug);

    /// <summary>商品の更新内容（PUT products/{id} に送る内容）</summary>
    public record ProductUpdate(decimal Price, int Stock);

    /// <summary>カテゴリ（GET products/categories のレスポンスの1件分）</summary>
    public record Category(string Slug, string Name);

    /// <summary>為替レート（Frankfurter の GET v2/rate/usd/jpy のレスポンス）</summary>
    public record ExchangeRate(string Date, string Base, string Quote, decimal Rate);

    /// <summary>画面に表示する為替レートの情報（IsStale が true なら、前回保存した古い値）</summary>
    public record RateResult(ExchangeRate Rate, DateTime FetchedAt, bool IsStale);

    /// <summary>商品一覧の1行（商品と、円に換算した価格。レートがないときは null）</summary>
    public record ProductRow(Product Product, decimal? PriceJpy);

    /// <summary>変更履歴の1件</summary>
    public record ChangeHistory(int Id, int ProductId, string ProductTitle, string FieldName, string OldValue, string NewValue, DateTime ChangedAt, string ChangedBy);
}
