namespace Chapter02Answers
{
    // 第2部 演習問題の解答例
    // 実行すると番号を聞かれるので、動かしたい演習の番号を入力してください。
    internal class Program
    {
        static void Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第2部 演習の解答例 =====");
                Console.WriteLine("1：小計と税込金額");
                Console.WriteLine("2：在庫の状態");
                Console.WriteLine("3：価格の集計");
                Console.WriteLine("4：円換算メソッド");
                Console.WriteLine("5：納期の案内");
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

        // ------------------------------------------------------------
        // 演習1：小計と税込金額
        // ------------------------------------------------------------
        static void Exercise1()
        {
            const decimal TaxRate = 0.10m;

            string title = "A4 コピー用紙 500枚";
            decimal unitPrice = 480m;
            int quantity = 5;

            decimal subtotal = unitPrice * quantity;
            decimal total = Math.Floor(subtotal * (1 + TaxRate)); // 1円未満は切り捨て

            Console.WriteLine($"商品名：{title}");
            Console.WriteLine($"小計：{subtotal:N0}円");
            Console.WriteLine($"税込：{total:N0}円");
        }

        // ------------------------------------------------------------
        // 演習2：在庫の状態
        // ------------------------------------------------------------
        static void Exercise2()
        {
            Console.Write("在庫数を入力してください：");
            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int stock))
            {
                Console.WriteLine("数値を入力してください。");
                return;
            }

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
            // ※ マイナスの値が入力された場合の扱いも考えてみましょう。
        }

        // ------------------------------------------------------------
        // 演習3：価格の集計
        // ------------------------------------------------------------
        static void Exercise3()
        {
            List<decimal> prices = new List<decimal> { 1.20m, 4.50m, 3.80m, 2.40m, 6.90m };

            decimal total = 0m;
            decimal max = prices[0];
            decimal min = prices[0];
            foreach (decimal price in prices)
            {
                total += price;
                if (price > max)
                {
                    max = price;
                }
                if (price < min)
                {
                    min = price;
                }
            }
            decimal average = total / prices.Count; // total が decimal なので、小数まで計算される

            Console.WriteLine($"合計：{total:N2}");
            Console.WriteLine($"平均：{average:N2}");
            Console.WriteLine($"最大：{max:N2}");
            Console.WriteLine($"最小：{min:N2}");
        }

        // ------------------------------------------------------------
        // 演習4：円換算メソッド
        // ------------------------------------------------------------
        static void Exercise4()
        {
            Console.Write("ドルの価格を入力してください：");
            string priceInput = Console.ReadLine() ?? "";
            Console.Write("為替レート（1ドルが何円か）を入力してください：");
            string rateInput = Console.ReadLine() ?? "";

            if (!decimal.TryParse(priceInput, out decimal priceUsd) || priceUsd <= 0)
            {
                Console.WriteLine("価格は0より大きい数値で入力してください。");
                return;
            }
            if (!decimal.TryParse(rateInput, out decimal usdJpy) || usdJpy <= 0)
            {
                Console.WriteLine("為替レートは0より大きい数値で入力してください。");
                return;
            }

            decimal yen = ConvertToYen(priceUsd, usdJpy);
            Console.WriteLine($"{priceUsd:N2}ドル は {yen:N0}円 です");
        }

        static decimal ConvertToYen(decimal priceUsd, decimal usdJpy)
        {
            return Math.Round(priceUsd * usdJpy, 0, MidpointRounding.AwayFromZero);
        }

        // ------------------------------------------------------------
        // 演習5：納期の案内
        // ------------------------------------------------------------
        static void Exercise5()
        {
            Console.Write("何日後に届きますか：");
            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int days) || days < 0)
            {
                Console.WriteLine("0以上の整数を入力してください。");
                return;
            }

            DateTime arrival = DateTime.Today.AddDays(days);
            Console.WriteLine(arrival.ToString("M/d（ddd）") + "にお届け予定です");

            if (arrival.DayOfWeek == DayOfWeek.Saturday || arrival.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine("※週末のため、受け取りに注意してください");
            }
        }
    }
}
