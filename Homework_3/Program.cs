using System.Globalization;

while (true)
{
    double number1 = ReadNumber("Введите число: ");

    Console.Write("Введите операцию (+, -, *, /, %, sqrt): ");
    string operation = Console.ReadLine()!.Trim().ToLower();

    if (operation == "sqrt")
    {
        if (number1 < 0)
            Console.WriteLine("Нельзя извлечь корень из отрицательного числа.");
        else
            Console.WriteLine($"Результат: {Math.Sqrt(number1)}");
    }
    else if (operation is "+" or "-" or "*" or "/" or "%")
    {
        double number2 = ReadNumber(operation == "%" ? "Введите процент: " : "Введите второе число: ");

        switch (operation)
        {
            case "+": Console.WriteLine($"Результат: {number1 + number2}"); break;
            case "-": Console.WriteLine($"Результат: {number1 - number2}"); break;
            case "*": Console.WriteLine($"Результат: {number1 * number2}"); break;
            case "/":
                Console.WriteLine(number2 == 0 ? "На ноль делить нельзя." : $"Результат: {number1 / number2}");
                break;
            case "%": Console.WriteLine($"{number2}% от {number1} = {number1 * number2 / 100}"); break;
        }
    }
    else
    {
        Console.WriteLine("Неизвестная операция.");
    }

    Console.Write("Продолжить? (да/нет): ");
    string answer = Console.ReadLine()!.Trim().ToLower();
    if (answer != "да" && answer != "д") break;

    Console.WriteLine();
}

static double ReadNumber(string message)
{
    while (true)
    {
        Console.Write(message);
        string text = (Console.ReadLine() ?? "").Replace(',', '.');

        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
            && double.IsFinite(number))
            return number;

        Console.WriteLine("Введите корректное число.");
    }
}
