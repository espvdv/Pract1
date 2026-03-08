using System;
using System.Text;

class Program
{
    public delegate bool Validator(string input);

    public static Validator GetValidator(int minLength)
    {
        return input => input.Length >= minLength;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Validator passwordValidator = GetValidator(8);
        Validator loginValidator = GetValidator(3);

        string[] testInputs = { "ab", "abc", "mypassword", "1234567", "admin" };

        foreach (var input in testInputs)
        {
            Console.WriteLine($"Тестуємо: '{input}'");
            Console.WriteLine($"  Логін валідний? {loginValidator(input)}");
            Console.WriteLine($"  Пароль валідний? {passwordValidator(input)}");
            Console.WriteLine();
        }

        Console.Write("Введіть рядок для перевірки логіна: ");
        string userLogin = Console.ReadLine() ?? "";
        Console.WriteLine($"Логін валідний? {loginValidator(userLogin)}");

        Console.Write("Введіть рядок для перевірки пароля: ");
        string userPassword = Console.ReadLine() ?? "";
        Console.WriteLine($"Пароль валідний? {passwordValidator(userPassword)}");
    }
}