using System.Net.Http;
using System.Windows;
using ProductManager.Models;
using ProductManager.Services;

namespace ProductManager.Views
{
    /// <summary>メイン画面（Step1：商品APIの動作確認として、最初の20件を表示する）</summary>
    public partial class MainWindow : Window
    {
        private readonly IProductApi _api = new DummyJsonApi();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MessageText.Text = "読み込んでいます…";
            try
            {
                ProductQuery query = new ProductQuery(0, 20, "", "");
                ProductPage page = await _api.GetProductsAsync(query);
                ProductGrid.ItemsSource = page.Products;
                MessageText.Text = $"全{page.Total}件のうち、{page.Products.Count}件を表示しています。";
            }
            catch (HttpRequestException ex)
            {
                MessageText.Text = $"通信エラーが発生しました。{ex.Message}";
            }
            catch (TaskCanceledException)
            {
                MessageText.Text = "通信がタイムアウトしました。時間をおいて、もう一度お試しください。";
            }
            catch (Exception ex)
            {
                // async void のイベントハンドラーなので、想定外の例外もここで受け止める（7-7）
                MessageText.Text = $"想定外のエラーが発生しました。{ex.Message}";
            }
        }
    }
}
