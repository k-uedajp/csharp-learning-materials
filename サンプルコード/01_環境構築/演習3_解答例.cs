// 演習3：エラーを2つ直す
// 1つ目：変数名の打ち間違い  prise → price（CS0103）
// 2つ目：行の最後の ; が足りない（CS1002）
static void Main(string[] args)
{
    int price = 1200;
    Console.WriteLine($"価格は{price}円です");
}
