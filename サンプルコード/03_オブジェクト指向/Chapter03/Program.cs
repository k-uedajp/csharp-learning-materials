namespace Chapter03
{
    // 第3部を教材どおりに進めたときの完成形
    // クラスは、本文の最後の形（Product は 3-3 と 3-5 で完成した形）になっています。
    // Main では、完成形のクラスで動く本文のサンプルを、節を選んで実行できるようにしています。
    // ※ 3-1 と 3-2 の前半のサンプルは、作りかけの Product（フィールドだけのもの、引数なしで new できるもの）を
    //    使っているため、ここには入っていません。3-2 の価格チェックの例だけは、完成形の Product で動かしています。
    internal class Program
    {
        static void Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第3部 本文のサンプル =====");
                Console.WriteLine("1：3-2 プロパティとコンストラクタ");
                Console.WriteLine("2：3-3 カプセル化とアクセス修飾子");
                Console.WriteLine("3：3-4 static メンバー");
                Console.WriteLine("4：3-5 継承と override");
                Console.WriteLine("5：3-6 インターフェース");
                Console.WriteLine("6：3-7 値型と参照型、null");
                Console.WriteLine("7：3-7 null で止まる例（NullReferenceException が起きます）");
                Console.WriteLine("8：3-8 良いコードとSOLID原則");
                Console.WriteLine("0：終了");
                Console.Write("番号を入力してください：");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        SampleConstructor();
                        SamplePriceCheck();
                        SampleInitializer();
                        break;
                    case "2":
                        SampleEncapsulation();
                        break;
                    case "3":
                        SampleStatic();
                        break;
                    case "4":
                        SampleInheritance();
                        SampleToString();
                        break;
                    case "5":
                        ShowTotal(new NoDiscount());             // 合計：12.00ドル
                        ShowTotal(new PercentDiscount(0.10m));   // 合計：10.80ドル
                        break;
                    case "6":
                        SampleValueAndReference();
                        SampleNullSafe();
                        SampleNullableValue();
                        SampleRecord();
                        break;
                    case "7":
                        SampleNullError();
                        break;
                    case "8":
                        Ship(new Product(1, "ボールペン", 1.20m, 10), 3);
                        Ship(new Product(2, "リングノート B5", 2.40m, 1), 3);
                        Ship(null, 3);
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
        // 3-2 プロパティとコンストラクタ
        // ============================================================

        static void SampleConstructor()
        {
            Product pen = new Product(1, "ボールペン", 1.20m, 240);
            Console.WriteLine($"{pen.Title}：{pen.Price}ドル");
        }

        static void SamplePriceCheck()
        {
            Product pen = new Product(1, "ボールペン", 1.20m, 240);
            try
            {
                pen.Price = -1m;  // マイナスの価格を入れようとする
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // ex.Message には、throw するときに渡したメッセージが入っている
                Console.WriteLine($"エラー：{ex.Message}");
            }
        }

        static void SampleInitializer()
        {
            var condition = new SearchCondition();
            Console.WriteLine(condition.Limit); // 「20」が出力

            var condition2 = new SearchCondition { Keyword = "ペン", Limit = 10 };
            Console.WriteLine($"{condition2.Keyword} {condition2.Limit}");
        }

        // ============================================================
        // 3-3 カプセル化とアクセス修飾子
        // ============================================================

        static void SampleEncapsulation()
        {
            Product pen = new Product(1, "ボールペン", 1.20m, 10);
            pen.AddStock(5);                       // 15
            bool ok = pen.RemoveStock(20);         // 在庫が足りないので false、在庫は15のまま
            // pen.Stock = -5;                     // private set なので、エラーになって書けない
            Console.WriteLine($"出荷できたか：{ok}、在庫：{pen.Stock}");
        }

        // ============================================================
        // 3-4 static メンバー
        // ============================================================

        static void SampleStatic()
        {
            decimal yen = PriceCalculator.ConvertToYen(1.20m, 159.74m); // new せずに使える
            Console.WriteLine($"{yen}円");
        }

        // ============================================================
        // 3-5 継承と override
        // ============================================================

        static void SampleInheritance()
        {
            List<Product> items = new List<Product>
            {
                new Product(1, "ボールペン", 1.20m, 240),
                new LargeProduct(2, "昇降デスク", 459m, 5, 30m),
            };

            foreach (Product item in items)
            {
                // 同じ GetShippingFee() でも、実際のクラスによって中身が変わる
                Console.WriteLine($"{item.Title}：送料 {item.GetShippingFee()}ドル");
            }
        }

        static void SampleToString()
        {
            Product pen = new Product(1, "ボールペン", 1.20m, 240);
            Console.WriteLine(pen); // 【ID:1】ボールペン 1.20ドル（在庫 240）
        }

        // ============================================================
        // 3-6 インターフェース
        // ============================================================

        static void ShowTotal(IDiscountPolicy policy)
        {
            decimal total = policy.Apply(1.20m, 10);
            Console.WriteLine($"合計：{total:N2}ドル");
        }

        // ============================================================
        // 3-7 値型と参照型、null
        // ============================================================

        static void SampleValueAndReference()
        {
            // 値型：コピーなので、b を変えても a は変わらない
            int a = 10;
            int b = a;
            b = 20;
            Console.WriteLine(a); // 10

            // 参照型：同じものを指しているので、p2 を変えると p1 も変わる
            Product p1 = new Product(1, "ボールペン", 1.20m, 240);
            Product p2 = p1;
            p2.Price = 1.50m;
            Console.WriteLine(p1.Price); // 1.50
        }

        /// <summary>本文の「null で止まる例」。実行すると NullReferenceException で止まる。</summary>
        static void SampleNullError()
        {
            List<Product> products = CreateProducts();

            Product? found = FindProduct(products, 999); // ID 999 の商品はないので null が返る
            Console.WriteLine(found.Title);              // found が null なので、ここで止まる
        }

        static void SampleNullSafe()
        {
            List<Product> products = CreateProducts();
            Product? found = FindProduct(products, 999);

            // 1. null かどうかを調べてから使う
            if (found is null)
            {
                Console.WriteLine("商品が見つかりません");
            }
            else
            {
                Console.WriteLine(found.Title);
            }

            // 2. ?. を使う：found が null なら、全体が null になる（エラーにならない）
            string? title = found?.Title;

            // 3. ?? を使う：左が null なら、右の値を使う
            string display = found?.Title ?? "（見つかりません）";
            Console.WriteLine(display);
        }

        static void SampleNullableValue()
        {
            decimal? discountRate = null; // 割引率が「まだ決まっていない」
            Console.WriteLine(discountRate ?? 0m);
        }

        static void SampleRecord()
        {
            var a = new Product(1, "ボールペン", 1.20m, 240);
            var b = new Product(1, "ボールペン", 1.20m, 240);
            Console.WriteLine(a == b); // False（中身は同じでも、別々に作ったもの）

            var r1 = new ExchangeRate("USD", "JPY", 159.74m);
            var r2 = new ExchangeRate("USD", "JPY", 159.74m);
            Console.WriteLine(r1 == r2); // True（中身が同じ）
            Console.WriteLine(r1);       // ExchangeRate { Base = USD, Quote = JPY, Rate = 159.74 }
        }

        static List<Product> CreateProducts()
        {
            return new List<Product>
            {
                new Product(1, "ボールペン", 1.20m, 240),
                new Product(2, "リングノート B5", 2.40m, 95),
            };
        }

        /// <summary>IDで商品を探す。見つからなければ null を返す。</summary>
        static Product? FindProduct(List<Product> products, int id)
        {
            foreach (Product product in products)
            {
                if (product.Id == id)
                {
                    return product;  // 見つかったら、その商品を返して終わる
                }
            }
            return null;  // 最後まで見つからなかった
        }

        // ============================================================
        // 3-8 良いコードとSOLID原則
        // ============================================================

        // 良い例：おかしな場合を先に片付けてから、本題を書く
        static void Ship(Product? product, int quantity)
        {
            if (product is null || quantity <= 0)
            {
                return;
            }
            if (!product.RemoveStock(quantity))
            {
                Console.WriteLine("在庫が足りません");
                return;
            }
            Console.WriteLine("出荷しました");
        }
    }
}
