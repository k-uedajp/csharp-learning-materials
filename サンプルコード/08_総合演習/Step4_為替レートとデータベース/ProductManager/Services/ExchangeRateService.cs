using System.Net.Http;
using ProductManager.Data;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>
    /// 為替レートを、データベースに保存した値（キャッシュ）とAPIを組み合わせて取得する。
    /// ・今日すでに取得していれば、データベースの値を使う（APIを何度も呼ばない）
    /// ・まだなら、APIから取得してデータベースに保存する
    /// ・APIで取得できなかったときは、前回保存した値を「古い値」として使う
    /// </summary>
    public class ExchangeRateService
    {
        private readonly IExchangeRateApi _api;
        private readonly AppDatabase _database;

        public ExchangeRateService(IExchangeRateApi api, AppDatabase database)
        {
            _api = api;
            _database = database;
        }

        /// <summary>ドル円のレートを取得する。一度も取得できていないときは、例外がそのまま伝わる。</summary>
        public async Task<RateResult> GetUsdJpyAsync()
        {
            RateResult? cached = _database.GetLatestRate("USD", "JPY");

            // 今日取得した値があれば、それを使う（FetchedAt は UTC で保存しているので、日本時間に直して比べる）
            if (cached is not null && cached.FetchedAt.ToLocalTime().Date == DateTime.Today)
            {
                return cached;
            }

            try
            {
                ExchangeRate rate = await _api.GetRateAsync("USD", "JPY");
                DateTime now = DateTime.UtcNow;
                _database.SaveRate(rate, now);
                return new RateResult(rate, now, false);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                if (cached is null)
                {
                    // 一度も取得できていないので、受け止めた例外をそのまま呼び出し元に伝え直す
                    throw;
                }
                // 前回保存した値を、「古い値」として返す
                return new RateResult(cached.Rate, cached.FetchedAt, true);
            }
        }
    }
}
