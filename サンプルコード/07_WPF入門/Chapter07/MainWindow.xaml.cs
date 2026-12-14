using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace Chapter07
{
    /// <summary>商品ビューアのメイン画面</summary>
    public partial class MainWindow : Window
    {
        // HttpClient はアプリ全体で1つを作って使い回す（5-3）
        private static readonly HttpClient Http = new HttpClient();
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        // 画面に表示する内容。画面の {Binding …} は、ここのプロパティを見る（7-4、7-5）
        private readonly MainState _state = new MainState();

        // すべての商品（検索の元になるデータ）
        private List<Product> _allProducts = CreateSampleProducts();

        // 一覧に表示している商品。中身が変わると、一覧も自動で変わる（7-5）
        private readonly ObservableCollection<Product> _shownProducts = new ObservableCollection<Product>();

        public MainWindow()
        {
            InitializeComponent();

            DataContext = _state;
            ProductGrid.ItemsSource = _shownProducts;

            UpdateCategories();
            ShowProducts();
        }

        /// <summary>最初に表示するサンプルの商品</summary>
        private static List<Product> CreateSampleProducts()
        {
            return new List<Product>
            {
                new Product(1, "ゲルインクボールペン 0.5mm 黒", "stationery", 1.20m, 240),
                new Product(2, "リングノート B5 罫線", "stationery", 2.40m, 95),
                new Product(3, "蛍光ペン 6色セット", "stationery", 5.60m, 0),
                new Product(4, "オフィスチェア メッシュ", "office-furniture", 189.00m, 12),
                new Product(5, "昇降デスク 幅120cm", "office-furniture", 459.00m, 5),
                new Product(6, "ワイヤレスマウス 静音", "pc-accessories", 24.99m, 64),
                new Product(7, "外付けSSD 1TB", "pc-accessories", 109.00m, 3),
                new Product(8, "ドリップコーヒー 50袋", "drinks", 21.00m, 0),
            };
        }

        // ============================================================
        // 7-3 イベント処理：検索
        // ============================================================

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ShowProducts();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            KeywordBox.Text = "";
            CategoryBox.SelectedIndex = 0;
            ShowProducts();
        }

        /// <summary>カテゴリの選択肢を、今の商品から作り直す</summary>
        private void UpdateCategories()
        {
            // Distinct() は、重複を取り除くLINQのメソッド
            List<string> categories = _allProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
            categories.Insert(0, "すべて");

            CategoryBox.ItemsSource = categories;
            CategoryBox.SelectedIndex = 0;
        }

        /// <summary>検索条件に合う商品を、一覧に表示する</summary>
        private void ShowProducts()
        {
            string keyword = KeywordBox.Text.Trim();
            List<Product> result = _allProducts;

            if (keyword != "")
            {
                result = result.Where(p => p.Title.Contains(keyword)).ToList();
            }

            // 0番目は「すべて」なので、1番目以降が選ばれているときだけ絞り込む
            if (CategoryBox.SelectedIndex > 0)
            {
                string category = (string)CategoryBox.SelectedItem;
                result = result.Where(p => p.Category == category).ToList();
            }

            // ObservableCollection の中身を入れ替えると、一覧の表示も変わる
            _shownProducts.Clear();
            foreach (Product product in result)
            {
                _shownProducts.Add(product);
            }

            _state.StatusMessage = $"{_shownProducts.Count}件の商品を表示しています。";
        }

        // ============================================================
        // 7-6 詳細画面を開く・削除する
        // ============================================================

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow();
        }

        private void ProductGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenEditWindow();
        }

        /// <summary>選んでいる商品の詳細画面を開き、保存されたら一覧に反映する</summary>
        private void OpenEditWindow()
        {
            // SelectedItem は object 型なので、Product として取り出せるか調べる
            if (ProductGrid.SelectedItem is Product selected)
            {
                ProductEditWindow window = new ProductEditWindow(selected) { Owner = this };

                // ShowDialog() は、詳細画面が閉じるまでここで待つ。「保存」で閉じたときは true
                if (window.ShowDialog() == true)
                {
                    ReplaceProduct(selected, window.Result);
                    _state.StatusMessage = $"「{window.Result.Title}」を保存しました。";
                }
            }
            else
            {
                _state.StatusMessage = "商品を一覧から選んでください。";
            }
        }

        /// <summary>商品を、新しい内容に入れ替える</summary>
        private void ReplaceProduct(Product oldProduct, Product newProduct)
        {
            // IndexOf は、リストの何番目にあるかを返す（見つからなければ -1）
            int index = _allProducts.IndexOf(oldProduct);
            if (index >= 0)
            {
                _allProducts[index] = newProduct;
            }

            int shownIndex = _shownProducts.IndexOf(oldProduct);
            if (shownIndex >= 0)
            {
                _shownProducts[shownIndex] = newProduct;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductGrid.SelectedItem is Product selected)
            {
                MessageBoxResult answer = MessageBox.Show(
                    $"「{selected.Title}」を削除しますか？",
                    "確認",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (answer == MessageBoxResult.Yes)
                {
                    _allProducts.Remove(selected);
                    _shownProducts.Remove(selected);
                    _state.StatusMessage = $"「{selected.Title}」を削除しました。";
                }
            }
            else
            {
                _state.StatusMessage = "商品を一覧から選んでください。";
            }
        }

        // ============================================================
        // 7-7 非同期処理と画面
        // ============================================================

        private async void LoadApiButton_Click(object sender, RoutedEventArgs e)
        {
            // 「読み込み中」を表示して、操作できないようにする
            _state.IsBusy = true;
            try
            {
                // delay=2000 で、わざと2秒かかるようにしている（読み込み中の表示を確かめるため）
                ProductPage? page = await Http.GetFromJsonAsync<ProductPage>(
                    "https://dummyjson.com/products?limit=30&delay=2000", JsonOptions);

                if (page is null)
                {
                    _state.StatusMessage = "商品を読み込めませんでした。";
                    return;
                }

                _allProducts = page.Products;
                KeywordBox.Text = "";
                UpdateCategories();
                ShowProducts();
                _state.StatusMessage = $"DummyJSONから{page.Products.Count}件の商品を読み込みました。";
            }
            catch (HttpRequestException ex)
            {
                _state.StatusMessage = $"通信エラーが発生しました。インターネットの接続を確認してください。（{ex.Message}）";
            }
            catch (TaskCanceledException)
            {
                _state.StatusMessage = "通信がタイムアウトしました。時間をおいて、もう一度お試しください。";
            }
            catch (Exception ex)
            {
                // async void のメソッドで例外が外に出ると、アプリが終了してしまうので、最後に受け止める（5-8）
                _state.StatusMessage = $"想定外のエラーが発生しました。（{ex.Message}）";
            }
            finally
            {
                // 成功しても失敗しても、必ず「読み込み中」を消す
                _state.IsBusy = false;
            }
        }

        private void AsyncReviewButton_Click(object sender, RoutedEventArgs e)
        {
            AsyncReviewWindow window = new AsyncReviewWindow { Owner = this };
            window.Show();
        }
    }
}
