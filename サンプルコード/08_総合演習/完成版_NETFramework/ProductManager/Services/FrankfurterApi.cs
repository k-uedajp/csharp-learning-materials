using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using ProductManager.Models;

namespace ProductManager.Services
{
    /// <summary>Frankfurter（https://frankfurter.dev）を使う為替レートAPIの実装。</summary>
    public class FrankfurterApi : IExchangeRateApi
    {
        private const string BaseUrl = "https://api.frankfurter.dev/";

        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public async Task<ExchangeRate> GetRateAsync(string baseCurrency, string quoteCurrency)
        {
            // 例：GET v2/rate/usd/jpy → {"date":"2026-12-01","base":"USD","quote":"JPY","rate":155.12}
            string url = BaseUrl + "v2/rate/" + baseCurrency.ToLower() + "/" + quoteCurrency.ToLower();

            ExchangeRate rate = await Http.GetFromJsonAsync<ExchangeRate>(url, JsonOptions);
            if (rate is null)
            {
                throw new InvalidOperationException("為替レートを読み取れませんでした。");
            }
            return rate;
        }
    }
}
