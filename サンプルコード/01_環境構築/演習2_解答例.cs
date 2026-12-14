// 演習2：1から10までを足す
// i が 7 のとき、total = total + i; の行で止めると、足す前の total は 21、
// F10 で1行進めると 28 になります。
namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int total = 0;
            for (int i = 1; i <= 10; i++)
            {
                total = total + i;
                Console.WriteLine($"{i}を足して、合計は{total}");
            }
            Console.WriteLine($"最終的な合計：{total}");
        }
    }
}
