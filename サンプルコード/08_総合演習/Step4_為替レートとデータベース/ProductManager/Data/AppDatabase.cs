using System.Globalization;
using Microsoft.Data.Sqlite;
using ProductManager.Models;

namespace ProductManager.Data
{
    /// <summary>
    /// アプリのSQLiteデータベース（第6部）。
    /// 為替レートのキャッシュ（ExchangeRates テーブル）を保存する。
    /// </summary>
    public class AppDatabase
    {
        private readonly string _connectionString;

        public AppDatabase(string filePath)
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

        /// <summary>テーブルがなければ作る。アプリの起動時に1回呼ぶ。</summary>
        public void Initialize()
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS ExchangeRates (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    Base      TEXT NOT NULL,
                    Quote     TEXT NOT NULL,
                    Rate      TEXT NOT NULL,
                    RateDate  TEXT NOT NULL,
                    FetchedAt TEXT NOT NULL
                );
                """;
            command.ExecuteNonQuery();
        }

        /// <summary>指定した通貨の組み合わせで、最後に保存したレートを取得する。なければ null。</summary>
        public RateResult? GetLatestRate(string baseCurrency, string quoteCurrency)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT Base, Quote, Rate, RateDate, FetchedAt
                FROM ExchangeRates
                WHERE Base = $base AND Quote = $quote
                ORDER BY Id DESC
                LIMIT 1
                """;
            command.Parameters.AddWithValue("$base", baseCurrency);
            command.Parameters.AddWithValue("$quote", quoteCurrency);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            ExchangeRate rate = new ExchangeRate(
                reader.GetString(3),
                reader.GetString(0),
                reader.GetString(1),
                decimal.Parse(reader.GetString(2), CultureInfo.InvariantCulture));
            DateTime fetchedAt = DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            return new RateResult(rate, fetchedAt, false);
        }

        /// <summary>取得したレートを保存する（fetchedAt は UTC）</summary>
        public void SaveRate(ExchangeRate rate, DateTime fetchedAt)
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO ExchangeRates (Base, Quote, Rate, RateDate, FetchedAt)
                VALUES ($base, $quote, $rate, $rateDate, $fetchedAt)
                """;
            command.Parameters.AddWithValue("$base", rate.Base);
            command.Parameters.AddWithValue("$quote", rate.Quote);
            // 保存する文字列は、パソコンの地域の設定に左右されない書式で作る（6-5）
            command.Parameters.AddWithValue("$rate", rate.Rate.ToString(CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$rateDate", rate.Date);
            command.Parameters.AddWithValue("$fetchedAt", fetchedAt.ToString("O", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }
    }
}
