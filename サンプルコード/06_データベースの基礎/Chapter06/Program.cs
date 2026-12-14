using Microsoft.Data.Sqlite;

namespace Chapter06
{
    // 第6部を教材どおりに進めたときの完成形
    // 本文のサンプルを1つずつメソッドにまとめ、節を選んで実行できるようにしています。
    internal class Program
    {
        // データベースの接続文字列（shop.db というファイルを使う）
        private const string ConnectionString = "Data Source=shop.db";

        static void Main(string[] args)
        {
            // 最初に、テーブルとサンプルのデータを用意しておく
            PrepareDatabase();

            // 0 が入力されるまで、メニューを繰り返し表示する（0 のときは return で Main を終わる）
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== 第6部 本文のサンプル =====");
                Console.WriteLine("1：6-2 C#からSQLiteにつなぐ（すべての商品を表示）");
                Console.WriteLine("2：6-3 パラメータ化クエリとSQLインジェクション");
                Console.WriteLine("3：6-4 データベースの処理をクラスにまとめる");
                Console.WriteLine("4：6-5 トランザクション");
                Console.WriteLine("9：データベースを最初の状態に戻す");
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
                            Console.WriteLine($"商品は {CountProducts()} 件です。");
                            ShowAllProducts();
                            break;
                        case "2":
                            Console.WriteLine("--- 悪い例：普通の入力 ---");
                            SearchUnsafe("外付けSSD 1TB");
                            Console.WriteLine("--- 悪い例：' OR '1'='1 と入力された ---");
                            SearchUnsafe("' OR '1'='1");
                            Console.WriteLine("--- 良い例：普通の入力 ---");
                            SearchSafe("外付けSSD 1TB");
                            Console.WriteLine("--- 良い例：' OR '1'='1 と入力された ---");
                            SearchSafe("' OR '1'='1");
                            Console.WriteLine("--- 部分一致：「ペン」を含む ---");
                            SearchByKeyword("ペン");
                            break;
                        case "3":
                            ProductDatabaseSample();
                            break;
                        case "4":
                            TransactionSample();
                            break;
                        case "9":
                            ResetDatabase();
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

        // ============================================================
        // 6-2 C#からSQLiteにつなぐ
        // ============================================================

        /// <summary>Products テーブルがなければ作る</summary>
        static void CreateTable()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Products (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title    TEXT    NOT NULL,
                    Category TEXT    NOT NULL,
                    Price    TEXT    NOT NULL,
                    Stock    INTEGER NOT NULL,
                    Note     TEXT
                )
                """;
            command.ExecuteNonQuery();
        }

        /// <summary>サンプルの商品を追加する</summary>
        static void InsertSampleProducts()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Products (Title, Category, Price, Stock, Note) VALUES
                    ('ゲルインクボールペン 0.5mm 黒', 'stationery', '1.20', 240, NULL),
                    ('リングノート B5 罫線', 'stationery', '2.40', 95, NULL),
                    ('蛍光ペン 6色セット', 'stationery', '5.60', 0, '来週入荷予定'),
                    ('オフィスチェア メッシュ', 'office-furniture', '189.00', 12, NULL),
                    ('昇降デスク 幅120cm', 'office-furniture', '459.00', 5, '組み立て式'),
                    ('ワイヤレスマウス 静音', 'pc-accessories', '24.99', 64, NULL),
                    ('外付けSSD 1TB', 'pc-accessories', '109.00', 3, NULL),
                    ('ドリップコーヒー 50袋', 'drinks', '21.00', 0, NULL)
                """;
            int count = command.ExecuteNonQuery();
            Console.WriteLine($"{count}件の商品を追加しました。");
        }

        /// <summary>Products テーブルの行数を数える</summary>
        static int CountProducts()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Products";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        /// <summary>テーブルを用意し、空のときだけサンプルを追加する</summary>
        static void PrepareDatabase()
        {
            CreateTable();
            if (CountProducts() == 0)
            {
                InsertSampleProducts();
            }
        }

