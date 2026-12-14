using System.Windows;

namespace Chapter07Answers
{
    /// <summary>5-9「同期と非同期の境界」を、画面のアプリで確かめる（7-7）</summary>
    public partial class AsyncReviewWindow : Window
    {
        private int _count;

        public AsyncReviewWindow()
        {
            InitializeComponent();
        }

        /// <summary>3秒かかる非同期の処理（通信の代わり）</summary>
        private async Task<string> GetMessageAsync()
        {
            await Task.Delay(3000);
            return $"3秒かかる処理が終わりました（{DateTime.Now:HH:mm:ss}）";
        }

        // ① 正しい書き方：イベント処理を async にして await で待つ。待っている間も画面は動く
        private async void AwaitButton_Click(object sender, RoutedEventArgs e)
        {
            ResultText.Text = "① 待っています…（「押した回数を数える」を押してみましょう）";
            string message = await GetMessageAsync();
            ResultText.Text = "① " + message;
        }

        // ② 固まる例：デッドロックはしないが、待っている3秒間は画面が固まる
        private void TaskRunButton_Click(object sender, RoutedEventArgs e)
        {
            ResultText.Text = "② 待っています…";   // 画面が固まるので、この表示は見えない
            string message = Task.Run(() => GetMessageAsync()).GetAwaiter().GetResult();
            ResultText.Text = "② " + message;
        }

        // ③ デッドロックする例：二度と動かなくなる。Visual Studio の「デバッグの停止」で止める
        private void DeadlockButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show(
                "アプリが固まって二度と動かなくなります。Visual Studio の「デバッグの停止」（Shift + F5）で止めてください。実行しますか？",
                "確認",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            string message = GetMessageAsync().GetAwaiter().GetResult();
            ResultText.Text = "③ " + message;   // ここには決して来ない
        }

        private void CountButton_Click(object sender, RoutedEventArgs e)
        {
            _count++;
            CountText.Text = $"{_count}回";
        }
    }
}
