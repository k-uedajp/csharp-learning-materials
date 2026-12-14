using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>DummyJSON（https://dummyjson.com）を使う商品APIの実装。</summary>
    public class DummyJsonApi : IProductApi
    {
        private const string BaseUrl = "https://dummyjson.com/";

        // HttpClient はアプリ全体で1つを作って使い回す（5-3）。応答がないときは15秒であきらめる（5-8）
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        // ログインで受け取ったトークン（5-7）
        private string _accessToken;

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            LoginRequest request = new LoginRequest(username, password, 60);   // トークンの有効期限は60分
            // using var は C# 8 から。.NET Framework では using ( ) { } の形で書く
            using (HttpResponseMessage response = await Http.PostAsJsonAsync(BaseUrl + "auth/login", request, JsonOptions))
            {
                // ユーザー名かパスワードが違うと、400（Bad Request）などが返る
                if (response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return null;
                }
                response.EnsureSuccessStatusCode();

                LoginResponse login = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
                if (login is null)
                {
                    throw new InvalidOperationException("ログインの結果を読み取れませんでした。");
                }
                _accessToken = login.AccessToken;
                return login;
            }
        }

        public async Task<UserInfo> GetCurrentUserAsync()
        {
            if (_accessToken is null)
            {
                throw new InvalidOperationException("先にログインしてください。");
            }

            // トークンは、リクエストごとに Authorization ヘッダーに付ける（5-7）
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, BaseUrl + "auth/me"))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();

                    UserInfo user = await response.Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
                    if (user is null)
                    {
                        throw new InvalidOperationException("ユーザー情報を読み取れませんでした。");
                    }
                    return user;
                }
            }
        }

        public async Task<ProductPage> GetProductsAsync(ProductQuery query)
        {
            // キーワードがあれば検索、なければカテゴリ、どちらもなければ全件から取得する（5-5）
            string url;
            if (query.Keyword != "")
            {
                url = BaseUrl + "products/search?q=" + Uri.EscapeDataString(query.Keyword) + "&";
            }
            else if (query.CategorySlug != "")
            {
                url = BaseUrl + "products/category/" + Uri.EscapeDataString(query.CategorySlug) + "?";
            }
            else
            {
                url = BaseUrl + "products?";
            }
            url += $"limit={query.Limit}&skip={query.Skip}";

            ProductPage page = await Http.GetFromJsonAsync<ProductPage>(url, JsonOptions);
            if (page is null)
            {
                throw new InvalidOperationException("商品一覧を読み取れませんでした。");
            }
            return page;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            List<Category> categories = await Http.GetFromJsonAsync<List<Category>>(BaseUrl + "products/categories", JsonOptions);
            if (categories is null)
            {
                return new List<Category>();
            }
            return categories;
        }

        public async Task<Product> UpdateProductAsync(int id, ProductUpdate update)
        {
            // DummyJSON は更新後の商品を返すが、サーバーには保存されない（5-6）
            using (HttpResponseMessage response = await Http.PutAsJsonAsync(BaseUrl + $"products/{id}", update, JsonOptions))
            {
                response.EnsureSuccessStatusCode();

                Product updated = await response.Content.ReadFromJsonAsync<Product>(JsonOptions);
                if (updated is null)
                {
                    throw new InvalidOperationException("更新結果を読み取れませんでした。");
                }
                return updated;
            }
        }
    }
}
