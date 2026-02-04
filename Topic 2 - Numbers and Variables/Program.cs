namespace Topic_2___Numbers_and_Variables
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //All below this is single-precision
            //First part of tutorial before WorkWithIntegers();

            //int a = 18;
            //int b = 6;

            //Addition
            //int c = a + b;
            //Console.WriteLine(c);
            //Console.WriteLine();

            //Subtraction
            //c = a - b;
            //Console.WriteLine(c);
            //Console.WriteLine();

            //Multiplication
            //c = a * b;
            //Console.WriteLine(c);
            //Console.WriteLine();

            //Division
            //c = a / b;
            //Console.WriteLine(c);
            //Console.WriteLine();

            WorkWithIntegers();
            OrderPrecedence();
            RemainderAndOverflow();
            Doubles();
            Decimals();

            void WorkWithIntegers()
            {

                int a = 18;
                int b = 6;

                // Addition
                int c = a + b;
                Console.WriteLine(c);
                Console.WriteLine();

                //Subtraction
                c = a - b;
                Console.WriteLine(c);
                Console.WriteLine();

                //Multiplication
                c = a * b;
                Console.WriteLine(c);
                Console.WriteLine();

                //Division
                c = a / b;
                Console.WriteLine(c);
                Console.WriteLine();

                //Multiple at once
                c = a + b - 12 * 17;
                Console.WriteLine(c);
                Console.WriteLine();
            }

            void OrderPrecedence()
            {

                int a = 5;
                int b = 4;
                int c = 2;

                int d = a + b * c;
                Console.WriteLine(d);
                Console.WriteLine();

                d = (a + b) * c;
                Console.WriteLine(d);
                Console.WriteLine();

                d = (a + b) - 6 * c + (12 * 4) / 3 + 12;
                Console.WriteLine(d);

                int e = 7;
                int f = 4;
                int g = 3;
                int h = (e + f) / g;
                Console.WriteLine(h);
                Console.WriteLine();
            }

            void RemainderAndOverflow()
            {

                int a = 7;
                int b = 4;
                int c = 3;
                int d = (a + b) / c;
                int e = (a + b) % c;
                Console.WriteLine($"quotient: {d}");
                Console.WriteLine($"Remainder: {e}");
                Console.WriteLine();

                int max = int.MaxValue;
                int min = int.MinValue;
                Console.WriteLine($"The range of the integers is {min} and {max}");
                Console.WriteLine();

                int what = max + 3;
                Console.WriteLine($"An example of overflow: {what}");
                Console.WriteLine();
            }

            //Single-precision stops here and double-precision starts here

            void Doubles()
            {
                double a = 5;
                double b = 4;
                double c = 2;
                double d = (a + b) / c;
                Console.WriteLine(d);
                Console.WriteLine();

                double e = 19;
                double f = 23;
                double g = 8;
                double h = (e + f) / g;
                Console.WriteLine(h);
                Console.WriteLine();

                double min = double.MinValue;
                double max = double.MaxValue;
                Console.WriteLine($"The range of double is {min} and {max}");
                Console.WriteLine();

                double third = 1.0 / 3.0;
                Console.WriteLine(third);
                Console.WriteLine();
            }

            void Decimals()
            {

                decimal min = decimal.MinValue;
                decimal max = decimal.MaxValue;
                Console.WriteLine($"The range of the decimal type is {min} and {max}");
                Console.WriteLine();

                double a = 1.0;
                double b = 3.0;
                Console.WriteLine(a / b);
                Console.WriteLine();

                decimal c = 1.0M;
                decimal d = 3.0M;
                Console.WriteLine(c / d);
                Console.WriteLine();
            }

            //Lesson Challenge Below
            double radius = 2.50;
            double area = Math.PI * radius * radius;
            Console.WriteLine(area);

        }
    }
}