        /// <summary>すべての商品を表示する</summary>
        static void ShowAllProducts()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Category, Price, Stock FROM Products ORDER BY Id";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string title = reader.GetString(1);
                string category = reader.GetString(2);
                decimal price = reader.GetDecimal(3);
                int stock = reader.GetInt32(4);
                Console.WriteLine($"{id}：{title}（{category}）{price:N2}ドル 在庫{stock}");
            }
        }

        /// <summary>テーブルを削除して、最初の状態に戻す</summary>
        static void ResetDatabase()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = """
                    DROP TABLE IF EXISTS StockHistories;
                    DROP TABLE IF EXISTS Products;
                    """;
                command.ExecuteNonQuery();
            } // ここで接続が閉じられる

            PrepareDatabase();
            Console.WriteLine("データベースを最初の状態に戻しました。");
        }

        // ============================================================
        // 6-3 パラメータ化クエリとSQLインジェクション
        // ============================================================

        /// <summary>【悪い例】商品名で検索する。入力をそのまま SQL につなげている</summary>
        static void SearchUnsafe(string title)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Stock FROM Products WHERE Title = '" + title + "'";
            Console.WriteLine($"実行するSQL：{command.CommandText}");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"  {reader.GetInt32(0)}：{reader.GetString(1)} 在庫{reader.GetInt32(2)}");
            }
        }

        /// <summary>【良い例】商品名で検索する。値はパラメータで渡す</summary>
        static void SearchSafe(string title)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Stock FROM Products WHERE Title = $title";
            command.Parameters.AddWithValue("$title", title);

            using var reader = command.ExecuteReader();
            int count = 0;
            while (reader.Read())
            {
                Console.WriteLine($"  {reader.GetInt32(0)}：{reader.GetString(1)} 在庫{reader.GetInt32(2)}");
                count++;
            }
            Console.WriteLine($"  {count}件見つかりました。");
        }

        /// <summary>商品名の一部で検索する</summary>
        static void SearchByKeyword(string keyword)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Stock FROM Products WHERE Title LIKE $pattern ORDER BY Id";
            // % は SQL の中ではなく、パラメータの値の方に付ける
            command.Parameters.AddWithValue("$pattern", "%" + keyword + "%");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"  {reader.GetInt32(0)}：{reader.GetString(1)} 在庫{reader.GetInt32(2)}");
            }
        }

        // ============================================================
        // 6-4 データベースの処理をクラスにまとめる
        // ============================================================

        /// <summary>ProductDatabase を使って、追加・取得・更新・削除をする</summary>
        static void ProductDatabaseSample()
        {
            ProductDatabase db = new ProductDatabase("shop.db");
            db.Initialize();

            // 追加
            int newId = db.Add("付せん 75mm 10冊", "stationery", 5.40m, 30, "新商品");
            Console.WriteLine($"追加しました：ID {newId}");

            // 1件取得
            Product? added = db.FindById(newId);
            Console.WriteLine($"取得：{added}");

            // 更新
            bool updated = db.UpdateStock(newId, 25);
            Console.WriteLine($"在庫を更新：{updated} → {db.FindById(newId)?.Stock}");

            // 削除
            bool deleted = db.Delete(newId);
            Console.WriteLine($"削除：{deleted}");
            Console.WriteLine($"削除した後に取得：{db.FindById(newId)?.Title ?? "見つかりません"}");

            // 存在しない ID
            Console.WriteLine($"存在しない ID を削除：{db.Delete(99999)}");

            // すべての商品
            Console.WriteLine("--- すべての商品 ---");
            foreach (Product product in db.GetAll())
            {
                Console.WriteLine($"{product.Id}：{product.Title} {product.Price:N2}ドル 在庫{product.Stock} 備考：{product.Note ?? "なし"}");
            }
        }

        // ============================================================
        // 6-5 トランザクション
        // ============================================================

        /// <summary>トランザクションを使った出荷を試す</summary>
        static void TransactionSample()
        {
            ProductDatabase db = new ProductDatabase("shop.db");
            db.Initialize();

            ShowStocks(db, "出荷前");

            // 1回目：どちらも在庫が足りるので成功する
            try
            {
                db.Ship(new Dictionary<int, int> { { 1, 10 }, { 6, 4 } });
                Console.WriteLine("1回目の出荷：成功しました。");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"1回目の出荷：失敗しました。{ex.Message}");
            }
            ShowStocks(db, "1回目の後");

            // 2回目：ID 3 の在庫は 0 なので失敗する。先に処理した ID 1 の出荷も取り消される
            try
            {
                db.Ship(new Dictionary<int, int> { { 1, 10 }, { 3, 5 } });
                Console.WriteLine("2回目の出荷：成功しました。");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"2回目の出荷：失敗しました。{ex.Message}");
            }
            ShowStocks(db, "2回目の後");

            Console.WriteLine("--- 在庫の履歴（新しい順に5件）---");
            foreach (StockHistory history in db.GetHistories().Take(5))
            {
                // 表示するときだけ日本時間にする
                Console.WriteLine($"{history.ChangedAt.ToLocalTime():yyyy/MM/dd HH:mm:ss} ID {history.ProductId}：{history.Quantity}");
            }
        }

        /// <summary>ID 1・3・6 の在庫を表示する</summary>
        static void ShowStocks(ProductDatabase db, string label)
        {
            Console.WriteLine($"[{label}] ID 1：{db.FindById(1)?.Stock}　ID 3：{db.FindById(3)?.Stock}　ID 6：{db.FindById(6)?.Stock}");
        }
    }
}
