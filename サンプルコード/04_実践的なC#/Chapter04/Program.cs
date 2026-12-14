using System.Text;
using CsvHelper;

namespace Chapter04
{
    // 第4部を教材どおりに進めたときの完成形
    // 本文のサンプルを1つずつメソッドにまとめ、節を選んで実行できるようにしています。
    internal class Program
    {
        static void Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第4部 本文のサンプル =====");
                Console.WriteLine("1：4-1 Dictionary");
                Console.WriteLine("2：4-2 LINQ");
                Console.WriteLine("3：4-3 ファイルの入出力");
                Console.WriteLine("4：4-4 null の警告と付き合う");
                Console.WriteLine("5：4-5 NuGet（CsvHelper）");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        SampleDictionaryBasics();
                        SampleDictionaryTotal();
                        break;
                    case "2":
                        SampleLinqIntro();
                        SampleLinqMethods();
                        SampleLinqChain();
                        SampleGroupBy();
                        break;
                    case "3":
                        SampleFileBasics();
                        SampleFileError();
                        SampleWriteCsv();
                        SampleReadCsv();
                        SampleEncoding();
                        break;
                    case "4":
                        SampleNullWarning();
                        break;
                    case "5":
                        WriteWithCsvHelper();
                        ReadWithCsvHelper();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("番号を入力してください。");
                        break;
                }
            }
        }

        /// <summary>サンプル用の商品一覧を作る</summary>
        static List<Product> CreateProducts()
        {
            return new List<Product>
            {
                new Product(1, "ゲルインクボールペン 0.5mm 黒", "stationery", 1.20m, 240),
                new Product(2, "リングノート B5 罫線", "stationery", 2.40m, 95),
                new Product(3, "蛍光ペン 6色セット", "stationery", 5.60m, 0),
                new Product(4, "オフィスチェア メッシュ", "office-furniture", 189.00m, 12),
                new Product(5, "昇降デスク 幅120cm", "office-furniture", 459.00m, 5),
                new Product(6, "ワイヤレスマウス 静音", "pc-accessories", 24.99m, 64),
                new Product(7, "外付けSSD 1TB", "pc-accessories", 109.00m, 3),
                new Product(8, "ドリップコーヒー 50袋", "drinks", 21.00m, 0),
            };
        }

        // ============================================================
        // 4-1 Dictionary
        // ============================================================

        static void SampleDictionaryBasics()
        {
            Console.WriteLine("--- Dictionary の基本");
            // キーが string（カテゴリのコード）、値が string（カテゴリの日本語名）の Dictionary
            Dictionary<string, string> categoryNames = new Dictionary<string, string>();
            categoryNames.Add("stationery", "文房具");
            categoryNames.Add("office-furniture", "オフィス家具");
            categoryNames.Add("pc-accessories", "PC周辺機器");

            Console.WriteLine(categoryNames["stationery"]); // 文房具
            Console.WriteLine(categoryNames.Count);         // 3（組の数）

            categoryNames["drinks"] = "飲料";               // [キー] = 値 で、追加もできる
            categoryNames["drinks"] = "飲み物";             // 同じキーに代入すると、値が上書きされる
            categoryNames.Remove("drinks");                 // キーを指定して削除

            if (categoryNames.ContainsKey("food"))
            {
                Console.WriteLine(categoryNames["food"]);
            }

            if (categoryNames.TryGetValue("pc-accessories", out string? name))
            {
                Console.WriteLine(name);   // PC周辺機器
            }
            else
            {
                Console.WriteLine("カテゴリが見つかりません");
            }

            foreach (var pair in categoryNames)
            {
                Console.WriteLine($"{pair.Key}：{pair.Value}");
            }
        }

        static void SampleDictionaryTotal()
        {
            Console.WriteLine("--- Dictionary で集計する");
            List<Product> products = CreateProducts();
            Dictionary<string, int> stockByCategory = new Dictionary<string, int>();

            foreach (Product product in products)
            {
                if (stockByCategory.ContainsKey(product.Category))
                {
                    stockByCategory[product.Category] += product.Stock;  // すでにあれば足す
                }
                else
                {
                    stockByCategory[product.Category] = product.Stock;   // まだなければ作る
                }
            }

            foreach (var pair in stockByCategory)
            {
                Console.WriteLine($"{pair.Key}：在庫 {pair.Value}個");
            }
        }

        // ============================================================
        // 4-2 LINQ
        // ============================================================

        static void SampleLinqIntro()
        {
            Console.WriteLine("--- LINQ とは");
            List<decimal> prices = new List<decimal> { 1.20m, 4.50m, 3.80m };
            Console.WriteLine(prices.Sum()); // 9.50
            Console.WriteLine(prices.Max()); // 4.50

            List<Product> products = CreateProducts();
            List<Product> inStock = products.Where(p => p.Stock > 0).ToList();
            Console.WriteLine($"在庫がある商品：{inStock.Count}件");
        }

        static void SampleLinqMethods()
        {
            Console.WriteLine("--- よく使う LINQ のメソッド");
            List<Product> products = CreateProducts();

            // 絞り込み：在庫が10個以下の商品
            List<Product> lowStock = products.Where(p => p.Stock <= 10).ToList();

            // 変換：商品名だけを取り出す
            List<string> titles = products.Select(p => p.Title).ToList();

            // 並べ替え：価格の安い順、高い順
            List<Product> cheapFirst = products.OrderBy(p => p.Price).ToList();
            List<Product> expensiveFirst = products.OrderByDescending(p => p.Price).ToList();

            // 並べ替え：カテゴリ順にして、同じカテゴリの中では価格の安い順
            List<Product> sorted = products.OrderBy(p => p.Category).ThenBy(p => p.Price).ToList();

            // 集計
            int count = products.Count(p => p.Stock == 0);       // 在庫切れの数
            decimal total = products.Sum(p => p.Price * p.Stock); // 在庫金額の合計
            decimal average = products.Average(p => p.Price);     // 平均価格
            decimal max = products.Max(p => p.Price);             // いちばん高い価格

            // 条件に合うものがあるか
            bool hasOutOfStock = products.Any(p => p.Stock == 0);

            // 条件に合う最初の1つ（なければ null）
            Product? found = products.FirstOrDefault(p => p.Id == 7);

            Console.WriteLine($"在庫10個以下：{lowStock.Count}件");
            Console.WriteLine($"最初の商品名：{titles[0]}");
            Console.WriteLine($"いちばん安い商品：{cheapFirst[0].Title}");
            Console.WriteLine($"いちばん高い商品：{expensiveFirst[0].Title}");
            Console.WriteLine($"カテゴリ順の先頭：{sorted[0].Title}");
            Console.WriteLine($"在庫切れ：{count}件、在庫金額：{total:N2}ドル、平均価格：{average:N2}ドル、最高価格：{max:N2}ドル");
            Console.WriteLine($"在庫切れがあるか：{hasOutOfStock}");
            Console.WriteLine($"ID 7：{found}");
        }

        static void SampleLinqChain()
        {
            Console.WriteLine("--- つなげて書く");
            List<Product> products = CreateProducts();

            List<string> lowStockTitles = products
                .Where(p => p.Stock <= 10)      // 在庫が10個以下のものを
                .OrderBy(p => p.Stock)          // 在庫の少ない順に並べて
                .Select(p => $"{p.Title}（在庫 {p.Stock}）") // 「商品名（在庫n）」の文字列にして
                .ToList();                      // List にする

            foreach (string text in lowStockTitles)
            {
                Console.WriteLine(text);
            }
        }

        static void SampleGroupBy()
        {
            Console.WriteLine("--- グループに分けて集計する（GroupBy）");
            List<Product> products = CreateProducts();
            var groups = products.GroupBy(p => p.Category);

            foreach (var group in groups)
            {
                // group.Key が、グループ分けに使った値（ここではカテゴリ）
                // group そのものが、そのカテゴリの商品の並び
                int stock = group.Sum(p => p.Stock);
                Console.WriteLine($"{group.Key}：{group.Count()}商品、在庫 {stock}個");
            }
        }

        // ============================================================
        // 4-3 ファイルの入出力
        // ============================================================

        static void SampleFileBasics()
        {
            Console.WriteLine("--- ファイルの書き込みと読み込み");
            // 書き込み（ファイルがなければ作り、あれば上書きする）
            File.WriteAllText("memo.txt", "在庫の確認をする");

            // 読み込み（ファイルの中身をすべて1つの文字列として読む）
            string text = File.ReadAllText("memo.txt");
            Console.WriteLine(text);

            // 追記（ファイルの最後に書き足す）
            File.AppendAllText("memo.txt", "\n発注書を作る");

            // 1行ずつの読み書き
            List<string> lines = new List<string> { "1行目", "2行目", "3行目" };
            File.WriteAllLines("lines.txt", lines);
            string[] readLines = File.ReadAllLines("lines.txt"); // 1行が1つの要素になった配列
            Console.WriteLine(readLines.Length); // 3

            string folder = @"C:\work\reports";
            string path = Path.Combine(folder, "memo.txt"); // C:\work\reports\memo.txt
            Console.WriteLine(path);

            if (File.Exists(path))
            {
                Console.WriteLine("ファイルがあります");
            }
        }

        static void SampleFileError()
        {
            Console.WriteLine("--- ファイルの操作が失敗したとき");
            try
            {
                string text = File.ReadAllText("notfound.txt");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"ファイルが見つかりません：{ex.FileName}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"ファイルを読めませんでした：{ex.Message}");
            }
        }

        static void SampleWriteCsv()
        {
            Console.WriteLine("--- CSVファイルを書き出す");
            List<Product> products = CreateProducts();
            List<string> lines = new List<string>();
            lines.Add("Id,Title,Category,Price,Stock");  // 1行目は見出し（ヘッダー）

            foreach (Product p in products)
            {
                lines.Add(string.Join(",", p.Id, p.Title, p.Category, p.Price, p.Stock));
            }

            File.WriteAllLines("products.csv", lines);
            Console.WriteLine("products.csv を書き出しました");
        }

        static void SampleReadCsv()
        {
            Console.WriteLine("--- CSVファイルを読み込む");
            string[] lines = File.ReadAllLines("products.csv");
            List<Product> products = new List<Product>();

            // 0行目は見出しなので、1行目から読む
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                if (values.Length != 5)
                {
                    Console.WriteLine($"{i + 1}行目：項目の数が正しくありません");
                    continue;
                }

                if (!int.TryParse(values[0], out int id) ||
                    !decimal.TryParse(values[3], out decimal price) ||
                    !int.TryParse(values[4], out int stock))
                {
                    Console.WriteLine($"{i + 1}行目：数値に変換できません");
                    continue;
                }

                products.Add(new Product(id, values[1], values[2], price, stock));
            }

            Console.WriteLine($"{products.Count}件読み込みました");
        }

        static void SampleEncoding()
        {
            Console.WriteLine("--- 文字コードに気をつける");
            string[] lines = File.ReadAllLines("products.csv");

            // new UTF8Encoding(true) が「BOM付きのUTF-8」。何も指定しないと、BOMなしのUTF-8になる
            File.WriteAllLines("products_excel.csv", lines, new UTF8Encoding(true));
            Console.WriteLine("products_excel.csv（BOM付きUTF-8）を書き出しました");

            // .NET 10 では、Shift_JIS などの古い文字コードは、この登録をしないと使えない
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Encoding sjis = Encoding.GetEncoding("shift_jis");

            // 本文では Excel で保存した from_excel.csv を読む例ですが、ここでは
            // 先に Shift_JIS で書き出してから読み込んで、動きを確かめます
            File.WriteAllLines("from_excel.csv", lines, sjis);
            string[] sjisLines = File.ReadAllLines("from_excel.csv", sjis);
            Console.WriteLine($"Shift_JIS で読み込んだ1行目のデータ：{sjisLines[1]}");
        }

        // ============================================================
        // 4-4 null の警告と付き合う
        // ============================================================

        static void SampleNullWarning()
        {
            Console.WriteLine("--- null の警告と付き合う");
            List<Product> products = CreateProducts();
            Product? found = products.FirstOrDefault(p => p.Id == 99);

            // Console.WriteLine(found.Title);  // CS8602 の警告：found が null だとエラーで止まる

            if (found is null)
            {
                Console.WriteLine("ID 99 の商品はありません");
                return;
            }
            Console.WriteLine(found.Title);  // ここでは null でないことがわかっているので、警告は出ない
        }

        // ============================================================
        // 4-5 NuGet で外部のライブラリを使う
        // ============================================================

        /// <summary>CsvHelper で CSV を書き出す</summary>
        static void WriteWithCsvHelper()
        {
            List<ProductCsvRow> rows = new List<ProductCsvRow>
            {
                new ProductCsvRow { Id = 1, Title = "ボールペン 3本組, 黒", Category = "stationery", Price = 3.20m, Stock = 50 },
                new ProductCsvRow { Id = 2, Title = "リングノート B5", Category = "stationery", Price = 2.40m, Stock = 95 },
            };

            using var writer = new StreamWriter("products_helper.csv", false, new UTF8Encoding(true));
            using var csv = CsvWriter.Create(writer);
            csv.WriteRecords(rows);
        }

        /// <summary>CsvHelper で CSV を読み込む</summary>
        static void ReadWithCsvHelper()
        {
            using var csv = CsvReader.FromFile("products_helper.csv");
            List<ProductCsvRow> rows = csv.GetRecords<ProductCsvRow>().ToList();

            foreach (ProductCsvRow row in rows)
            {
                Console.WriteLine($"{row.Id}：{row.Title}（{row.Price}ドル）");
            }
        }
    }
}
