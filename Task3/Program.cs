using System;
using System.Text;

class Program
{
    delegate bool FilterPredicate(int number);

    static void FilterArray(int[] numbers, FilterPredicate predicate)
    {
        foreach (int num in numbers)
        {
            if (predicate(num))
            {
                Console.WriteLine(num);
            }
        }
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.WriteLine("Парні числа:");
        FilterArray(numbers, IsEven);

        Console.WriteLine("\nЧисла більше 5:");
        FilterArray(numbers, GreaterThanFive);

        Console.WriteLine("\nНепарні числа (лямбда):");
        FilterArray(numbers, n => n % 2 != 0);
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static bool GreaterThanFive(int number)
    {
        return number > 5;
    }
}