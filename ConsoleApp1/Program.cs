Console.Write("N = ");
int n = int.Parse(Console.ReadLine()!);

//числа от N до 1
for (int i = n; i >= 1; i--)
    Console.Write(i + " ");

Console.WriteLine();

//последовательность : 7 14 21 28 42 49…..
int count = 0;
for (int x = 7; count < n; x += 7)
{
    if (x % 5 == 0) continue;

    Console.Write(x + " ");
    count++;
}

Console.WriteLine();

//Вывод последовательности Фибоначчи
int a = 0, b = 1;

for (int i = 0; i < n; i++)
{
    Console.Write(a + " ");
    (a, b) = (b, a + b);
}