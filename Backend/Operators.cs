using System;
using System.Linq;

namespace Backend
{
    public class Operators
    {
        public int AbsoluteValue(int x)
        {
            return x < 0 ? x *= -1 : x;
        }

        public int DivisibleBy2Or3(int x, int y)
        {
            if ((x % 2 == 0 || x % 3 == 0) && (y % 2 == 0 || y % 3 == 0))
            {
                return x * y;
            }
            return x + y;
        }

        public bool IfConsistsOfUppercaseLetters(string s)
        {
            return s.All(char.IsUpper);
        }

        public bool IfGreaterThanThirdOne(int[] numbers)
        {
            if (numbers.Length < 3) return false;
            
            return numbers[0] * numbers[1] > numbers[2] || numbers[0] + numbers[1] > numbers[2];
        }

        public bool IfNumberIsEven(int n)
        {
            return n % 2 == 0;
        }

        public bool IfSortedAscending(int[] numbers)
        {
            if (numbers.Length < 3) return false;
            
            int highestNumber = numbers[0];
            for (int i = 0; i < numbers.Length; i++)
            {
                if (i == 0)
                {
                    continue;
                }

                if (numbers[i] > highestNumber)
                {
                    highestNumber = numbers[i];
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        public string PositiveNegativeOrZero(float n)
        {
            if (n > 0) return "positive";
            if (n == 0) return "zero";
            if (n < 0) return "negative";

            return "error";
        }

        public bool IfYearIsLeap(int year)
        {
            return DateTime.IsLeapYear(year);
        }
    }
}