using System.Text;

namespace Chapter04Answers
{
    // 第4部 演習問題の解答例
    // 実行すると番号を聞かれるので、動かしたい演習の番号を入力してください。
    internal class Program
    {
        static void Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第4部 演習の解答例 =====");
                Console.WriteLine("1：カテゴリ名を付けて表示する");
                Console.WriteLine("2：在庫の少ない商品");
                Console.WriteLine("3：カテゴリごとの在庫金額");
                Console.WriteLine("4：CSVの読み込みとエラーの記録");
                Console.WriteLine("5：在庫切れ商品の一覧をExcel用に書き出す");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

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
                        Exercise5();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("0〜5の番号を入力してください。");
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

        // 演習1：カテゴリ名を付けて表示する
        static void Exercise1()
        {
            Dictionary<string, string> categoryNames = new Dictionary<string, string>();
            categoryNames.Add("stationery", "文房具");
            categoryNames.Add("office-furniture", "オフィス家具");
            categoryNames.Add("pc-accessories", "PC周辺機器");

            foreach (Product product in CreateProducts())
            {
                string categoryName;
                if (categoryNames.TryGetValue(product.Category, out string? name))
                {
                    categoryName = name;
                }
                else
                {
                    categoryName = "その他";
                }
                Console.WriteLine($"【{categoryName}】{product.Title}");
            }
        }

        // 演習2：在庫の少ない商品
        static void Exercise2()
        {
            List<Product> lowStock = CreateProducts()
                .Where(p => p.Stock <= 10)
                .OrderBy(p => p.Stock)
                .ToList();

            foreach (Product product in lowStock)
            {
                Console.WriteLine($"{product.Title}（在庫{product.Stock}）");
            }
            Console.WriteLine($"在庫が少ない商品：{lowStock.Count}件");
        }

        // 演習3：カテゴリごとの在庫金額
        static void Exercise3()
        {
            var groups = CreateProducts()
                .GroupBy(p => p.Category)
                .OrderByDescending(g => g.Sum(p => p.Price * p.Stock));

            foreach (var group in groups)
            {
                decimal value = group.Sum(p => p.Price * p.Stock);
                Console.WriteLine($"{group.Key}：{group.Count()}商品、在庫金額 {value:N2}ドル");
            }
        }

        // 演習4：CSVの読み込みとエラーの記録
        static void Exercise4()
        {
            string[] lines;
            try
            {
                lines = File.ReadAllLines("products.csv");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("products.csv が見つかりません。「出力ディレクトリにコピー」の設定を確認してください。");
                return;
            }

            List<Product> products = new List<Product>();
            List<string> errors = new List<string>();

            // 0行目は見出しなので、1行目から読む
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                if (values.Length != 5)
                {
                    errors.Add($"{i + 1}行目：項目の数が正しくありません");
                    continue;
                }

                if (!int.TryParse(values[0], out int id) ||
                    !decimal.TryParse(values[3], out decimal price) ||
                    !int.TryParse(values[4], out int stock))
                {
                    errors.Add($"{i + 1}行目：数値に変換できません");
                    continue;
                }

                products.Add(new Product(id, values[1], values[2], price, stock));
            }

            decimal total = products.Sum(p => p.Price * p.Stock);
            Console.WriteLine($"読み込めた商品：{products.Count}件、在庫金額の合計：{total:N2}ドル");

            if (errors.Count > 0)
            {
                Console.WriteLine("読み込めなかった行：");
                foreach (string error in errors)
                {
                    Console.WriteLine(error);
                }
            }
        }

        // 演習5：在庫切れ商品の一覧をExcel用に書き出す
        static void Exercise5()
        {
            List<string> lines = new List<string>();
            lines.Add("ID,商品名,カテゴリ");

            foreach (Product product in CreateProducts().Where(p => p.Stock == 0))
            {
                lines.Add(string.Join(",", product.Id, product.Title, product.Category));
            }

            // Excel で開いても文字化けしないように、BOM付きのUTF-8で保存する
            File.WriteAllLines("out_of_stock.csv", lines, new UTF8Encoding(true));
            Console.WriteLine("out_of_stock.csv を書き出しました。中身：");

            foreach (string line in File.ReadAllLines("out_of_stock.csv"))
            {
                Console.WriteLine(line);
            }
        }
    }
}
