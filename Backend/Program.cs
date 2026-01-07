using System;

namespace Backend
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();
            
            Console.WriteLine($"AbsoluteValue of 6832: {op.AbsoluteValue(6832)}");
            Console.WriteLine($"DivisibleBy2Or3 (15, 30): {op.DivisibleBy2Or3(15, 30)}");
            Console.WriteLine($"IfConsistsOfUppercaseLetters (xyz): {op.IfConsistsOfUppercaseLetters("xyz")}");
            Console.WriteLine($"IfConsistsOfUppercaseLetters (XYZ): {op.IfConsistsOfUppercaseLetters("XYZ")}");
            Console.WriteLine($"IfGreaterThanThirdOne (2, 7, 12): {op.IfGreaterThanThirdOne([2, 7, 12])}");
            Console.WriteLine($"IfNumberIsEven (721): {op.IfNumberIsEven(721)}");
            Console.WriteLine($"IfNumberIsEven (1248): {op.IfNumberIsEven(1248)}");
            Console.WriteLine($"IfSortedAscending (3, 7, 10): {op.IfSortedAscending([3, 7, 10])}");
            Console.WriteLine($"IfSortedAscending (74, 62, 99): {op.IfSortedAscending([74, 62, 99])}");
            Console.WriteLine($"PositiveNegativeOrZero (0.2): {op.PositiveNegativeOrZero(0.2f)}");
            Console.WriteLine($"IfYearIsLeap (2016): {op.IfYearIsLeap(2016)}");
            Console.WriteLine($"IfYearIsLeap (2018): {op.IfYearIsLeap(2018)}");
            
            /*Console.WriteLine($"Add and multiply (2, 4, 5): {AddAndMultiply(2, 4, 5)}");
            Console.WriteLine($"100 C to F is {CtoF(100)}");
            Console.WriteLine($"Elementaryoperations (3, 8) {Elementaryoperations(3, 8)}");
            Console.WriteLine($"Is result same (2+2, 2*2) {IsResultSame(2+2, 2*2)}");
            Console.WriteLine($"ModuloOperations (8, 5, 2) {ModuloOperations(8, 5, 2)}");
            Console.WriteLine($"Cube of (2) {CubeOf(2)}");
            Console.WriteLine($"Swap two numbers (87, 45) {SwapToNumbers(87, 45)}");*/
        }


        static int AddAndMultiply(int x, int y, int z)
        {
            return (x +y) * z;
        }

        static string CtoF(float celsius)
        {
            return celsius < -271.15 ? "Temperature below absolute zero" : $"T = {((celsius * 9 / 5) + 32)} F";
        }

        static string Elementaryoperations(float x, float y)
        {
            try
            {
                string result = $"{x + y}, {x - y}, {x * y}, {x / y}";
                return result;
            }
            catch (DivideByZeroException ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        static bool IsResultSame(float x, float y)
        {
            return x.Equals(y);
        }

        static int ModuloOperations(int x, int y, int z)
        {
            try
            {
                return x % y % z;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return -1;
            }
        }

        static double CubeOf(int x)
        {
            return Math.Pow(x, 3);
        }

        static string SwapToNumbers(int x, int y)
        {
            return $"{y}, {x}";
        }
    }
}