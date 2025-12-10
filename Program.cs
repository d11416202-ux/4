namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int [,] grades = new int [2,3];

            //int[,] grades = new int [2,3] { {54,68,93 }, {67,78,89 } }; 

            int[,] grades = new int[2,3] { { 54, 68, 93 }, { 67, 78, 89 } };


            Console.WriteLine(grades[0, 0]);
            Console.WriteLine(grades[0, 1]);
            Console.WriteLine(grades[0, 2]);
            Console.WriteLine(grades[1, 0]);
            Console.WriteLine(grades[1, 1]);
            Console.WriteLine(grades[1, 2]);
        }
    }
}
