using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows;
using ProductManager.Models;

namespace ProductManager.Views
{
    /// <summary>メイン画面（商品の一覧）</summary>
    public partial class MainWindow : Window
    {
        private const int PageSize = 20;

        // 画面に表示する内容。画面の {Binding …} は、ここのプロパティを見る（7-4、7-5）
        private readonly MainState _state = new MainState();

        // 一覧に表示している商品（7-5）
        private readonly ObservableCollection<Product> _rows = new ObservableCollection<Product>();

        private int _skip;
        private int _total;

        public MainWindow()
        {
            InitializeComponent();

            DataContext = _state;
            ProductGrid.ItemsSource = _rows;

            _state.UserText = $"ログイン中：{AppSession.CurrentUserName}";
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
            else
            {
                _state.StatusMessage = $"想定外のエラーが発生しました。{ex.Message}";
            }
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
                _rows.Add(product);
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

        /// <summary>「前へ」「次へ」を押せるかどうかを決める</summary>
        private void UpdatePagingButtons()
        {
            PrevButton.IsEnabled = _skip > 0;
            NextButton.IsEnabled = _skip + PageSize < _total;
        }
    }
}
