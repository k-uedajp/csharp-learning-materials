using System;
using System.Collections.Generic;

namespace ProductManager.Models
{
    // ------------------------------------------------------------
    // .NET Framework（C# 7.3）ではレコード型が使えないので、
    // 「コンストラクタで値を受け取り、読み取り専用のプロパティに入れる」クラスで書く。
    // System.Text.Json は、コンストラクタの引数名とJSONの項目名を対応づけて値を入れてくれる。
    // ------------------------------------------------------------

    /// <summary>ログインのリクエスト（POST auth/login に送る内容）</summary>
    public class LoginRequest
    {
        public LoginRequest(string username, string password, int expiresInMins)
        {
            Username = username;
            Password = password;
            ExpiresInMins = expiresInMins;
        }

        public string Username { get; }
        public string Password { get; }
        public int ExpiresInMins { get; }
    }

    /// <summary>ログインのレスポンス（必要な項目だけ受け取る）</summary>
    public class LoginResponse
    {
        public LoginResponse(int id, string username, string firstName, string lastName, string accessToken, string refreshToken)
        {
            Id = id;
            Username = username;
            FirstName = firstName;
            LastName = lastName;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }

        public int Id { get; }
        public string Username { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string AccessToken { get; }
        public string RefreshToken { get; }
    }

    /// <summary>ログイン中のユーザー（GET auth/me のレスポンス）</summary>
    public class UserInfo
    {
        public UserInfo(int id, string username, string firstName, string lastName)
        {
            Id = id;
            Username = username;
            FirstName = firstName;
            LastName = lastName;
        }

        public int Id { get; }
        public string Username { get; }
        public string FirstName { get; }
        public string LastName { get; }
    }

    /// <summary>商品（Brand は null のことがある）</summary>
    public class Product
    {
        public Product(int id, string title, string description, string category, decimal price, int stock, string brand)
        {
            Id = id;
            Title = title;
            Description = description;
            Category = category;
            Price = price;
            Stock = stock;
            Brand = brand;
        }

        public int Id { get; }
        public string Title { get; }
        public string Description { get; }
        public string Category { get; }
        public decimal Price { get; }
        public int Stock { get; }
        public string Brand { get; }
    }

    /// <summary>商品一覧の1ページ分（GET products などのレスポンス）</summary>
    public class ProductPage
    {
        public ProductPage(List<Product> products, int total, int skip, int limit)
        {
            Products = products;
            Total = total;
            Skip = skip;
            Limit = limit;
        }

        public List<Product> Products { get; }
        public int Total { get; }
        public int Skip { get; }
        public int Limit { get; }
    }

    /// <summary>商品の検索条件</summary>
    public class ProductQuery
    {
        public ProductQuery(int skip, int limit, string keyword, string categorySlug)
        {
            Skip = skip;
            Limit = limit;
            Keyword = keyword;
            CategorySlug = categorySlug;
        }

        public int Skip { get; }
        public int Limit { get; }
        public string Keyword { get; }
        public string CategorySlug { get; }
    }

    /// <summary>商品の更新内容（PUT products/{id} に送る内容）</summary>
    public class ProductUpdate
    {
        public ProductUpdate(decimal price, int stock)
        {
            Price = price;
            Stock = stock;
        }

        public decimal Price { get; }
        public int Stock { get; }
    }

    /// <summary>カテゴリ（GET products/categories のレスポンスの1件分）</summary>
    public class Category
    {
        public Category(string slug, string name)
        {
            Slug = slug;
            Name = name;
        }

        public string Slug { get; }
        public string Name { get; }
    }

    /// <summary>為替レート（Frankfurter の GET v2/rate/usd/jpy のレスポンス）</summary>
    public class ExchangeRate
    {
        public ExchangeRate(string date, string @base, string quote, decimal rate)
        {
            Date = date;
            Base = @base;
            Quote = quote;
            Rate = rate;
        }

        public string Date { get; }
        public string Base { get; }
        public string Quote { get; }
        public decimal Rate { get; }
    }

    /// <summary>画面に表示する為替レートの情報（IsStale が true なら、前回保存した古い値）</summary>
    public class RateResult
    {
        public RateResult(ExchangeRate rate, DateTime fetchedAt, bool isStale)
        {
            Rate = rate;
            FetchedAt = fetchedAt;
            IsStale = isStale;
        }

        public ExchangeRate Rate { get; }
        public DateTime FetchedAt { get; }
        public bool IsStale { get; }
    }

    /// <summary>商品一覧の1行（商品と、円に換算した価格。レートがないときは null）</summary>
    public class ProductRow
    {
        public ProductRow(Product product, decimal? priceJpy)
        {
            Product = product;
            PriceJpy = priceJpy;
        }

        public Product Product { get; }
        public decimal? PriceJpy { get; }
    }

    /// <summary>変更履歴の1件</summary>
    public class ChangeHistory
    {
        public ChangeHistory(int id, int productId, string productTitle, string fieldName, string oldValue, string newValue, DateTime changedAt, string changedBy)
        {
            Id = id;
            ProductId = productId;
            ProductTitle = productTitle;
            FieldName = fieldName;
            OldValue = oldValue;
            NewValue = newValue;
            ChangedAt = changedAt;
            ChangedBy = changedBy;
        }

        public int Id { get; }
        public int ProductId { get; }
        public string ProductTitle { get; }
        public string FieldName { get; }
        public string OldValue { get; }
        public string NewValue { get; }
        public DateTime ChangedAt { get; }
        public string ChangedBy { get; }
    }
}
