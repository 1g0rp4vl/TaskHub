namespace TaskHub;

public static class ConsoleHelper
{
    public static string ReadText(string message)
    {
        Console.Write(message);
        return Console.ReadLine() ?? "";
    }

    public static int ReadInt(string message)
    {
        while (true)
        {
            if (int.TryParse(ReadText(message), out var number))
                return number;

            Console.WriteLine("Введите число.");
        }
    }

    public static DateTime ReadDate(string message)
    {
        while (true)
        {
            if (DateTime.TryParse(ReadText(message), out var date))
                return date;

            Console.WriteLine("Неверная дата. Пример: 2026-05-30 18:00");
        }
    }

    public static T ReadEnum<T>(string message) where T : struct, Enum
    {
        while (true)
        {
            Console.WriteLine(message);

            foreach (var value in Enum.GetValues<T>())
                Console.WriteLine($"{Convert.ToInt32(value)} - {value}");

            if (int.TryParse(Console.ReadLine(), out var number) &&
                Enum.IsDefined(typeof(T), number))
                return (T)Enum.ToObject(typeof(T), number);

            Console.WriteLine("Неверный выбор.");
        }
    }
}
