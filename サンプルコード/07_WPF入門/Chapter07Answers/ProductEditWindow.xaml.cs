using System.Windows;

namespace Chapter07Answers
{
    /// <summary>商品の詳細・編集画面（演習3で、追加にも使えるようにした）</summary>
    public partial class ProductEditWindow : Window
    {
        // 【演習3】追加のときは元の商品がないので、ID だけを持っておく
        private readonly int _id;

        /// <summary>保存した後の商品（保存しなかったときは、元の商品のまま）</summary>
        public Product Result { get; private set; }

        /// <summary>編集する商品を受け取って、画面を作る</summary>
        public ProductEditWindow(Product product)
        {
            InitializeComponent();

            _id = product.Id;
            Result = product;

            // 受け取った商品の内容を、画面の部品に入れる
            IdText.Text = product.Id.ToString();
            TitleBox.Text = product.Title;
            CategoryBox.Text = product.Category;
            PriceBox.Text = product.Price.ToString();
            StockBox.Text = product.Stock.ToString();
        }

        /// <summary>【演習3】新しい商品を追加するための画面を作る</summary>
        public ProductEditWindow(int newId)
        {
            InitializeComponent();

            Title = "商品の追加";   // ウィンドウのタイトル
            _id = newId;
            Result = new Product(newId, "", "", 0, 0);

            // 入力欄は空のまま。ID だけ表示する
            IdText.Text = newId.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleBox.Text.Trim();
            string category = CategoryBox.Text.Trim();

            // 入力をチェックし、誤りがあれば画面に表示して、閉じずに戻る
            if (title == "" || category == "")
            {
                ErrorText.Text = "商品名とカテゴリを入力してください。";
                return;
            }
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                ErrorText.Text = "価格は0以上の数値で入力してください。";
                return;
            }
            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                ErrorText.Text = "在庫は0以上の整数で入力してください。";
                return;
            }

            // レコード型は中身を変えられないので、新しい Product を作る
            Result = new Product(_id, title, category, price, stock);

            // DialogResult に true を入れると画面が閉じ、ShowDialog() が true を返す
            DialogResult = true;
        }
    }
}
