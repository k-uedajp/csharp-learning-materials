using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Chapter06
{
    /// <summary>商品のデータベースを読み書きする</summary>
    internal class ProductDatabase
    {
        private readonly string _connectionString;

        /// <summary>データベースのファイル名を指定して作る</summary>
        public ProductDatabase(string filePath)
        {
            _connectionString = "Data Source=" + filePath;
        }

        /// <summary>接続を作って開く</summary>
        private SqliteConnection Open()
        {
            SqliteConnection connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>テーブルがなければ作る</summary>
        public void Initialize()
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Products (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title    TEXT    NOT NULL,
                    Category TEXT    NOT NULL,
                    Price    TEXT    NOT NULL,
                    Stock    INTEGER NOT NULL,
                    Note     TEXT
                );
                CREATE TABLE IF NOT EXISTS StockHistories (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    Quantity  INTEGER NOT NULL,
                    ChangedAt TEXT    NOT NULL
                );
                """;
            command.ExecuteNonQuery();
        }

        /// <summary>すべての商品を ID の順に取得する</summary>
        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Category, Price, Stock, Note FROM Products ORDER BY Id";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(ReadProduct(reader));
            }
            return products;
        }

        /// <summary>データリーダーの今の行を、Product に詰め替える</summary>
        private static Product ReadProduct(SqliteDataReader reader)
        {
            // Note は NULL のことがあるので、先に調べてから取り出す
            string? note = null;
            if (!reader.IsDBNull(5))
            {
                note = reader.GetString(5);
            }

            return new Product(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetDecimal(3),
                reader.GetInt32(4),
                note);
        }

        /// <summary>ID を指定して商品を1件取得する。見つからなければ null。</summary>
        public Product? FindById(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Title, Category, Price, Stock, Note FROM Products WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return ReadProduct(reader);
        }

        /// <summary>商品を追加し、振られた ID を返す</summary>
        public int Add(string title, string category, decimal price, int stock, string? note)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Products (Title, Category, Price, Stock, Note)
                VALUES ($title, $category, $price, $stock, $note);
                SELECT last_insert_rowid();
                """;
            command.Parameters.AddWithValue("$title", title);
            command.Parameters.AddWithValue("$category", category);
            command.Parameters.AddWithValue("$price", price);
            command.Parameters.AddWithValue("$stock", stock);

            // null は、そのままでは渡せないので、DBNull.Value（データベースの NULL）を渡す
            if (note is null)
            {
                command.Parameters.AddWithValue("$note", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("$note", note);
            }

            return Convert.ToInt32(command.ExecuteScalar());
        }

        /// <summary>在庫数を更新する。商品が見つかって更新できたら true。</summary>
        public bool UpdateStock(int id, int stock)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Products SET Stock = $stock WHERE Id = $id";
            command.Parameters.AddWithValue("$stock", stock);
            command.Parameters.AddWithValue("$id", id);
            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>商品を削除する。商品が見つかって削除できたら true。</summary>
        public bool Delete(int id)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Products WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// 複数の商品をまとめて出荷する（在庫を減らし、履歴を追加する）。
        /// 1つでも出荷できない商品があれば、すべて取り消して例外を起こす。
        /// </summary>
        /// <param name="items">キーが商品ID、値が出荷する数量</param>
        public void Ship(Dictionary<int, int> items)
        {
            using var connection = Open();
            using var transaction = connection.BeginTransaction();

            // 保存する日時の文字列は、パソコンの地域の設定に左右されない書式（InvariantCulture）で作る
            string now = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);

            foreach (var item in items)
            {
                // 1. 在庫を減らす（在庫が足りるときだけ）
                using var update = connection.CreateCommand();
                update.Transaction = transaction;
                update.CommandText = "UPDATE Products SET Stock = Stock - $quantity WHERE Id = $id AND Stock >= $quantity";
                update.Parameters.AddWithValue("$quantity", item.Value);
                update.Parameters.AddWithValue("$id", item.Key);

                if (update.ExecuteNonQuery() == 0)
                {
                    // 更新された行がない ＝ 商品がないか、在庫が足りない
                    // Commit しないまま例外でメソッドを抜けると、ここまでの変更はすべて取り消される
                    throw new InvalidOperationException($"ID {item.Key} の商品がないか、在庫が足りません。");
                }

                // 2. 履歴を追加する（出荷はマイナスの数量で記録する）
                using var insert = connection.CreateCommand();
                insert.Transaction = transaction;
                insert.CommandText = "INSERT INTO StockHistories (ProductId, Quantity, ChangedAt) VALUES ($productId, $quantity, $changedAt)";
                insert.Parameters.AddWithValue("$productId", item.Key);
                insert.Parameters.AddWithValue("$quantity", -item.Value);
                insert.Parameters.AddWithValue("$changedAt", now);
                insert.ExecuteNonQuery();
            }

            // すべて成功したので、変更を確定する
            transaction.Commit();
        }

        /// <summary>在庫の履歴を新しい順に取得する</summary>
        public List<StockHistory> GetHistories()
        {
            List<StockHistory> histories = new List<StockHistory>();

            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, ProductId, Quantity, ChangedAt FROM StockHistories ORDER BY Id DESC";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                // 保存した UTC の文字列を、UTC の DateTime として読み取る（2-8）
                DateTime changedAt = DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
                histories.Add(new StockHistory(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), changedAt));
            }
            return histories;
        }
    }
}
