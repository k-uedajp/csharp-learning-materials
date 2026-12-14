using System.ComponentModel;

namespace Chapter07
{
    /// <summary>
    /// メイン画面に表示する内容（7-5）。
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

        /// <summary>通信中かどうか（7-7）。true の間は「読み込み中」を表示する。</summary>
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

        /// <summary>通信中でないかどうか（7-7）。true の間だけ操作できるようにする。</summary>
        public bool IsNotBusy
        {
            get { return !_isBusy; }
        }
    }
}
