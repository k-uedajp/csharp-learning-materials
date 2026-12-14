namespace Chapter03Answers
{
    // 第3部 演習問題の解答例
    // 実行すると番号を聞かれるので、動かしたい演習の番号を入力してください。
    internal class Program
    {
        static void Main(string[] args)
        {
            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第3部 演習の解答例 =====");
                Console.WriteLine("1：商品クラスを作る");
                Console.WriteLine("2：入荷と出荷");
                Console.WriteLine("3：表示を整える");
                Console.WriteLine("4：値引きのルールを追加する");
                Console.WriteLine("5：在庫一覧クラス");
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

        // 演習1：商品クラスを作る
        static void Exercise1()
        {
            Product pen = new Product(1, "ボールペン", 1.20m, 240);
            Product note = new Product(2, "リングノート B5", 2.40m, 95);
            Console.WriteLine($"{pen.Title}：{pen.Price:N2}ドル");
            Console.WriteLine($"{note.Title}：{note.Price:N2}ドル");

            // マイナスの価格を入れようとすると、例外が起きることを確かめる
            try
            {
                pen.Price = -1m;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"エラー：{ex.Message}");
            }
        }

        // 演習2：入荷と出荷
        static void Exercise2()
        {
            Product pen = new Product(1, "ボールペン", 1.20m, 10);
            Console.WriteLine($"最初の在庫：{pen.Stock}");

            pen.AddStock(5);
            Console.WriteLine($"5個入荷：{pen.Stock}");

            if (!pen.RemoveStock(20))
            {
                Console.WriteLine("20個出荷：在庫が足りません");
            }
            Console.WriteLine($"在庫：{pen.Stock}");

            pen.RemoveStock(12);
            Console.WriteLine($"12個出荷：{pen.Stock}");
        }

        // 演習3：表示を整える
        static void Exercise3()
        {
            Console.WriteLine(new Product(1, "ボールペン", 1.20m, 240));
            Console.WriteLine(new Product(2, "蛍光ペン 6色セット", 5.60m, 0));
        }

        // 演習4：値引きのルールを追加する
        static void Exercise4()
        {
            ShowTotals("値引きなし", new NoDiscount());
            ShowTotals("全品10%引き", new PercentDiscount(0.10m));
            ShowTotals("10個以上で5%引き", new BulkDiscount());
        }

        /// <summary>単価1.20ドルで、5個と10個のときの合計を表示する</summary>
        static void ShowTotals(string label, IDiscountPolicy policy)
        {
            decimal total5 = policy.Apply(1.20m, 5);
            decimal total10 = policy.Apply(1.20m, 10);
            Console.WriteLine($"{label}：5個 {total5:N2}ドル ／ 10個 {total10:N2}ドル");
        }

        // 演習5：在庫一覧クラス
        static void Exercise5()
        {
            Inventory inventory = new Inventory();
            inventory.Add(new Product(1, "ボールペン", 1.20m, 240));
            inventory.Add(new Product(2, "リングノート B5", 2.40m, 95));
            inventory.Add(new Product(3, "オフィスチェア", 189.00m, 12));

            Console.WriteLine($"在庫金額の合計：{inventory.GetTotalValue():N2}ドル");

            ShowFindResult(inventory, 2);
            ShowFindResult(inventory, 99);
        }

        static void ShowFindResult(Inventory inventory, int id)
        {
            Product? found = inventory.FindById(id);
            if (found is null)
            {
                Console.WriteLine($"ID {id}：見つかりません");
                return;
            }
            Console.WriteLine($"ID {id}：{found}");
        }
    }
}
