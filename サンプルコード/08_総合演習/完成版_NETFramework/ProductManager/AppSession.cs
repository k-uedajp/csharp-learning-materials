using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
        // AppContext.BaseDirectory は、実行ファイル（.exe）があるフォルダ
        private static readonly string SampleDataFolder = Path.Combine(AppContext.BaseDirectory, "SampleData");

        /// <summary>アプリのデータベース</summary>
        public static AppDatabase Database { get; } = new AppDatabase(Path.Combine(AppContext.BaseDirectory, "productmanager.db"));

        /// <summary>商品APIの窓口（本物のAPIか、オフライン用か）</summary>
        public static IProductApi ProductApi { get; private set; } = new DummyJsonApi();

        /// <summary>為替レートの取得（キャッシュとAPIの組み合わせ）</summary>
        public static ExchangeRateService RateService { get; private set; } = new ExchangeRateService(new FrankfurterApi(), Database, true);

        /// <summary>オフライン代替モードかどうか</summary>
        public static bool IsOffline { get; private set; }

        /// <summary>ログイン中のユーザー名（変更履歴に記録する）</summary>
        public static string CurrentUserName { get; set; } = "";

        /// <summary>アプリの起動時に1回呼ぶ。データベースのテーブルを用意する。</summary>
        public static void Initialize()
        {
            Database.Initialize();
        }

        /// <summary>本物のAPIを使うか、SampleData フォルダのJSONを使うかを切り替える</summary>
        public static void UseOfflineData(bool offline)
        {
            IsOffline = offline;
            if (offline)
            {
                ProductApi = new OfflineProductApi(SampleDataFolder);
                RateService = new ExchangeRateService(new OfflineExchangeRateApi(SampleDataFolder), Database, false);
            }
            else
            {
                ProductApi = new DummyJsonApi();
                RateService = new ExchangeRateService(new FrankfurterApi(), Database, true);
            }
        }
    }
}
