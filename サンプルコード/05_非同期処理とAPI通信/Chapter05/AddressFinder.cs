using System.Net.Http.Json;
using System.Text.Json;

namespace Chapter05
{
    // ---------- 5-9 同期と非同期の境界 ----------

    /// <summary>郵便番号から住所を探す（既にあるプログラムで決まっていて、変えられないとする）</summary>
    internal interface IAddressFinder
    {
        string? FindAddress(string zipCode);
    }

    /// <summary>zipcloud を使って住所を探す</summary>
    internal class ZipCloudAddressFinder : IAddressFinder
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public ZipCloudAddressFinder(HttpClient http, JsonSerializerOptions options)
        {
            _http = http;
            _options = options;
        }

        public string? FindAddress(string zipCode)
        {
            string url = $"https://zipcloud.ibsnet.co.jp/api/search?zipcode={zipCode}";

            // これまでどおり await で待とうとすると、次の行はビルドエラーになる
            // （「'await' 演算子は、非同期メソッド内でのみ使用できます」というエラー）。
            // エラーを消すには FindAddress に async を付け、戻り値を Task<string?> に変える必要があるが、
            // そうするとインターフェースの string? FindAddress(string zipCode) と合わなくなり、別のエラーになる
            // ZipCloudResponse? response = await _http.GetFromJsonAsync<ZipCloudResponse>(url, _options);

            // ここが同期と非同期の境界。通信が終わるまで、この行で止まって待つ
            ZipCloudResponse? response = _http.GetFromJsonAsync<ZipCloudResponse>(url, _options).GetAwaiter().GetResult();

            if (response is null || response.Results is null || response.Results.Count == 0)
            {
                return null;
            }
            ZipCloudAddress address = response.Results[0];
            return address.Address1 + address.Address2 + address.Address3;
        }
    }
}
