using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace ProductManager
{
    /// <summary>アプリ本体。起動すると、App.xaml の StartupUri に書いたログイン画面が開く。</summary>
    public partial class App : Application
    {
        /// <summary>アプリが起動したときに呼ばれる（Application クラスのメソッドを override している）</summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // データベースのテーブルを用意する
            AppSession.Initialize();
        }
    }
}
