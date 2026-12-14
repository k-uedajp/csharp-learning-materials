using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chapter05
{
    // 第5部を教材どおりに進めたときの完成形
    // 本文のサンプルを1つずつメソッドにまとめ、節を選んで実行できるようにしています。
    internal class Program
    {
        // HttpClient はアプリ全体で1つを作って使い回す
        private static readonly HttpClient Http = new HttpClient();

        // タイムアウトを試すための HttpClient（2秒で諦める）
        private static readonly HttpClient ShortTimeoutHttp = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };

        // JSONの名前の大文字・小文字を区別しないなど、Web API 向けの設定
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        private const string DummyJsonUrl = "https://dummyjson.com/";

        static async Task Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第5部 本文のサンプル =====");
                Console.WriteLine("1：5-2 async と await");
                Console.WriteLine("2：5-3 HttpClient で GET する");
                Console.WriteLine("3：5-4 JSON をレコード型で受け取る");
                Console.WriteLine("4：5-5 クエリ文字列・検索・ページ送り");
                Console.WriteLine("5：5-6 データを送る（POST・PUT・DELETE）");
                Console.WriteLine("6：5-7 ログインとトークン");
                Console.WriteLine("7：5-8 エラー処理とタイムアウト");
                Console.WriteLine("8：5-9 同期と非同期の境界");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                // どのメニューで想定外の例外が起きても、アプリを終了させずにメニューに戻る（5-8）
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("処理を頼みます");
                            string message = await GetMessageAsync();  // 終わるまで待って、結果を受け取る
                            Console.WriteLine(message);
                            break;
                        case "2":
                            await GetZipCodeAsTextAsync();
                            break;
                        case "3":
                            await GetZipCodeWithClassAsync();
                            await GetZipCodeWithRecordAsync();
                            await GetZipCodeShortAsync();
                            break;
                        case "4":
                            await GetProductsAsync();
                            await SearchProductsAsync("phone");
                            await GetPagesAsync();
                            break;
                        case "5":
                            await AddProductAsync();
                            await UpdateAndDeleteAsync();
                            break;
                        case "6":
                            await LoginSampleAsync();
                            break;
                        case "7":
                            await NotFoundSampleAsync();
                            await TimeoutSampleAsync();
                            Product? product = await GetProductSafelyAsync(1);
                            Console.WriteLine($"ID 1：{product?.Title}");
                            await GetProductSafelyAsync(99999);
                            break;
                        case "8":
                            SyncBoundarySample();
                            ResultAndGetResultSample();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("番号を入力してください。");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("想定外のエラーが発生しました。メニューに戻ります。");
                    WriteErrorLog(ex);
                }
            }
        }

        // ============================================================
        // 5-2 async と await
        // ============================================================

        /// <summary>時間のかかる処理（ここでは2秒待つだけ）をして、結果を返す</summary>
        static async Task<string> GetMessageAsync()
        {
            await Task.Delay(2000);   // 2000ミリ秒（2秒）待つ。待っている間、プログラムはほかのことができる
            return "お待たせしました";
        }

        // ============================================================
        // 5-3 HttpClient で GET する
        // ============================================================

        static async Task GetZipCodeAsTextAsync()
        {
            string url = "https://zipcloud.ibsnet.co.jp/api/search?zipcode=1000001";
            string json = await Http.GetStringAsync(url);
            Console.WriteLine(json);
        }

        // ============================================================
        // 5-4 JSON をレコード型で受け取る
        // ============================================================

        static async Task GetZipCodeWithClassAsync()
        {
            string url = "https://zipcloud.ibsnet.co.jp/api/search?zipcode=1000001";
            string json = await Http.GetStringAsync(url);

            ZipCloudResponseClass? response = JsonSerializer.Deserialize<ZipCloudResponseClass>(json, JsonOptions);
            if (response is null || response.Results is null)
            {
                Console.WriteLine("住所が見つかりませんでした");
                return;
            }

            foreach (ZipCloudAddressClass address in response.Results)
            {
                Console.WriteLine($"{address.Address1}{address.Address2}{address.Address3}");
            }
        }

        static async Task GetZipCodeWithRecordAsync()
        {
            string url = "https://zipcloud.ibsnet.co.jp/api/search?zipcode=1000001";
            string json = await Http.GetStringAsync(url);

            ZipCloudResponse? response = JsonSerializer.Deserialize<ZipCloudResponse>(json, JsonOptions);
            if (response is null || response.Results is null)
            {
                Console.WriteLine("住所が見つかりませんでした");
                return;
            }

            foreach (ZipCloudAddress address in response.Results)
            {
                Console.WriteLine($"{address.Address1}{address.Address2}{address.Address3}");
            }
        }

        static async Task GetZipCodeShortAsync()
        {
            string url = "https://zipcloud.ibsnet.co.jp/api/search?zipcode=1000001";
            ZipCloudResponse? response = await Http.GetFromJsonAsync<ZipCloudResponse>(url, JsonOptions);

            if (response?.Results is null)
            {
                Console.WriteLine("住所が見つかりませんでした");
                return;
            }
            Console.WriteLine($"{response.Results[0].Address1}{response.Results[0].Address2}");
        }

        // ============================================================
        // 5-5 クエリ文字列・検索・ページ送り
        // ============================================================

        static async Task GetProductsAsync()
        {
            string url = $"{DummyJsonUrl}products?limit=5&skip=0";
            ProductPage? page = await Http.GetFromJsonAsync<ProductPage>(url, JsonOptions);
            if (page is null)
            {
                return;
            }

            Console.WriteLine($"全{page.Total}件のうち、{page.Products.Count}件を取得しました");
            foreach (Product product in page.Products)
            {
                Console.WriteLine($"{product.Id}：{product.Title}（{product.Price}ドル）");
            }
        }

        static async Task SearchProductsAsync(string keyword)
        {
            // 空白や日本語、& などの記号を、URLに使える形に変換する
            string url = $"{DummyJsonUrl}products/search?q={Uri.EscapeDataString(keyword)}&limit=5";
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

        static async Task GetPagesAsync()
        {
            const int PageSize = 10;

            for (int pageNumber = 1; pageNumber <= 3; pageNumber++)
            {
                int skip = (pageNumber - 1) * PageSize;  // 1ページ目は0件、2ページ目は10件飛ばす
                string url = $"{DummyJsonUrl}products?limit={PageSize}&skip={skip}";
                ProductPage? page = await Http.GetFromJsonAsync<ProductPage>(url, JsonOptions);
                if (page is null)
                {
                    return;
                }

                int first = skip + 1;
                int last = skip + page.Products.Count;
                Console.WriteLine($"{pageNumber}ページ目：{first}～{last}件目（全{page.Total}件）");
            }
        }

        // ============================================================
        // 5-6 データを送る（POST・PUT・DELETE）
        // ============================================================

        static async Task AddProductAsync()
        {
            var newProduct = new NewProduct("ゲルインクボールペン 0.5mm", "stationery", 1.20m, 240);

            using HttpResponseMessage response = await Http.PostAsJsonAsync($"{DummyJsonUrl}products/add", newProduct, JsonOptions);
            Console.WriteLine($"ステータスコード：{(int)response.StatusCode} {response.StatusCode}");

            Product? created = await response.Content.ReadFromJsonAsync<Product>(JsonOptions);
            Console.WriteLine($"追加された商品：ID {created?.Id}、{created?.Title}");
        }

        static async Task UpdateAndDeleteAsync()
        {
            // 更新：ID 1 の商品の価格と在庫を変える
            var update = new ProductUpdate(12.50m, 30);
            using HttpResponseMessage putResponse = await Http.PutAsJsonAsync($"{DummyJsonUrl}products/1", update, JsonOptions);
            Product? updated = await putResponse.Content.ReadFromJsonAsync<Product>(JsonOptions);
            Console.WriteLine($"更新後：{updated?.Title} {updated?.Price}ドル（在庫 {updated?.Stock}）");

            // 削除：ID 1 の商品を削除する
            using HttpResponseMessage deleteResponse = await Http.DeleteAsync($"{DummyJsonUrl}products/1");
            DeletedProduct? deleted = await deleteResponse.Content.ReadFromJsonAsync<DeletedProduct>(JsonOptions);
            if (deleted is not null && deleted.IsDeleted)
            {
                // deletedOn は UTC の時刻で返ってくるので、日本時間に直して表示する
                string deletedOn = deleted.DeletedOn.ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss");
                Console.WriteLine($"削除しました：{deleted.Title}（{deletedOn}）");
            }
        }

        // ============================================================
        // 5-7 ログインとトークン
        // ============================================================

        /// <summary>ログインして、トークンを返す。失敗したら null を返す。</summary>
        static async Task<string?> LoginAsync(string username, string password)
        {
            var request = new LoginRequest(username, password, 30); // トークンの有効期限は30分
            using HttpResponseMessage response = await Http.PostAsJsonAsync($"{DummyJsonUrl}auth/login", request, JsonOptions);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"ログインに失敗しました（{(int)response.StatusCode}）");
                return null;
            }

            LoginResponse? login = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
            return login?.AccessToken;
        }

        /// <summary>トークンを付けて、ログイン中のユーザーを取得する</summary>
        static async Task<UserInfo?> GetCurrentUserAsync(string token)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{DummyJsonUrl}auth/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage response = await Http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"ユーザー情報を取得できませんでした（{(int)response.StatusCode}）");
                return null;
            }
            return await response.Content.ReadFromJsonAsync<UserInfo>(JsonOptions);
        }

        static async Task LoginSampleAsync()
        {
            // DummyJSON に用意されている練習用のアカウント
            string? token = await LoginAsync("emilys", "emilyspass");
            if (token is null)
            {
                return;
            }

            UserInfo? user = await GetCurrentUserAsync(token);
            Console.WriteLine($"ログイン中：{user?.FirstName} {user?.LastName}（{user?.Email}）");

            // わざと間違ったトークンを付けると、失敗する
            await GetCurrentUserAsync("wrong-token");
        }

        // ============================================================
        // 5-8 エラー処理とタイムアウト
        // ============================================================

        static async Task NotFoundSampleAsync()
        {
            try
            {
                // 存在しない ID を指定する
                Product? product = await Http.GetFromJsonAsync<Product>($"{DummyJsonUrl}products/99999", JsonOptions);
                Console.WriteLine(product?.Title);
            }
            catch (HttpRequestException ex)
            {
                // ex.StatusCode に、ステータスコードが入っている（通信自体ができなかったときは null）
                Console.WriteLine($"取得できませんでした（{(int?)ex.StatusCode}）：{ex.Message}");
            }
        }

        static async Task TimeoutSampleAsync()
        {
            try
            {
                // 3秒遅れて返事が来るようにする
                string json = await ShortTimeoutHttp.GetStringAsync($"{DummyJsonUrl}products/1?delay=3000");
                Console.WriteLine("取得できました");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("通信がタイムアウトしました。時間をおいて、もう一度お試しください。");
            }
        }

        /// <summary>商品を1件取得する。失敗したときはメッセージを表示して null を返す。</summary>
        static async Task<Product?> GetProductSafelyAsync(int id)
        {
            try
            {
                return await Http.GetFromJsonAsync<Product>($"{DummyJsonUrl}products/{id}", JsonOptions);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine($"ID {id} の商品は見つかりませんでした。");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"通信エラーが発生しました：{ex.Message}");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("通信がタイムアウトしました。");
            }
            catch (JsonException)
            {
                Console.WriteLine("受け取ったデータの形が想定と違います。");
            }
            catch (Exception ex)
            {
                // ここまでのどれにも当てはまらない、想定外の例外
                Console.WriteLine("想定外のエラーが発生しました。お手数ですが、管理者に連絡してください。");
                WriteErrorLog(ex);
            }
            return null;
        }

        /// <summary>例外の詳しい内容を、ログファイル（error.log）に追記する</summary>
        static void WriteErrorLog(Exception ex)
        {
            // {ex} と書くと ex.ToString() の結果が入る。例外の種類・メッセージに加えて、どこで起きたか（スタックトレース）も含まれる
            string log = $"{DateTime.Now:yyyy/MM/dd HH:mm:ss} {ex}\n";
            File.AppendAllText("error.log", log);
        }

        // ============================================================
        // 5-9 同期と非同期の境界
        // ============================================================

        static void SyncBoundarySample()
        {
            IAddressFinder finder = new ZipCloudAddressFinder(Http, JsonOptions);
            string? address = finder.FindAddress("1000001");
            Console.WriteLine(address ?? "住所が見つかりませんでした");
        }

        static void ResultAndGetResultSample()
        {
            string url = $"{DummyJsonUrl}products/99999";   // 存在しない ID（404 になる）

            try
            {
                Product? product = Http.GetFromJsonAsync<Product>(url, JsonOptions).Result;
                Console.WriteLine(product?.Title);
            }
            catch (AggregateException ex)
            {
                // .Result では、本当の例外が AggregateException に包まれて届く
                Console.WriteLine($".Result：{ex.GetType().Name}（中身は {ex.InnerException?.GetType().Name}）");
            }

            try
            {
                Product? product = Http.GetFromJsonAsync<Product>(url, JsonOptions).GetAwaiter().GetResult();
                Console.WriteLine(product?.Title);
            }
            catch (HttpRequestException ex)
            {
                // GetAwaiter().GetResult() では、本当の例外がそのまま届く
                Console.WriteLine($"GetAwaiter().GetResult()：{ex.GetType().Name}");
            }
        }
    }
}
