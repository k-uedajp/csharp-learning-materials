using System.ComponentModel;

namespace Chapter07Answers
{
    /// <summary>
    /// メイン画面に表示する内容。
    /// プロパティの値が変わったら、PropertyChanged イベントで画面に知らせる。
    /// </summary>
    public class MainState : INotifyPropertyChanged
    {
        /// <summary>プロパティの値が変わったことを知らせるイベント（画面がこれを受け取る）</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>「この名前のプロパティが変わった」と画面に知らせる</summary>
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _statusMessage = "";

        /// <summary>画面の下に表示するメッセージ</summary>
        public string StatusMessage
        {
            get { return _statusMessage; }
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        private bool _isBusy;

        /// <summary>通信中かどうか。true の間は「読み込み中」を表示する。</summary>
        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged(nameof(IsBusy));
                // IsNotBusy は IsBusy から計算しているので、一緒に知らせる
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }

        /// <summary>通信中でないかどうか。true の間だけ操作できるようにする。</summary>
        public bool IsNotBusy
        {
            get { return !_isBusy; }
        }

        private string _summaryText = "";

        /// <summary>【演習1】表示している商品の件数と在庫の合計</summary>
        public string SummaryText
        {
            get { return _summaryText; }
            set
            {
                _summaryText = value;
                OnPropertyChanged(nameof(SummaryText));
            }
        }

        private string _pageText = "";

        /// <summary>【演習5】APIの何件目を表示しているか</summary>
        public string PageText
        {
            get { return _pageText; }
            set
            {
                _pageText = value;
                OnPropertyChanged(nameof(PageText));
            }
        }
    }
}
