using System;

Console.WriteLine("Выберите задание:");
Console.WriteLine("2 - Анкета");
Console.WriteLine("3 - Обмен чисел");
Console.WriteLine("4 - Калькулятор площади");
string choice = Console.ReadLine();
Console.WriteLine();

switch (choice)
{
    case "2":
        Questionnaire();
        break;

    case "3":
        SwapNumbers();
        break;

    case "4":
        AreaCalculator();
        break;

    default:
        Console.WriteLine("Такого задания нет.");
        break;
}

static void Questionnaire()
{
    Console.WriteLine("   ЗАПОЛНЕНИЕ АНКЕТЫ");
    Console.Write("Введите ваше имя: ");
    string name = Console.ReadLine();
    Console.Write("Введите ваш возраст: ");
    int age = int.Parse(Console.ReadLine());
    Console.Write("Введите ваш рост в метрах, например 1,75: ");
    double height = double.Parse(Console.ReadLine());
    int birthYear = DateTime.Now.Year - age;

    Console.WriteLine();
    Console.WriteLine("   ВАША КАРТОЧКА");
    Console.WriteLine("Имя: " + name);
    Console.WriteLine("Возраст: " + age);
    Console.WriteLine("Рост: " + height + " м");
    Console.WriteLine("Примерный год рождения: " + birthYear);
}

static void SwapNumbers()
{
    Console.Write("Введите a: ");
    int a = int.Parse(Console.ReadLine());
    Console.Write("Введите b: ");
    int b = int.Parse(Console.ReadLine());
    int temp = a;
    a = b;
    b = temp;

    Console.WriteLine("После обмена:");
    Console.WriteLine("a = " + a);
    Console.WriteLine("b = " + b);
}

static void AreaCalculator()
{
    Console.Write("Введите длину: ");
    double length = double.Parse(Console.ReadLine());
    Console.Write("Введите ширину: ");
    double width = double.Parse(Console.ReadLine());
    double area = length * width;
    double perimeter = 2 * (length + width);

    Console.WriteLine("Площадь: " + area);
    Console.WriteLine("Периметр: " + perimeter);
}