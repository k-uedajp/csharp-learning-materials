using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using ProductManager.Models;

namespace ProductManager.Data
{
    /// <summary>
    /// アプリのSQLiteデータベース（第6部）。
    /// ・為替レートのキャッシュ（ExchangeRates テーブル）
    /// ・商品の変更履歴（ChangeHistories テーブル）
    /// を保存する。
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
            // using var と """ は使えないので、using ( ) { } と @"…" で書く
            using (SqliteConnection connection = Open())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS ExchangeRates (
                        Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                        Base      TEXT NOT NULL,
                        Quote     TEXT NOT NULL,
                        Rate      TEXT NOT NULL,
                        RateDate  TEXT NOT NULL,
                        FetchedAt TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS ChangeHistories (
                        Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductId    INTEGER NOT NULL,
                        ProductTitle TEXT    NOT NULL,
                        FieldName    TEXT    NOT NULL,
                        OldValue     TEXT    NOT NULL,
                        NewValue     TEXT    NOT NULL,
                        ChangedAt    TEXT    NOT NULL,
                        ChangedBy    TEXT    NOT NULL
                    );";
                command.ExecuteNonQuery();
            }
        }

        /// <summary>指定した通貨の組み合わせで、最後に保存したレートを取得する。なければ null。</summary>
        public RateResult GetLatestRate(string baseCurrency, string quoteCurrency)
        {
            using (SqliteConnection connection = Open())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT Base, Quote, Rate, RateDate, FetchedAt
                    FROM ExchangeRates
                    WHERE Base = $base AND Quote = $quote
                    ORDER BY Id DESC
                    LIMIT 1";
                command.Parameters.AddWithValue("$base", baseCurrency);
                command.Parameters.AddWithValue("$quote", quoteCurrency);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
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
            }
        }

        /// <summary>取得したレートを保存する（fetchedAt は UTC）</summary>
        public void SaveRate(ExchangeRate rate, DateTime fetchedAt)
        {
            using (SqliteConnection connection = Open())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = @"
                    INSERT INTO ExchangeRates (Base, Quote, Rate, RateDate, FetchedAt)
                    VALUES ($base, $quote, $rate, $rateDate, $fetchedAt)";
                command.Parameters.AddWithValue("$base", rate.Base);
                command.Parameters.AddWithValue("$quote", rate.Quote);
                // 保存する文字列は、パソコンの地域の設定に左右されない書式で作る（6-5）
                command.Parameters.AddWithValue("$rate", rate.Rate.ToString(CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("$rateDate", rate.Date);
                command.Parameters.AddWithValue("$fetchedAt", fetchedAt.ToString("O", CultureInfo.InvariantCulture));
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 変更履歴をまとめて保存する。
        /// 価格と在庫を同時に変えたときは2件になるので、トランザクションで「全部保存」か「何も保存しない」にする（6-5）。
        /// </summary>
        public void AddHistories(List<ChangeHistory> histories)
        {
            using (SqliteConnection connection = Open())
            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                foreach (ChangeHistory history in histories)
                {
                    using (SqliteCommand command = connection.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = @"
                            INSERT INTO ChangeHistories
                                (ProductId, ProductTitle, FieldName, OldValue, NewValue, ChangedAt, ChangedBy)
                            VALUES
                                ($productId, $productTitle, $fieldName, $oldValue, $newValue, $changedAt, $changedBy)";
                        command.Parameters.AddWithValue("$productId", history.ProductId);
                        command.Parameters.AddWithValue("$productTitle", history.ProductTitle);
                        command.Parameters.AddWithValue("$fieldName", history.FieldName);
                        command.Parameters.AddWithValue("$oldValue", history.OldValue);
                        command.Parameters.AddWithValue("$newValue", history.NewValue);
                        command.Parameters.AddWithValue("$changedAt", history.ChangedAt.ToString("O", CultureInfo.InvariantCulture));
                        command.Parameters.AddWithValue("$changedBy", history.ChangedBy);
                        command.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
        }

        /// <summary>変更履歴を新しい順に取得する</summary>
        public List<ChangeHistory> GetHistories()
        {
            List<ChangeHistory> histories = new List<ChangeHistory>();

            using (SqliteConnection connection = Open())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT Id, ProductId, ProductTitle, FieldName, OldValue, NewValue, ChangedAt, ChangedBy
                    FROM ChangeHistories
                    ORDER BY Id DESC";

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // UTC で保存した日時を、表示用に日本時間に直す（2-8）
                        DateTime changedAt = DateTime.Parse(reader.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime();
                        histories.Add(new ChangeHistory(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetString(5),
                            changedAt,
                            reader.GetString(7)));
                    }
                }
            }
            return histories;
        }
    }
}
