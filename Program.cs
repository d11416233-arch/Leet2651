namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //Console.WriteLine();


            string input;

            input = Console.ReadLine();

            int r = Convert.ToInt32(input);



            string input1;

            input1 = Console.ReadLine();

            int k = Convert.ToInt32(input);


            Console.WriteLine(Sum(r, k));



            //分析函式1.回傳值int 2.帶入參數int num1, int num2
            int Sum(int num1, int num2)
            {
                //1.輸入  
                //int num1, int num2


                //2.處理
                int towNum;
                towNum = num1 + num2;

                //3.輸出
                int result;
                result = towNum;

                return result;
            }
        }

        namespace LeetCode_2651
    {
        internal class Program
        {
            static void Main(string[] args)
            {

                Console.WriteLine("Enter ArrivalTime:");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter DelayedTime:");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("The Time:");
                Console.WriteLine(FindDelayedArrivalTime(a, b));

                //LeetCode 2651. Calculate Delayed Arrival Time
                //1. 回傳值 int 
                int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
                {
                    //1.輸入
                    //int arrivalTime;
                    //int delayedTime;

                    //2.處理
                    int time;
                    time = (arrivalTime + delayedTime) % 24;

                    //3.輸出
                    int result;
                    result = time;
                    return result;
                }
            }
        }
    }

        