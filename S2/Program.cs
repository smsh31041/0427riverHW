namespace S2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一個1~9的整數數字：");
            // 將輸入的字串轉為數字
            int n = int.Parse(Console.ReadLine());

            // 1. Enumerable.Range(1, n) 會產生 1, 2, 3, 4, 5 的數列
            // 2. .Select 是「加工」的意思，我們把每個數字拿來加工成字串
            var lines = Enumerable.Range(1, n).Select(i =>
            {
                // 計算當前要顯示的數字：例如 n=5, 當 i=1 時，數字是 5
                char numChar = (n - i + 1).ToString()[0];

                // new string(字元, 次數) 建立重複字串：例如 5 印 1 次, 4 印 2 次
                return new string(numChar, i);
            });

            // 3. 把加工好的每一行，用換行符號連接起來印出
            Console.WriteLine(string.Join("\n", lines));
        }
    }
    
}
