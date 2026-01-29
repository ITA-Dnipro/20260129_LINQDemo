namespace _20260129_LINQDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ExtMethDemo();

            // Demo2();

            int[] source = { 1, 2, -3, 4, 5 };

            // Array.ForEach(source, Print);
            //Array.ForEach(source, delegate(int item) 
            //{ 
            //    Console.WriteLine(item * 2);
            //});

            //Array.ForEach(source, (int item) =>
            //{
            //    Console.WriteLine(item * 2);
            //});

            //Array.ForEach(source, (item) =>
            //{
            //    Console.WriteLine(item * 2);
            //});

            //Array.ForEach(source, item =>
            //{
            //    Console.WriteLine(item * 2);
            //});

            Array.ForEach(source, item => Console.WriteLine(item * 2));

            //int resItem = Array.Find(source, IsNegative);
            int resItem = Array.Find(source, item => item < 0);

            Console.WriteLine($"resItem = {resItem}");


        }

        //public static bool IsNegative(int item)
        //{
        //    return item < 0;
        //}

        //public static void Print(int item)
        //{
        //    Console.WriteLine(item * 2);
        //}

        private static void Demo2()
        {
            var k = 12 + 2.5;
            double k2 = 12 + 2.5;

            //k = "adfdsf";

            var person = new
            {
                Name = "Tom",
                Age = 25
            };

            Console.WriteLine($"person: {person}");
            Console.WriteLine($"person: {person.Name}, age {person.Age}");

            //person.Name = "Bob";
        }

        private static void ExtMethDemo()
        {
            int n = 10;

            int result = Calc.Sqr(n);

            int result10 = Calc.Sqr(Calc.Sqr(n));

            int result2 = n.Sqr().Sqr();

            // int result2 = (int)Math.Pow(n, 2);
        }
    }
}
