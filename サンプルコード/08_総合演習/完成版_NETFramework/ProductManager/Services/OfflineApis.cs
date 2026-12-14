using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>
    /// オフライン代替モード用の商品API。
    /// 通信の代わりに SampleData フォルダのJSONファイルを読み込み、本物のAPIと同じ形のデータを返す。
    /// APIが止まっているときや、ネットにつながらない環境でも演習を進められる。
    /// </summary>
    public class OfflineProductApi : IProductApi
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private readonly string _dataFolder;

        // 読み込んだ商品（最初に使うときに1回だけファイルから読む）
        private List<Product> _products;

        public OfflineProductApi(string dataFolder)
        {
            _dataFolder = dataFolder;
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            await Task.Delay(300);   // 通信している雰囲気を出すために、少し待つ
            return new LoginResponse(0, username, "Offline", "User", "offline-token", "offline-token");
        }

        public async Task<UserInfo> GetCurrentUserAsync()
        {
            await Task.Delay(100);
            return new UserInfo(0, "offline", "オフライン", "ユーザー");
        }

        public async Task<ProductPage> GetProductsAsync(ProductQuery query)
        {
            await Task.Delay(300);
            List<Product> matched = LoadProducts();

            if (query.Keyword != "")
            {
                // 大文字・小文字を区別せずに探すため、両方を小文字にしてから比べる
                string keyword = query.Keyword.ToLower();
                matched = matched.Where(p => p.Title.ToLower().Contains(keyword) || p.Description.ToLower().Contains(keyword)).ToList();
            }
            else if (query.CategorySlug != "")
            {
                matched = matched.Where(p => p.Category == query.CategorySlug).ToList();
            }

            // Skip(n) は先頭から n 件を飛ばし、Take(n) は先頭から n 件を取り出すLINQのメソッド
            List<Product> page = matched.Skip(query.Skip).Take(query.Limit).ToList();
            return new ProductPage(page, matched.Count, query.Skip, query.Limit);
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            await Task.Delay(100);
            string json = File.ReadAllText(Path.Combine(_dataFolder, "categories.json"));
            List<Category> categories = JsonSerializer.Deserialize<List<Category>>(json, JsonOptions);
            if (categories is null)
            {
                return new List<Category>();
            }
            return categories;
        }

        public async Task<Product> UpdateProductAsync(int id, ProductUpdate update)
        {
            await Task.Delay(300);
            List<Product> products = LoadProducts();

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    // レコード型は中身を変えられないので、価格と在庫だけを変えた新しい Product を作る
                    Product old = products[i];
                    Product updated = new Product(old.Id, old.Title, old.Description, old.Category, update.Price, update.Stock, old.Brand);
                    products[i] = updated;
                    return updated;
                }
            }
            throw new InvalidOperationException($"ID {id} の商品が見つかりません。");
        }

        /// <summary>products.json を読み込む（2回目からは、読み込んだものを使う）</summary>
        private List<Product> LoadProducts()
        {
            if (_products is null)
            {
                string json = File.ReadAllText(Path.Combine(_dataFolder, "products.json"));
                ProductPage page = JsonSerializer.Deserialize<ProductPage>(json, JsonOptions);
                if (page is null)
                {
                    _products = new List<Product>();
                }
                else
                {
                    _products = page.Products;
                }
            }
            return _products;
        }
    }

    /// <summary>オフライン代替モード用の為替レートAPI。</summary>
    public class OfflineExchangeRateApi : IExchangeRateApi
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private readonly string _dataFolder;

        public OfflineExchangeRateApi(string dataFolder)
        {
            _dataFolder = dataFolder;
        }

        public async Task<ExchangeRate> GetRateAsync(string baseCurrency, string quoteCurrency)
        {
            await Task.Delay(100);
            string json = File.ReadAllText(Path.Combine(_dataFolder, "rate.json"));
            ExchangeRate rate = JsonSerializer.Deserialize<ExchangeRate>(json, JsonOptions);
            if (rate is null)
            {
                throw new InvalidOperationException("rate.json を読み取れませんでした。");
            }
            return rate;
        }
    }
}
