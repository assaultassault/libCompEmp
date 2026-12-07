namespace CEConsole;

public static class ConsoleInput
{
    private static readonly string[] YesAnswers = { "y", "yes", "да", "д" };
    private static readonly string[] NoAnswers = { "n", "no", "нет", "н" };

    public static int ReadInt(string prompt)
    {
        int result;
        Console.Write(prompt);
        while (!int.TryParse(ReadLineOrThrow(), out result))
        {
            Console.WriteLine("Введите корректное число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value > 0)
                return value;
            Console.WriteLine("ID должен быть положительным числом.");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие: y/n")
    {
        while (true)
        {
            Console.Write(prompt + " ");
            var answer = ReadLineOrThrow().Trim().ToLowerInvariant();

            if (YesAnswers.Contains(answer))
                return true;
            if (NoAnswers.Contains(answer))
                return false;

            Console.WriteLine("Введите y/n (да/нет).");
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }

    private static string ReadLineOrThrow()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException("Ввод завершён.");
    }
}
