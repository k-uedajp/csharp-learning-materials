using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;
using ProductManager.Models;

namespace ProductManager.Views
{
    /// <summary>商品の詳細・編集画面</summary>
    public partial class ProductEditWindow : Window
    {
        private readonly Product _original;
        private readonly decimal _usdJpy;

        /// <summary>保存した後の商品（保存しなかったときは、元の商品のまま）</summary>
        public Product Result { get; private set; }

        /// <summary>編集する商品と、ドル円のレート（取得できていないときは 0）を受け取る</summary>
        public ProductEditWindow(Product product, decimal usdJpy)
        {
            InitializeComponent();
            _original = product;
            _usdJpy = usdJpy;
            Result = product;

            TitleText.Text = product.Title;
            SubText.Text = $"ID：{product.Id}　カテゴリ：{product.Category}　ブランド：{product.Brand ?? "（なし）"}";
            DescriptionText.Text = product.Description;
            PriceBox.Text = product.Price.ToString();
            StockBox.Text = product.Stock.ToString();
        }

        /// <summary>価格の入力欄の文字が変わるたびに、円に換算した金額を表示する</summary>
        private void PriceBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_usdJpy > 0 && decimal.TryParse(PriceBox.Text, out decimal price))
            {
                decimal priceJpy = Math.Round(price * _usdJpy, 0, MidpointRounding.AwayFromZero);
                PriceJpyText.Text = $"約 {priceJpy:N0} 円";
            }
            else
            {
                PriceJpyText.Text = "";
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. 入力をチェックする
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                MessageText.Text = "価格は0以上の数値で入力してください（例：19.99）。";
                return;
            }
            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            {
                MessageText.Text = "在庫は0以上の整数で入力してください。";
                return;
            }
            if (price == _original.Price && stock == _original.Stock)
            {
                MessageText.Text = "変更された項目がありません。";
                return;
            }

            SaveButton.IsEnabled = false;
            MessageText.Text = "保存しています…";
            try
            {
                // 2. APIで更新する
                Product updated = await AppSession.ProductApi.UpdateProductAsync(_original.Id, new ProductUpdate(price, stock));

                // 3. 変更した項目だけを、変更履歴としてデータベースに保存する
                List<ChangeHistory> histories = new List<ChangeHistory>();
                DateTime now = DateTime.UtcNow;
                if (price != _original.Price)
                {
                    histories.Add(new ChangeHistory(0, _original.Id, _original.Title, "価格（ドル）",
                        _original.Price.ToString(CultureInfo.InvariantCulture), price.ToString(CultureInfo.InvariantCulture),
                        now, AppSession.CurrentUserName));
                }
                if (stock != _original.Stock)
                {
                    histories.Add(new ChangeHistory(0, _original.Id, _original.Title, "在庫",
                        _original.Stock.ToString(), stock.ToString(),
                        now, AppSession.CurrentUserName));
                }
                AppSession.Database.AddHistories(histories);

                Result = updated;
                DialogResult = true;   // 画面が閉じ、ShowDialog() が true を返す
            }
            catch (HttpRequestException ex)
            {
                MessageText.Text = $"保存できませんでした（通信エラー）。{ex.Message}";
            }
            catch (TaskCanceledException)
            {
                MessageText.Text = "保存できませんでした（タイムアウト）。もう一度お試しください。";
            }
            catch (SqliteException ex)
            {
                MessageText.Text = $"商品は更新されましたが、変更履歴を保存できませんでした。{ex.Message}";
            }
            catch (Exception ex)
            {
                MessageText.Text = $"想定外のエラーが発生しました。{ex.Message}";
            }
            finally
            {
                SaveButton.IsEnabled = true;
            }
        }
    }
}
