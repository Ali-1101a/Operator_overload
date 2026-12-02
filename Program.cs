namespace Operator_overload
{
    internal class Program
    {
        static void Main(string[] args)
        {




            VECTOR v1 = new VECTOR
            {
                X = 18,
                Y = 12,
                Z = 15
            };


            VECTOR v2 = new VECTOR
            {
                X = 10,
                Y = 8,
                Z = 7
            };


            Console.WriteLine(v1);
            Console.WriteLine("----------");
            Console.WriteLine(v2);
            Console.WriteLine();


            Console.WriteLine(v1>v2);
            Console.WriteLine(v1<v2);
            Console.WriteLine(v1==v2);
            Console.WriteLine(v1!=v2);
            Console.WriteLine();


            var vectorPlus = new VECTOR();
            vectorPlus = v1 + v2;
            Console.WriteLine(vectorPlus);
            Console.WriteLine();


            var vectorMinus = new VECTOR();
            vectorMinus = v1 - v2;
            Console.WriteLine(vectorMinus);
            Console.WriteLine();



            var vectorDivide = new VECTOR();
            vectorDivide = v1 / v2;
            Console.WriteLine(vectorDivide);
            Console.WriteLine();


            var vectorMultiple = new VECTOR();
            vectorMultiple = v1 * v2;
            Console.WriteLine(vectorMultiple);




            



        }
    }
}
