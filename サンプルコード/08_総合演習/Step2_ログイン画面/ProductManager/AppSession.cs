using ProductManager.Services;

namespace ProductManager
{
    /// <summary>
    /// アプリ全体で共有するもの（APIの窓口、ログイン中のユーザー）をまとめて持つクラス。
    /// static クラスなので、どの画面からでも AppSession.ProductApi のように使える。
    /// </summary>
    public static class AppSession
    {
        /// <summary>商品APIの窓口</summary>
        public static IProductApi ProductApi { get; private set; } = new DummyJsonApi();

        /// <summary>ログイン中のユーザー名</summary>
        public static string CurrentUserName { get; set; } = "";
    }
}
