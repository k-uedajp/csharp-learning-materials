using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using ProductManager.Models;

namespace ProductManager.Views
{
    /// <summary>ログイン画面</summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UserNameBox.Text.Trim();
            string password = PasswordInput.Password;
            if (username == "" || password == "")
            {
                MessageText.Text = "ユーザー名とパスワードを入力してください。";
                return;
            }

            // チェックの状態に合わせて、本物のAPIかオフライン用かを切り替える
            AppSession.UseOfflineData(OfflineCheck.IsChecked == true);

            LoginButton.IsEnabled = false;
            MessageText.Text = "ログインしています…";
            try
            {
                LoginResponse login = await AppSession.ProductApi.LoginAsync(username, password);
                if (login is null)
                {
                    MessageText.Text = "ユーザー名またはパスワードが違います。";
                    return;
                }

                // 受け取ったトークンを使って、ログイン中のユーザーを取得する
                UserInfo user = await AppSession.ProductApi.GetCurrentUserAsync();
                AppSession.CurrentUserName = $"{user.FirstName} {user.LastName}（{user.Username}）";

                // メイン画面を開き、アプリのメインの画面をメイン画面に切り替えてから、ログイン画面を閉じる
                MainWindow main = new MainWindow();
                Application.Current.MainWindow = main;
                main.Show();
                Close();
            }
            catch (HttpRequestException ex)
            {
                MessageText.Text = $"通信エラーが発生しました。{ex.Message}\nネットにつながらない場合は、オフライン代替モードを使ってください。";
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
            finally
            {
                LoginButton.IsEnabled = true;
            }
        }
    }
}
