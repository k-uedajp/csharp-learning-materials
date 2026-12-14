using System.Net.Http.Json;
using System.Text.Json;

namespace Chapter06Answers
{
    // 第6部 演習問題の解答例
    // 実行すると番号を聞かれるので、動かしたい演習の番号を入力してください。
    internal class Program
    {
        // データベース（解答例用。本文の Chapter06 とは別のフォルダにできる）
        private static readonly ProductDatabase Db = new ProductDatabase("shop.db");

        // 演習5用：HttpClient はアプリ全体で1つを作って使い回す（5-3）
        private static readonly HttpClient Http = new HttpClient();

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        static async Task Main(string[] args)
        {
            // テーブルを用意し、空のときはサンプルの商品を入れておく
            Db.Initialize();
            if (Db.GetAll().Count == 0)
            {
                Db.ReplaceAll(CreateSampleProducts());
            }

            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第6部 演習の解答例 =====");
                Console.WriteLine("1：カテゴリで絞り込む");
                Console.WriteLine("2：在庫の状況を集計する");
                Console.WriteLine("3：商品を登録する");
                Console.WriteLine("4：まとめて入荷する");
                Console.WriteLine("5：Web APIの商品をデータベースに保存する");
                Console.WriteLine("9：サンプルの商品に戻す");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                // どの演習で想定外の例外が起きても、アプリを終了させずにメニューに戻る（5-8）
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Exercise1();
                            break;
                        case "2":
                            Exercise2();
                            break;
                        case "3":
                            Exercise3();
                            break;
                        case "4":
                            Exercise4();
                            break;
                        case "5":
                            await Exercise5Async();
                            break;
                        case "9":
                            Db.ReplaceAll(CreateSampleProducts());
                            Console.WriteLine("サンプルの商品に戻しました。");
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
                    Console.WriteLine($"想定外のエラーが発生しました。メニューに戻ります。（{ex.Message}）");
                }
            }
        }

        /// <summary>サンプルの商品（本文の 6-2 と同じ内容）</summary>
        static List<Product> CreateSampleProducts()
        {
            return new List<Product>
            {
                new Product(1, "ゲルインクボールペン 0.5mm 黒", "stationery", 1.20m, 240, null),
                new Product(2, "リングノート B5 罫線", "stationery", 2.40m, 95, null),
                new Product(3, "蛍光ペン 6色セット", "stationery", 5.60m, 0, "来週入荷予定"),
                new Product(4, "オフィスチェア メッシュ", "office-furniture", 189.00m, 12, null),
                new Product(5, "昇降デスク 幅120cm", "office-furniture", 459.00m, 5, "組み立て式"),
                new Product(6, "ワイヤレスマウス 静音", "pc-accessories", 24.99m, 64, null),
                new Product(7, "外付けSSD 1TB", "pc-accessories", 109.00m, 3, null),
                new Product(8, "ドリップコーヒー 50袋", "drinks", 21.00m, 0, null),
            };
        }

        // ============================================================
        // 演習1 カテゴリで絞り込む
        // ============================================================
        static void Exercise1()
        {
            Console.Write("カテゴリを入力してください（例：stationery）：");
            string category = (Console.ReadLine() ?? "").Trim();

            // 入力はパラメータで渡している（ProductDatabase.FindByCategory の中）
            List<Product> products = Db.FindByCategory(category);
            if (products.Count == 0)
            {
                Console.WriteLine("そのカテゴリの商品はありません");
                return;
            }

            foreach (Product product in products)
            {
                Console.WriteLine($"{product.Id}：{product.Title} {product.Price:N2}ドル");
            }
        }

        // ============================================================
        // 演習2 在庫の状況を集計する
        // ============================================================
        static void Exercise2()
        {
            Console.WriteLine($"在庫が0の商品：{Db.CountOutOfStock()}件");
            Console.WriteLine($"在庫数の合計：{Db.GetTotalStock():N0}個");
        }

        // ============================================================
        // 演習3 商品を登録する
        // ============================================================
        static void Exercise3()
        {
            Console.Write("商品名：");
            string title = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("商品名を入力してください");
                return;
            }

            Console.Write("カテゴリ：");
            string category = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("カテゴリを入力してください");
                return;
            }

            Console.Write("価格（ドル）：");
            string priceText = Console.ReadLine() ?? "";
            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                Console.WriteLine("価格は0以上の数値で入力してください");
                return;
            }

            Console.Write("在庫数：");
            string stockText = Console.ReadLine() ?? "";
            if (!int.TryParse(stockText, out int stock) || stock < 0)
            {
                Console.WriteLine("在庫数は0以上の整数で入力してください");
                return;
            }

            // 備考は入力しないので null
            int newId = Db.Add(title, category, price, stock, null);

            Product? added = Db.FindById(newId);
            if (added is null)
            {
                Console.WriteLine("登録した商品が見つかりませんでした");
                return;
            }
            Console.WriteLine($"登録しました：{added.Id}：{added.Title}（{added.Category}）{added.Price:N2}ドル 在庫{added.Stock}");
        }

        // ============================================================
        // 演習4 まとめて入荷する
        // ============================================================
        static void Exercise4()
        {
            ShowStocks("入荷前");

            // 1回目：成功する
            TryReceive(new Dictionary<int, int> { { 1, 5 }, { 3, 20 } }, "1回目（ID 1 に5個、ID 3 に20個）");
            ShowStocks("1回目の後");

            // 2回目：ID 999 がないので失敗し、ID 1 の入荷も取り消される
            TryReceive(new Dictionary<int, int> { { 1, 5 }, { 999, 1 } }, "2回目（ID 1 に5個、ID 999 に1個）");
            ShowStocks("2回目の後");

            // 3回目：数量が0なので、データベースに触る前に失敗する
            TryReceive(new Dictionary<int, int> { { 1, 0 } }, "3回目（ID 1 に0個）");
            ShowStocks("3回目の後");

            Console.WriteLine("--- 在庫の履歴（新しい順に3件）---");
            foreach (StockHistory history in Db.GetHistories().Take(3))
            {
                Console.WriteLine($"{history.ChangedAt.ToLocalTime():yyyy/MM/dd HH:mm:ss} ID {history.ProductId}：{history.Quantity}");
            }
        }

        /// <summary>入荷を試し、結果を表示する</summary>
        static void TryReceive(Dictionary<int, int> items, string label)
        {
            try
            {
                Db.Receive(items);
                Console.WriteLine($"{label}：成功しました。");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"{label}：入力が正しくありません。{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"{label}：失敗しました。{ex.Message}");
            }
        }

        /// <summary>ID 1・3 の在庫を表示する</summary>
        static void ShowStocks(string label)
        {
            Console.WriteLine($"[{label}] ID 1：{Db.FindById(1)?.Stock}　ID 3：{Db.FindById(3)?.Stock}");
        }

        // ============================================================
        // 演習5 Web APIの商品をデータベースに保存する
        // ============================================================
        static async Task Exercise5Async()
        {
            ApiProductPage? page;
            try
            {
                page = await Http.GetFromJsonAsync<ApiProductPage>("https://dummyjson.com/products?limit=30", JsonOptions);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"商品を取得できませんでした。インターネットの接続を確認してください。（{ex.Message}）");
                return;
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("通信がタイムアウトしました。時間をおいて、もう一度お試しください。");
                return;
            }

            if (page is null || page.Products.Count == 0)
            {
                Console.WriteLine("商品を取得できませんでした。");
                return;
            }

            // API の型から、この部の Product に詰め替える（備考はないので null）
            List<Product> products = new List<Product>();
            foreach (ApiProduct apiProduct in page.Products)
            {
                products.Add(new Product(apiProduct.Id, apiProduct.Title, apiProduct.Category, apiProduct.Price, apiProduct.Stock, null));
            }

            // 削除と追加を1つのトランザクションで行う（ProductDatabase.ReplaceAll の中）
            Db.ReplaceAll(products);

            List<Product> saved = Db.GetAll();
            Console.WriteLine($"{saved.Count}件の商品を保存しました。");
            Console.WriteLine("--- 価格の高い順に5件 ---");
            foreach (Product product in saved.OrderByDescending(p => p.Price).Take(5))
            {
                Console.WriteLine($"{product.Id}：{product.Title}（{product.Category}）{product.Price:N2}ドル 在庫{product.Stock}");
            }
            Console.WriteLine("（メニューの 9 で、サンプルの商品に戻せます）");
        }
    }
}
