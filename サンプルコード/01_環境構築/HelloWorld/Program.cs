namespace HelloWorld
{
    // 第1部を教材どおりに進めたときの完成形（1-5「デバッグの基本」で書き換えた状態）
    internal class Program
    {
        static void Main(string[] args)
        {
            int total = 0;
            for (int i = 1; i <= 5; i++)
            {
                total = total + i;
                Console.WriteLine($"{i}を足して、合計は{total}");
            }
            Console.WriteLine($"最終的な合計：{total}");
        }
    }
}
