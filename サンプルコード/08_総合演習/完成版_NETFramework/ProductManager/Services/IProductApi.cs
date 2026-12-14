using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>
    /// 商品データを扱うAPIの窓口（3-6 のインターフェース）。
    /// 本物のAPI（DummyJsonApi）とオフライン用（OfflineProductApi）の2つの実装があり、
    /// 画面はこのインターフェースだけを使うので、どちらに切り替えても画面のコードは変わらない。
    /// </summary>
    public interface IProductApi
    {
        /// <summary>ログインする。ユーザー名かパスワードが違うときは null を返す。</summary>
        Task<LoginResponse> LoginAsync(string username, string password);

        /// <summary>ログイン中のユーザーを取得する（ログインで受け取ったトークンを使う）。</summary>
        Task<UserInfo> GetCurrentUserAsync();

        /// <summary>条件に合う商品を1ページ分取得する。</summary>
        Task<ProductPage> GetProductsAsync(ProductQuery query);

        /// <summary>カテゴリの一覧を取得する。</summary>
        Task<List<Category>> GetCategoriesAsync();

        /// <summary>商品の価格と在庫を更新し、更新後の商品を返す。</summary>
        Task<Product> UpdateProductAsync(int id, ProductUpdate update);
    }
}
