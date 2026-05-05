//有些舊版本要手動加入 using System.Linq;
namespace S1_reverse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串字串並以逗號分隔開");
            string input = Console.ReadLine();
            string[] split = input.Split(',');
            IEnumerable<string> arrange = split.Reverse(); //reverse是方法要加()

            string result = string.Join(",", arrange); //沒有一定要foreach
            Console.Write($"反轉後的結果: {result} ");
        }
    }
}
