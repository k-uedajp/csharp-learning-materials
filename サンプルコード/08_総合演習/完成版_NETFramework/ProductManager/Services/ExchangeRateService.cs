using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ProductManager.Data;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>
    /// 為替レートを、データベースに保存した値（キャッシュ）とAPIを組み合わせて取得する。
    /// ・今日すでに取得していれば、データベースの値を使う（APIを何度も呼ばない）
    /// ・まだなら、APIから取得してデータベースに保存する
    /// ・APIで取得できなかったときは、前回保存した値を「古い値」として使う
    /// ・オフライン代替モードでは、データベースを使わず、サンプルの値をそのまま返す
    /// </summary>
    public class ExchangeRateService
    {
        private readonly IExchangeRateApi _api;
        private readonly AppDatabase _database;
        private readonly bool _useDatabase;

        // useDatabase：データベースに保存した値を使うか（オフライン代替モードでは false）
        public ExchangeRateService(IExchangeRateApi api, AppDatabase database, bool useDatabase)
        {
            _api = api;
            _database = database;
            _useDatabase = useDatabase;
        }

        /// <summary>ドル円のレートを取得する。一度も取得できていないときは、例外がそのまま伝わる。</summary>
        public async Task<RateResult> GetUsdJpyAsync()
        {
            // オフライン代替モードでは、データベースを読み書きしない。
            // サンプルの値を「今日取得した値」として保存すると、同じ日に通常のモードで起動し直したときも
            // サンプルの値が使われてしまうため。
            if (!_useDatabase)
            {
                ExchangeRate sample = await _api.GetRateAsync("USD", "JPY");
                return new RateResult(sample, DateTime.UtcNow, false);
            }

            RateResult cached = _database.GetLatestRate("USD", "JPY");

            // 今日取得した値があれば、それを使う（FetchedAt は UTC で保存しているので、日本時間に直して比べる）
            if (cached != null && cached.FetchedAt.ToLocalTime().Date == DateTime.Today)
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
