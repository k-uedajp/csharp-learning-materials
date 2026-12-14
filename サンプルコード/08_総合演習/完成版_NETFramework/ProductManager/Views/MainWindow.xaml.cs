using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.Sqlite;
using ProductManager.Models;

namespace ProductManager.Views
{
    /// <summary>メイン画面（商品の一覧）</summary>
    public partial class MainWindow : Window
    {
        private const int PageSize = 20;

        // 画面に表示する内容。画面の {Binding …} は、ここのプロパティを見る（7-4、7-5）
        private readonly MainState _state = new MainState();

        // 一覧に表示している行（7-5）
        private readonly ObservableCollection<ProductRow> _rows = new ObservableCollection<ProductRow>();

        private int _skip;
        private int _total;

        // ドル円のレート（取得できていないときは 0）
        private decimal _usdJpy;

        public MainWindow()
        {
            InitializeComponent();

            DataContext = _state;
            ProductGrid.ItemsSource = _rows;

            string mode = "";
            if (AppSession.IsOffline)
            {
                mode = "（オフライン代替モード）";
            }
            _state.UserText = $"ログイン中：{AppSession.CurrentUserName}{mode}";
        }

        // ============================================================
        // 画面のイベント
        // ============================================================

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _state.IsBusy = true;
            _state.StatusMessage = "";
            try
            {
                await LoadRateAsync();
                await LoadCategoriesAsync();
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                _state.IsBusy = false;
                UpdatePagingButtons();
            }
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            _skip = 0;
            await ReloadProductsAsync();
        }

        private async void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            KeywordBox.Text = "";
            CategoryBox.SelectedIndex = 0;
            _skip = 0;
            await ReloadProductsAsync();
        }

        private async void PrevButton_Click(object sender, RoutedEventArgs e)
        {
            _skip = _skip - PageSize;
            if (_skip < 0)
            {
                _skip = 0;
            }
            await ReloadProductsAsync();
        }

        private async void NextButton_Click(object sender, RoutedEventArgs e)
        {
            _skip = _skip + PageSize;
            await ReloadProductsAsync();
        }

        private void ProductGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenEditWindow();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow();
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HistoryWindow window = new HistoryWindow(AppSession.Database.GetHistories()) { Owner = this };
                window.ShowDialog();
            }
            catch (SqliteException ex)
            {
                _state.StatusMessage = $"変更履歴を読み込めませんでした。{ex.Message}";
            }
        }

        // ============================================================
        // 処理の本体
        // ============================================================

        /// <summary>「読み込み中」を表示しながら、商品一覧を読み込み直す</summary>
        private async Task ReloadProductsAsync()
        {
            _state.IsBusy = true;
            _state.StatusMessage = "";
            try
            {
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                _state.IsBusy = false;
                UpdatePagingButtons();
            }
        }

        /// <summary>例外の種類に合わせて、画面にメッセージを表示する（5-8 の「最後の砦」）</summary>
        private void ShowError(Exception ex)
        {
            if (ex is HttpRequestException)
            {
                _state.StatusMessage = $"通信エラーが発生しました。{ex.Message}";
            }
            else if (ex is TaskCanceledException)
            {
                _state.StatusMessage = "通信がタイムアウトしました。時間をおいて、もう一度お試しください。";
            }
            else if (ex is SqliteException)
            {
                _state.StatusMessage = $"データベースのエラーが発生しました。{ex.Message}";
            }
            else
            {
                _state.StatusMessage = $"想定外のエラーが発生しました。{ex.Message}";
            }
        }

        /// <summary>為替レートを読み込む。取得できなくても商品一覧は表示したいので、ここでエラーを受け止める。</summary>
        private async Task LoadRateAsync()
        {
            RateResult result;
            try
            {
                result = await AppSession.RateService.GetUsdJpyAsync();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                _usdJpy = 0;
                _state.RateText = "為替レートを取得できませんでした（円の価格は表示しません）";
                return;
            }

            _usdJpy = result.Rate.Rate;
            string text = $"1ドル ＝ {_usdJpy:N2}円（{result.Rate.Date} のレート）";
            if (result.IsStale)
            {
                text += "　※最新のレートを取得できなかったため、前回の値を表示しています";
            }
            _state.RateText = text;
        }

        /// <summary>カテゴリの選択肢を読み込む</summary>
        private async Task LoadCategoriesAsync()
        {
            List<Category> categories = await AppSession.ProductApi.GetCategoriesAsync();
            categories.Insert(0, new Category("", "すべて"));
            CategoryBox.ItemsSource = categories;
            CategoryBox.SelectedIndex = 0;
        }

        /// <summary>今の検索条件とページで、商品一覧を読み込む</summary>
        private async Task LoadProductsAsync()
        {
            string categorySlug = "";
            if (CategoryBox.SelectedItem is Category category)
            {
                categorySlug = category.Slug;
            }
            ProductQuery query = new ProductQuery(_skip, PageSize, KeywordBox.Text.Trim(), categorySlug);

            ProductPage page = await AppSession.ProductApi.GetProductsAsync(query);

            _rows.Clear();
            foreach (Product product in page.Products)
            {
                _rows.Add(ToRow(product));
            }

            _total = page.Total;
            if (_total == 0)
            {
                _state.PageText = "該当する商品はありません";
            }
            else
            {
                int last = _skip + page.Products.Count;
                _state.PageText = $"{_skip + 1}～{last}件目 ／ 全{_total}件";
            }
        }

        /// <summary>選んでいる商品の編集画面を開き、保存されたら一覧の行を入れ替える</summary>
        private void OpenEditWindow()
        {
            if (ProductGrid.SelectedItem is ProductRow row)
            {
                ProductEditWindow window = new ProductEditWindow(row.Product, _usdJpy) { Owner = this };
                if (window.ShowDialog() == true)
                {
                    int index = _rows.IndexOf(row);
                    _rows[index] = ToRow(window.Result);
                    ProductGrid.SelectedIndex = index;
                    _state.StatusMessage = $"「{window.Result.Title}」を保存しました。";
                }
            }
            else
            {
                MessageBox.Show("編集する商品を一覧から選んでください。", "商品管理クライアント");
            }
        }

        /// <summary>商品を、一覧の1行（円に換算した価格つき）にする</summary>
        private ProductRow ToRow(Product product)
        {
            // レートが取れていないときは、円の価格を空欄（null）にする
            decimal? priceJpy = null;
            if (_usdJpy > 0)
            {
                priceJpy = Math.Round(product.Price * _usdJpy, 0, MidpointRounding.AwayFromZero);
            }
            return new ProductRow(product, priceJpy);
        }

        /// <summary>「前へ」「次へ」を押せるかどうかを決める</summary>
        private void UpdatePagingButtons()
        {
            PrevButton.IsEnabled = _skip > 0;
            NextButton.IsEnabled = _skip + PageSize < _total;
        }
    }
}
