using System.IO;
using ProductManager.Data;
using ProductManager.Services;

namespace ProductManager
{
    /// <summary>
    /// アプリ全体で共有するもの（APIの窓口、データベース、ログイン中のユーザー）をまとめて持つクラス。
    /// static クラスなので、どの画面からでも AppSession.ProductApi のように使える。
    /// </summary>
    public static class AppSession
    {
        /// <summary>アプリのデータベース（AppContext.BaseDirectory は、実行ファイル（.exe）があるフォルダ）</summary>
        public static AppDatabase Database { get; } = new AppDatabase(Path.Combine(AppContext.BaseDirectory, "productmanager.db"));

        /// <summary>商品APIの窓口</summary>
        public static IProductApi ProductApi { get; private set; } = new DummyJsonApi();

        /// <summary>為替レートの取得（キャッシュとAPIの組み合わせ）</summary>
        public static ExchangeRateService RateService { get; private set; } = new ExchangeRateService(new FrankfurterApi(), Database);

        /// <summary>ログイン中のユーザー名（変更履歴に記録する）</summary>
        public static string CurrentUserName { get; set; } = "";

        /// <summary>アプリの起動時に1回呼ぶ。データベースのテーブルを用意する。</summary>
        public static void Initialize()
        {
            Database.Initialize();
        }
    }
}
