using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;

namespace Chapter07Answers
{
    /// <summary>【演習4】郵便番号から住所を検索する画面</summary>
    public partial class AddressWindow : Window
    {
        // HttpClient はアプリ全体で1つを作って使い回す（5-3）
        private static readonly HttpClient Http = new HttpClient();
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public AddressWindow()
        {
            InitializeComponent();
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string zipCode = ZipBox.Text.Trim();

            // 7桁の数字でなければ、通信せずにメッセージを出す
            if (!IsZipCode(zipCode))
            {
                ResultText.Text = "郵便番号は、ハイフンなしの7桁の数字で入力してください。";
                return;
            }

            // 検索中は、検索ボタンを押せないようにする
            SearchButton.IsEnabled = false;
            ResultText.Text = "検索中…";
            try
            {
                string url = $"https://zipcloud.ibsnet.co.jp/api/search?zipcode={zipCode}";
                ZipCloudResponse? response = await Http.GetFromJsonAsync<ZipCloudResponse>(url, JsonOptions);

                if (response is null || response.Results is null || response.Results.Count == 0)
                {
                    ResultText.Text = "住所が見つかりませんでした。";
                    return;
                }

                ZipCloudAddress address = response.Results[0];
                ResultText.Text = address.Address1 + address.Address2 + address.Address3;
            }
            catch (HttpRequestException)
            {
                ResultText.Text = "通信エラーが発生しました。インターネットの接続を確認してください。";
            }
            catch (TaskCanceledException)
            {
                ResultText.Text = "通信がタイムアウトしました。時間をおいて、もう一度お試しください。";
            }
            catch (Exception ex)
            {
                // async void のイベントハンドラーなので、想定外の例外もここで受け止める（5-8、7-7）
                ResultText.Text = $"想定外のエラーが発生しました。（{ex.Message}）";
            }
            finally
            {
                SearchButton.IsEnabled = true;
            }
        }

        /// <summary>7桁の数字かどうか調べる</summary>
        private static bool IsZipCode(string text)
        {
            if (text.Length != 7)
            {
                return false;
            }
            foreach (char c in text)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }
}
