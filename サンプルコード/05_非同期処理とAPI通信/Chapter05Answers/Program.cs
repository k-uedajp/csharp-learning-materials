using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chapter05Answers
{
    // 第5部 演習問題の解答例
    // 実行すると番号を聞かれるので、動かしたい演習の番号を入力してください。
    internal class Program
    {
        // HttpClient はアプリ全体で1つを作って使い回す
        private static readonly HttpClient Http = new HttpClient();

        // 演習5用：タイムアウトを10秒にした HttpClient
        private static readonly HttpClient LoginHttp = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private const string DummyJsonUrl = "https://dummyjson.com/";

        static async Task Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第5部 演習の解答例 =====");
                Console.WriteLine("1：郵便番号で住所を調べる");
                Console.WriteLine("2：商品を検索する");
                Console.WriteLine("3：全商品をページ送りで数える");
                Console.WriteLine("4：保存されないことを確かめる");
                Console.WriteLine("5：ログインしてユーザー情報を表示する");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                // どの演習でも、通信のエラーで止まらないように、ここでまとめて受け止める
                try
                {
                    switch (choice)
                    {
                        case "1":
                            await Exercise1Async();
                            break;
                        case "2":
                            await Exercise2Async();
                            break;
                        case "3":
                            await Exercise3Async();
                            break;
                        case "4":
                            await Exercise4Async();
                            break;
                        case "5":
                            await Exercise5Async();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("0～5の番号を入力してください。");
                            break;
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"通信エラーが発生しました。ネットへの接続を確認してください。（{ex.Message}）");
                }
                catch (TaskCanceledException)
                {
                    Console.WriteLine("通信がタイムアウトしました。時間をおいて、もう一度お試しください。");
                }
            }
        }

        // 演習1：郵便番号で住所を調べる
        static async Task Exercise1Async()
        {
            Console.Write("郵便番号（数字7桁）：");
            string input = (Console.ReadLine() ?? "").Trim();

            if (input.Length != 7 || !int.TryParse(input, out int number))
            {
                Console.WriteLine("郵便番号は数字7桁で入力してください");
                return;
            }

            string url = $"https://zipcloud.ibsnet.co.jp/api/search?zipcode={input}";
            ZipCloudResponse? response = await Http.GetFromJsonAsync<ZipCloudResponse>(url, JsonOptions);

            if (response is null || response.Results is null)
            {
                Console.WriteLine("住所が見つかりませんでした");
                return;
            }

            foreach (ZipCloudAddress address in response.Results)
            {
                Console.WriteLine($"〒{address.Zipcode}：{address.Address1}{address.Address2}{address.Address3}");
            }
        }

        // 演習2：商品を検索する
        static async Task Exercise2Async()
        {
            Console.Write("キーワード：");
            string keyword = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("キーワードを入力してください");
                return;
            }

            string url = $"{DummyJsonUrl}products/search?q={Uri.EscapeDataString(keyword)}&limit=10";
            ProductPage? page = await Http.GetFromJsonAsync<ProductPage>(url, JsonOptions);
            if (page is null)
            {
                return;
            }

            Console.WriteLine($"「{keyword}」の検索結果：{page.Total}件");
            foreach (Product product in page.Products)
            {
                Console.WriteLine($"{product.Title}（{product.Price}ドル）");
            }
        }

        // 演習3：全商品をページ送りで数える
        static async Task Exercise3Async()
        {
            const int PageSize = 30;

            // 1ページ目を取得して、全体の件数（total）を知る
            ProductPage? firstPage = await Http.GetFromJsonAsync<ProductPage>($"{DummyJsonUrl}products?limit={PageSize}&skip=0", JsonOptions);
            if (firstPage is null)
            {
                return;
            }

            // 何ページ取得すればよいか（割り切れないときは1ページ増やす）
            int pageCount = firstPage.Total / PageSize;
            if (firstPage.Total % PageSize != 0)
            {
                pageCount++;
            }

            List<Product> all = new List<Product>();
            foreach (Product product in firstPage.Products)
            {
                all.Add(product);
            }

            for (int pageNumber = 2; pageNumber <= pageCount; pageNumber++)
            {
                int skip = (pageNumber - 1) * PageSize;
                ProductPage? page = await Http.GetFromJsonAsync<ProductPage>($"{DummyJsonUrl}products?limit={PageSize}&skip={skip}", JsonOptions);
                if (page is null)
                {
                    return;
                }
                foreach (Product product in page.Products)
                {
                    all.Add(product);
                }
                Console.WriteLine($"{pageNumber}ページ目まで取得しました（{all.Count}件）");
            }

            Console.WriteLine($"取得した商品：{all.Count}件（全{firstPage.Total}件）");
            Console.WriteLine($"在庫の合計：{all.Sum(p => p.Stock):N0}個");
        }

        // 演習4：保存されないことを確かめる
        static async Task Exercise4Async()
        {
            var newProduct = new NewProduct("ゲルインクボールペン 0.5mm", "stationery", 1.20m, 240);
            using HttpResponseMessage response = await Http.PostAsJsonAsync($"{DummyJsonUrl}products/add", newProduct, JsonOptions);
            Product? created = await response.Content.ReadFromJsonAsync<Product>(JsonOptions);
            if (created is null)
            {
                Console.WriteLine("追加の結果を読み取れませんでした");
                return;
            }
            Console.WriteLine($"追加しました：ID {created.Id}、{created.Title}");

            try
            {
                Product? found = await Http.GetFromJsonAsync<Product>($"{DummyJsonUrl}products/{created.Id}", JsonOptions);
                Console.WriteLine($"取得できました：{found?.Title}");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine($"ID {created.Id} の商品は見つかりませんでした（練習用APIのため保存されていません）");
            }
        }

        // 演習5：ログインしてユーザー情報を表示する
        static async Task Exercise5Async()
        {
            Console.Write("ユーザー名：");
            string username = (Console.ReadLine() ?? "").Trim();
            Console.Write("パスワード：");
            string password = Console.ReadLine() ?? "";

            try
            {
                var request = new LoginRequest(username, password, 30);
                using HttpResponseMessage loginResponse = await LoginHttp.PostAsJsonAsync($"{DummyJsonUrl}auth/login", request, JsonOptions);
                if (!loginResponse.IsSuccessStatusCode)
                {
                    Console.WriteLine("ユーザー名またはパスワードが違います");
                    return;
                }

                LoginResponse? login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
                if (login is null)
                {
                    Console.WriteLine("ログインの結果を読み取れませんでした");
                    return;
                }

                using var meRequest = new HttpRequestMessage(HttpMethod.Get, $"{DummyJsonUrl}auth/me");
                meRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
                using HttpResponseMessage meResponse = await LoginHttp.SendAsync(meRequest);
                meResponse.EnsureSuccessStatusCode();

                UserInfo? user = await meResponse.Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
                Console.WriteLine($"ようこそ、{user?.FirstName} {user?.LastName}さん");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("通信がタイムアウトしました（10秒）。時間をおいて、もう一度お試しください。");
            }
        }
    }
}
