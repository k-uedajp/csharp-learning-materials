namespace Chapter02
{
    // 第2部を教材どおりに進めたときの完成形
    // 本文では Main を書き換えながら進めますが、ここでは本文のサンプルを
    // 1つずつメソッドにまとめ、節を選んで実行できるようにしています。
    internal class Program
    {
        static void Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第2部 本文のサンプル =====");
                Console.WriteLine("1：2-1 変数と型");
                Console.WriteLine("2：2-2 演算子");
                Console.WriteLine("3：2-3 条件分岐");
                Console.WriteLine("4：2-4 繰り返し");
                Console.WriteLine("5：2-5 配列と List<T>");
                Console.WriteLine("6：2-6 メソッド");
                Console.WriteLine("7：2-7 文字列の操作");
                Console.WriteLine("8：2-8 日付と時刻");
                Console.WriteLine("9：2-9 例外処理の入門");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Sample01();
                        Sample02();
                        Sample03();
                        Sample04();
                        Sample05();
                        Sample06();
                        Sample07();
                        Sample08();
                        break;
                    case "2":
                        Sample09();
                        Sample10();
                        break;
                    case "3":
                        Sample11();
                        Sample12();
                        Sample13();
                        break;
                    case "4":
                        Sample14();
                        Sample15();
                        Sample16();
                        Sample17();
                        break;
                    case "5":
                        Sample18();
                        Sample19();
                        Sample20();
                        Sample21();
                        break;
                    case "6":
                        Sample22();
                        Sample24();
                        Sample25();
                        break;
                    case "7":
                        Sample26();
                        Sample27();
                        break;
                    case "8":
                        Sample28();
                        Sample29();
                        Sample30();
                        Sample31();
                        Sample32();
                        Sample33();
                        break;
                    case "9":
                        Sample34();
                        Sample35();
                        Sample36();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("番号を入力してください。");
                        break;
                }
            }
        }

        // ============================================================
        // 2-1 変数と型
        // ============================================================

        /// <summary>変数とは（本文のサンプル1）</summary>
        static void Sample01()
        {
            Console.WriteLine("--- 変数とは");
            int stock = 25;            // 整数を入れる箱「stock」に、25を入れる
            string title = "ボールペン"; // 文字列を入れる箱「title」に、"ボールペン"を入れる

            Console.WriteLine(title);
            Console.WriteLine(stock);
        }

        /// <summary>変数とは（本文のサンプル2）</summary>
        static void Sample02()
        {
            Console.WriteLine("--- 変数とは");
            int stock = 25;
            stock = 20;                // 値を入れ替える（型はもう書かない）
            Console.WriteLine(stock);  // 20
        }

        /// <summary>よく使う型（本文のサンプル3）</summary>
        static void Sample03()
        {
            Console.WriteLine("--- よく使う型");
            double d = 0.1 + 0.2;
            decimal m = 0.1m + 0.2m;
            Console.WriteLine(d == 0.3);  // False（ほんのわずかにずれている）
            Console.WriteLine(m == 0.3m); // True
        }

        /// <summary>var で型を省略する（本文のサンプル4）</summary>
        static void Sample04()
        {
            Console.WriteLine("--- var で型を省略する");
            var title = "ボールペン"; // string になる
            var stock = 25;           // int になる
            var price = 1.20m;        // decimal になる
        }

        /// <summary>const（定数）（本文のサンプル5）</summary>
        static void Sample05()
        {
            Console.WriteLine("--- const（定数）");
            const decimal TaxRate = 0.10m; // 消費税率
            const int PageSize = 20;       // 1ページの件数
        }

        /// <summary>型の変換（本文のサンプル6）</summary>
        static void Sample06()
        {
            Console.WriteLine("--- 型の変換");
            int stock = 25;
            long bigStock = stock;      // OK：小さい型から大きい型へは、自動で変換される

            double rate = 159.74;
            int rounded = (int)rate;    // (int) を付けると、強制的に変換できる（小数点以下は切り捨て）
            Console.WriteLine(rounded); // 159
        }

        /// <summary>型の変換（本文のサンプル7）</summary>
        static void Sample07()
        {
            Console.WriteLine("--- 型の変換");
            string input = "25";
            int stock = int.Parse(input);
            decimal price = decimal.Parse("19.99");
            Console.WriteLine(stock + 1);  // 26
        }

        /// <summary>型の変換（本文のサンプル8）</summary>
        static void Sample08()
        {
            Console.WriteLine("--- 型の変換");
            int stock = 25;
            string text = stock.ToString(); // "25"
        }

        // ============================================================
        // 2-2 演算子
        // ============================================================

        /// <summary>代入の省略形（本文のサンプル9）</summary>
        static void Sample09()
        {
            Console.WriteLine("--- 代入の省略形");
            int stock = 10;
            stock = stock + 5; // 15
            stock += 5;        // 20（上と同じ意味の省略形）
            stock -= 3;        // 17
            stock++;           // 18（1増やす）
            stock--;           // 17（1減らす）
        }

        /// <summary>文字列の連結（本文のサンプル10）</summary>
        static void Sample10()
        {
            Console.WriteLine("--- 文字列の連結");
            string title = "ボールペン";
            Console.WriteLine("商品名：" + title);  // 連結
            Console.WriteLine($"商品名：{title}");  // 文字列補間（おすすめ）
        }

        // ============================================================
        // 2-3 条件分岐
        // ============================================================

        /// <summary>if 文（本文のサンプル11）</summary>
        static void Sample11()
        {
            Console.WriteLine("--- if 文");
            int stock = 3;

            if (stock == 0)
            {
                Console.WriteLine("在庫切れ");
            }
            else if (stock <= 5)
            {
                Console.WriteLine("残りわずか");
            }
            else
            {
                Console.WriteLine("在庫あり");
            }
        }

        /// <summary>switch 文（本文のサンプル12）</summary>
        static void Sample12()
        {
            Console.WriteLine("--- switch 文");
            string category = "stationery";

            switch (category)
            {
                case "stationery":
                    Console.WriteLine("文房具");
                    break;
                case "drinks":
                    Console.WriteLine("飲料");
                    break;
                default:
                    Console.WriteLine("その他");
                    break;
            }
        }

        /// <summary>switch 式（本文のサンプル13）</summary>
        static void Sample13()
        {
            Console.WriteLine("--- switch 式");
            string category = "stationery";
            string label = category switch
            {
                "stationery" => "文房具",
                "drinks" => "飲料",
                _ => "その他",   // _ は「それ以外すべて」
            };
            Console.WriteLine(label);
        }

        // ============================================================
        // 2-4 繰り返し
        // ============================================================

        /// <summary>for 文（本文のサンプル14）</summary>
        static void Sample14()
        {
            Console.WriteLine("--- for 文");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"{i}回目");
            }
        }

        /// <summary>while 文（本文のサンプル15）</summary>
        static void Sample15()
        {
            Console.WriteLine("--- while 文");
            int stock = 10;
            int days = 0;
            while (stock > 0)
            {
                stock -= 3;  // 1日に3個売れる
                days++;
            }
            Console.WriteLine($"{days}日で在庫がなくなります"); // 4日
        }

        /// <summary>foreach 文（本文のサンプル16）</summary>
        static void Sample16()
        {
            Console.WriteLine("--- foreach 文");
            string[] titles = { "ボールペン", "ノート", "付箋" };
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        /// <summary>break と continue（本文のサンプル17）</summary>
        static void Sample17()
        {
            Console.WriteLine("--- break と continue");
            int[] stocks = { 12, 0, 7, 3, 0 };
            foreach (int s in stocks)
            {
                if (s == 0)
                {
                    continue;  // この回だけ飛ばして、次へ進む
                }
                if (s < 5)
                {
                    break;     // 繰り返しをすぐに終わる
                }
                Console.WriteLine(s);
            }
            // 表示されるのは 12 と 7
        }

        // ============================================================
        // 2-5 配列と List<T>
        // ============================================================

        /// <summary>配列（本文のサンプル18）</summary>
        static void Sample18()
        {
            Console.WriteLine("--- 配列");
            decimal[] prices = { 1.20m, 4.50m, 3.80m };

            Console.WriteLine(prices[0]);      // 1.20（先頭は 0 番目）
            Console.WriteLine(prices.Length);  // 3（要素の数）
            prices[1] = 5.00m;                 // 1番目の値を書き換える
        }

        /// <summary>List（本文のサンプル19）</summary>
        static void Sample19()
        {
            Console.WriteLine("--- List<T>");
            List<string> titles = new List<string>();
            titles.Add("ボールペン");
            titles.Add("ノート");
            titles.Add("付箋");

            Console.WriteLine(titles.Count);           // 3（要素の数。配列の Length にあたる）
            Console.WriteLine(titles[0]);              // ボールペン
            Console.WriteLine(titles.Contains("ノート")); // True

            titles.Remove("ノート");                   // 値を指定して削除
            titles.Insert(0, "コピー用紙");             // 0番目に割り込ませる

            foreach (string title in titles)
            {
                Console.WriteLine(title);  // コピー用紙、ボールペン、付箋
            }
        }

        /// <summary>List（本文のサンプル20）</summary>
        static void Sample20()
        {
            Console.WriteLine("--- List<T>");
            List<decimal> prices = new List<decimal> { 1.20m, 4.50m, 3.80m };
        }

        /// <summary>合計・最大を求める（本文のサンプル21）</summary>
        static void Sample21()
        {
            Console.WriteLine("--- 合計・最大を求める");
            List<decimal> prices = new List<decimal> { 1.20m, 4.50m, 3.80m };

            decimal total = 0m;
            decimal max = prices[0];
            foreach (decimal price in prices)
            {
                total += price;
                if (price > max)
                {
                    max = price;
                }
            }
            Console.WriteLine($"合計：{total}、最大：{max}"); // 合計：9.50、最大：4.50
        }

        // ============================================================
        // 2-6 メソッド
        // ============================================================

        /// <summary>メソッドとは（本文のサンプル22）</summary>
        static void Sample22()
        {
            Console.WriteLine("--- メソッドとは");
            decimal yen = ConvertToYen(19.99m, 159.74m);
            Console.WriteLine($"{yen}円");

            ShowStockStatus(3);
        }

        /// <summary>
        /// ドルの価格を円に換算する
        /// </summary>
        /// <param name="priceUsd">ドルの価格</param>
        /// <param name="usdJpy">1ドルが何円か（為替レート）</param>
        /// <returns>円の価格（1円未満は四捨五入）</returns>
        static decimal ConvertToYen(decimal priceUsd, decimal usdJpy)
        {
            decimal yen = priceUsd * usdJpy;
            // 小数点以下0桁に丸める（0.5 は切り上げる、いわゆる四捨五入）
            return Math.Round(yen, 0, MidpointRounding.AwayFromZero);
        }

        // 在庫の状態を表示するメソッド（値は返さない）
        static void ShowStockStatus(int stock)
        {
            if (stock == 0)
            {
                Console.WriteLine("在庫切れ");
                return;  // ここでメソッドを終わる
            }
            Console.WriteLine($"在庫：{stock}個");
        }

        /// <summary>処理をメソッドに分けるコツ：悪い例（本文のサンプル24）</summary>
        static void Sample24()
        {
            Console.WriteLine("--- 悪い例");
            MethodA(10, 20);
        }

        // メソッド名だけで何をするか分からない、引数2つを足し算しコンソール表示するメソッド
        static void MethodA(int numA, int numB)
        {
            int add = numA + numB;
            Console.WriteLine($"合計：{add}");
        }

        /// <summary>処理をメソッドに分けるコツ：良い例（本文のサンプル25）</summary>
        static void Sample25()
        {
            Console.WriteLine("--- 良い例");
            int total = Add(10, 20);
            DisplayTotal(total);
        }

        // 引数2つを足し算した結果を返却するメソッド
        static int Add(int numA, int numB)
        {
            return numA + numB;
        }

        // 合計：xx　の形でコンソール表示するメソッド
        static void DisplayTotal(int total)
        {
            Console.WriteLine($"合計：{total}");
        }

        // ============================================================
        // 2-7 文字列の操作
        // ============================================================

        /// <summary>文字列補間と書式（本文のサンプル26）</summary>
        static void Sample26()
        {
            Console.WriteLine("--- 文字列補間と書式");
            decimal price = 1234.5m;
            int stock = 1500;
            decimal rate = 0.1234m;

            Console.WriteLine($"{price:N2}");  // 1,234.50（3桁区切り、小数2桁）
            Console.WriteLine($"{price:N0}");  // 1,235（3桁区切り、小数なし。四捨五入される）
            Console.WriteLine($"{stock:N0}個"); // 1,500個
            Console.WriteLine($"{rate:P1}");   // 12.3%（パーセント表示）
        }

        /// <summary>よく使う文字列の操作（本文のサンプル27）</summary>
        static void Sample27()
        {
            Console.WriteLine("--- よく使う文字列の操作");
            string title = "  ゲルインクボールペン 0.5mm  ";

            string trimmed = title.Trim();              // 前後の空白を取る
            Console.WriteLine(trimmed.Length);          // 文字数
            Console.WriteLine(trimmed.Contains("ペン")); // True（含まれているか）
            Console.WriteLine(trimmed.StartsWith("ゲル")); // True（～で始まるか）
            Console.WriteLine(trimmed.Replace("0.5mm", "0.7mm")); // 置き換え
            Console.WriteLine(trimmed.Substring(0, 5)); // 0文字目から5文字（ゲルインク）

            string csv = "ボールペン,ノート,付箋";
            string[] items = csv.Split(',');            // 区切り文字で分割
            Console.WriteLine(items.Length);            // 3

            string input = "   ";
            Console.WriteLine(string.IsNullOrWhiteSpace(input)); // True（空、または空白だけか）
        }

        // ============================================================
        // 2-8 日付と時刻
        // ============================================================

        /// <summary>（本文のサンプル28）</summary>
        static void Sample28()
        {
            Console.WriteLine("--- ");
            DateTime now = DateTime.Now;     // 今の日時
            DateTime today = DateTime.Today; // 今日の0時0分

            Console.WriteLine(now.ToString("yyyy/MM/dd HH:mm:ss")); // 2026/12/02 10:30:15
            Console.WriteLine(today.ToString("yyyy年M月d日"));       // 2026年12月2日
            Console.WriteLine(now.Year);     // 年だけ取り出す

            DateTime deliveryDate = today.AddDays(7); // 7日後
            Console.WriteLine(deliveryDate.ToString("M/d（ddd）")); // 12/9（水）
        }

        /// <summary>TimeSpan：期間を表す型（本文のサンプル29）</summary>
        static void Sample29()
        {
            Console.WriteLine("--- TimeSpan：期間を表す型");
            DateTime orderDate = new DateTime(2026, 12, 1, 9, 0, 0);    // 2026/12/01 9:00
            DateTime arrivalDate = new DateTime(2026, 12, 8, 15, 30, 0); // 2026/12/08 15:30

            TimeSpan span = arrivalDate - orderDate;  // 日付 - 日付 = 期間
            Console.WriteLine(span.Days);        // 7（「日」の部分だけ）
            Console.WriteLine(span.Hours);       // 6（「時間」の部分だけ）
            Console.WriteLine(span.TotalHours);  // 174.5（期間全体を時間で表した値）

            TimeSpan leadTime = TimeSpan.FromDays(3);   // 3日間
            TimeSpan meeting = TimeSpan.FromMinutes(90); // 90分
            DateTime deadline = orderDate + leadTime;     // 日付 + 期間 = 日付
            Console.WriteLine(deadline.ToString("yyyy/MM/dd HH:mm")); // 2026/12/04 09:00
            Console.WriteLine(meeting.ToString(@"hh\:mm"));           // 01:30
        }

        /// <summary>TimeSpan：期間を表す型（本文のサンプル30）</summary>
        static void Sample30()
        {
            Console.WriteLine("--- TimeSpan：期間を表す型");
            // 例1：為替レートを取得してから24時間たったら、取り直す
            DateTime fetchedAt = new DateTime(2026, 12, 1, 9, 0, 0);
            TimeSpan elapsed = DateTime.Now - fetchedAt;
            if (elapsed > TimeSpan.FromHours(24))
            {
                Console.WriteLine("レートが古いので、取り直します");
            }

            // 例2：ログインのトークンの有効期限（60分）が切れるまでの残り時間
            DateTime loginAt = DateTime.UtcNow;
            DateTime expiresAt = loginAt.AddMinutes(60);
            TimeSpan remaining = expiresAt - DateTime.UtcNow;
            Console.WriteLine($"残り {remaining.TotalMinutes:N0} 分");
        }

        /// <summary>DateTime の Kind：その時刻は「どこの」時刻か（本文のサンプル31）</summary>
        static void Sample31()
        {
            Console.WriteLine("--- DateTime の Kind：その時刻は「どこの」時刻か");
            DateTime local = DateTime.Now;
            DateTime utc = DateTime.UtcNow;
            Console.WriteLine($"{local:HH:mm} {local.Kind}"); // 例：18:30 Local
            Console.WriteLine($"{utc:HH:mm} {utc.Kind}");     // 例：09:30 Utc（日本時間より9時間前）

            // 相互に変換できる
            DateTime toUtc = local.ToUniversalTime();  // 日本時間 → UTC
            DateTime toLocal = utc.ToLocalTime();      // UTC → 日本時間
        }

        /// <summary>なぜ業務で Kind を気にするのか（本文のサンプル32）</summary>
        static void Sample32()
        {
            Console.WriteLine("--- なぜ業務で Kind を気にするのか");
            string fromApi = "2026-05-23T11:27:41.868Z";

            DateTime parsed = DateTime.Parse(fromApi);
            Console.WriteLine($"{parsed:yyyy/MM/dd HH:mm} {parsed.Kind}");
            // 2026/05/23 20:27 Local（UTCとして読み取り、日本時間に直してくれる）

            DateTime parsedUtc = DateTime.Parse(fromApi, null, System.Globalization.DateTimeStyles.RoundtripKind);
            Console.WriteLine($"{parsedUtc:yyyy/MM/dd HH:mm} {parsedUtc.Kind}");
            // 2026/05/23 11:27 Utc（UTCのまま受け取る）
        }

        /// <summary>業務での基本ルール（本文のサンプル33）</summary>
        static void Sample33()
        {
            Console.WriteLine("--- 業務での基本ルール");
            DateTimeOffset nowWithOffset = DateTimeOffset.Now;
            Console.WriteLine(nowWithOffset); // 例：2026/12/02 18:30:00 +09:00（日本時間であることが分かる）
        }

        // ============================================================
        // 2-9 例外処理の入門
        // ============================================================

        /// <summary>例外とは（本文のサンプル34）</summary>
        static void Sample34()
        {
            Console.WriteLine("--- 例外とは");
            // ※「abc」のように数値以外を入力すると、例外でプログラムが止まります（本文で説明している動きです）
            Console.Write("在庫数を入力：");
            string input = Console.ReadLine() ?? "";
            int stock = int.Parse(input);  // 「abc」と入力すると、ここで FormatException が起きて止まる
            Console.WriteLine($"在庫は{stock}個です");
        }

        /// <summary>try-catch で例外を受け止める（本文のサンプル35）</summary>
        static void Sample35()
        {
            Console.WriteLine("--- try-catch で例外を受け止める");
            Console.Write("在庫数を入力：");
            string input = Console.ReadLine() ?? "";
            try
            {
                int stock = int.Parse(input);
                Console.WriteLine($"在庫は{stock}個です");
            }
            catch (FormatException)
            {
                Console.WriteLine("数値を入力してください。");
            }
        }

        /// <summary>入力のチェックには TryParse を使う（本文のサンプル36）</summary>
        static void Sample36()
        {
            Console.WriteLine("--- 入力のチェックには TryParse を使う");
            Console.Write("在庫数を入力：");
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int stock))
            {
                Console.WriteLine($"在庫は{stock}個です");
            }
            else
            {
                Console.WriteLine("数値を入力してください。");
            }
        }

    }
}
