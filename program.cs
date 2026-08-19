using System;
using System.Linq;

class Program
{
    delegate bool NumberPredicate(int number);

    static int[] GetNumbers(int[] array, NumberPredicate predicate)
    {
        return array.Where(x => predicate(x)).ToArray();
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static bool IsOdd(int number)
    {
        return number % 2 != 0;
    }

    static bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    static bool IsFibonacci(int number)
    {
        if (number < 0)
            return false;

        int a = 0;
        int b = 1;

        while (a <= number)
        {
            if (a == number)
                return true;

            int next = a + b;
            a = b;
            b = next;
        }

        return false;
    }

    static void Main()
    {
        int[] array = { 1, 2, 3, 4, 5, 8, 10, 13, 15, 21, 22, 34 };

        int[] even = GetNumbers(array, IsEven);
        int[] odd = GetNumbers(array, IsOdd);
        int[] prime = GetNumbers(array, IsPrime);
        int[] fibonacci = GetNumbers(array, IsFibonacci);

        Console.WriteLine("Парні: " + string.Join(", ", even));
        Console.WriteLine("Непарні: " + string.Join(", ", odd));
        Console.WriteLine("Прості: " + string.Join(", ", prime));
        Console.WriteLine("Фібоначчі: " + string.Join(", ", fibonacci));
    }
}