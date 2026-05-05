namespace S3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串以逗號分隔的整數");
            string input = Console.ReadLine();


            
            List<int> numbers = input.Split(',')          
                                     .Select(int.Parse)   
                                     .ToList();           

            
            var oddNumbers = numbers.Where(n => n % 2 != 0) 
                                    .OrderBy(n => n);       

            
            var evenNumbers = numbers.Where(n => n % 2 == 0) 
                                     .OrderBy(n => n);       

            Console.WriteLine("奇數：" + string.Join(",", oddNumbers));
            Console.WriteLine("偶數：" + string.Join(",", evenNumbers));
        }
    }
    
}
