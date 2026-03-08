using System;
using System.Text;

class Logger
{
    // Делегат може бути null
    public Action<string>? LogHandler;

    // Метод логування
    public void Log(string message)
    {
        LogHandler?.Invoke(message);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Logger logger = new Logger();

        // Спочатку виводимо повідомлення у консоль
        logger.LogHandler = msg => Console.WriteLine(msg);
        logger.Log("Повідомлення у консоль");

        // Змінюємо логер «на льоту» — тепер текст буде великими літерами
        logger.LogHandler = msg => Console.WriteLine(msg.ToUpper());
        logger.Log("Повідомлення у верхньому регістрі");
    }
}