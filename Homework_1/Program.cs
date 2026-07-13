Console.Write("Количество строк (1-5): ");
int n = int.Parse(Console.ReadLine()!);

Console.Write("Количество столбцов (1-5): ");
int m = int.Parse(Console.ReadLine()!);

if (n < 1 || n > 5 || m < 1 || m > 5)
{
    Console.WriteLine("Неверный размер");
    return;
}

int[,] matrix = new int[n, m];

for (int i = 0; i < n; i++)
    for (int j = 0; j < m; j++)
        matrix[i, j] = Random.Shared.Next(-9, 10);

while (true)
{
    Console.WriteLine("""
    
    1. Вывести матрицу
    2. Посчитать положительные и отрицательные
    3. Вывести элементы по чётности строк
    4. Посчитать повторения
    0. Выход
    """);

    Console.Write("Выбор: ");
    string choice = Console.ReadLine()!;

    if (choice == "0") break;

    if (choice == "1")
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("| ");
            for (int j = 0; j < m; j++)
                Console.Write($"{matrix[i, j],3} ");
            Console.WriteLine("|");
        }
    }
    else if (choice == "2")
    {
        int positive = 0, negative = 0;

        foreach (int x in matrix)
        {
            if (x > 0) positive++;
            if (x < 0) negative++;
        }

        Console.WriteLine($"Положительных: {positive}");
        Console.WriteLine($"Отрицательных: {negative}");
    }
    else if (choice == "3")
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                int x = matrix[i, j];

                if ((i + 1) % 2 == Math.Abs(x % 2))
                    Console.Write(x + " ");
            }

            Console.WriteLine();
        }
    }
    else if (choice == "4")
    {
        Dictionary<int, int> numbers = new();

        foreach (int x in matrix)
        {
            if (numbers.ContainsKey(x))
                numbers[x]++;
            else
                numbers[x] = 1;
        }

        foreach (var item in numbers)
            Console.WriteLine($"{item.Key}: {item.Value} раз");
    }
}