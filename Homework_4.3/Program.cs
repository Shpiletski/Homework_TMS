List<int> numbers = new() { 2, 5, 4, 5, 7 };

while (true)
{
    Console.WriteLine("""
    
    1. Вывести список
    2. Добавить элемент
    3. Удалить элемент
    4. Заменить элементы
    5. Создать HashSet
    0. Выход
    """);

    Console.Write("Выбор: ");
    string choice = Console.ReadLine()!;

    if (choice == "0") break;

    if (choice == "1")
    {
        Console.WriteLine(string.Join(" ", numbers));
    }
    else if (choice == "2")
    {
        Console.Write("Число: ");
        numbers.Add(int.Parse(Console.ReadLine()!));
    }
    else if (choice == "3")
    {
        Console.Write("Число: ");
        numbers.Remove(int.Parse(Console.ReadLine()!));
    }
    else if (choice == "4")
    {
        for (int i = 0; i < numbers.Count; i++)
            numbers[i] = numbers[i] % 2 == 0 ? numbers[i] * 2 : 0;

        Console.WriteLine(string.Join(" ", numbers));
    }
    else if (choice == "5")
    {
        HashSet<int> set = new(numbers);
        Console.WriteLine(string.Join(" ", set));
    }
}