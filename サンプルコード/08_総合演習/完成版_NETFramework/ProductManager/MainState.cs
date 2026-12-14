using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace ProductManager
{
    /// <summary>
    /// メイン画面に表示する内容。画面の TextBlock などとバインディングでつながっている（7-4、7-5）。
    /// プロパティの値が変わったら、PropertyChanged イベントで画面に知らせる。
    /// </summary>
    public class MainState : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }

        /// <summary>通信中でないかどうか。true の間だけ操作できるようにする。</summary>
        public bool IsNotBusy
        {
            get { return !_isBusy; }
        }

        private string _userText = "";

        /// <summary>ログイン中のユーザーの表示</summary>
        public string UserText
        {
            get { return _userText; }
            set
            {
                _userText = value;
                OnPropertyChanged(nameof(UserText));
            }
        }

        private string _rateText = "";

        /// <summary>為替レートの表示</summary>
        public string RateText
        {
            get { return _rateText; }
            set
            {
                _rateText = value;
                OnPropertyChanged(nameof(RateText));
            }
        }

        private string _pageText = "";

        /// <summary>「1～20件目 ／ 全194件」のような表示</summary>
        public string PageText
        {
            get { return _pageText; }
            set
            {
                _pageText = value;
                OnPropertyChanged(nameof(PageText));
            }
        }

        private string _statusMessage = "";

        /// <summary>エラーなどのメッセージ</summary>
        public string StatusMessage
        {
            get { return _statusMessage; }
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }
    }
}
