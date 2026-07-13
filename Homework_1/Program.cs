using System.Text.RegularExpressions;

const string text = """
Wow! This is my 1st tsest. Do you see number42? Yes!
Otto ran to room101. Anna loves level99.
Are you ready? No, I am not!
This sentence has no comma. But this one, definitely has a comma, right?
Hey! Look at Bob — he found 777 coins!
Is 12345 the longest digit-word? Maybe!
Otto said: "Wow!" Anna replied: "Yes!"
Final test. Done!
""";

var words = Regex.Matches(text, "[A-Za-z0-9]+").Select(m => m.Value).ToArray();
var sentences = Regex.Matches(text, "[^.!?]*[.!?][\"']?").Select(m => m.Value.Trim()).ToArray();
var groups = words.GroupBy(w => w, StringComparer.OrdinalIgnoreCase).ToArray();
string[] digits = ["ноль", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять"];

while (true)
{
    Console.Write("""

1 — максимум цифр в слове
2 — самое длинное слово
3 — заменить цифры словами
4 — вопросительные и восклицательные предложения
5 — предложения без запятых
6 — одинаковая первая и последняя буква
7 — поиск по части слова
8 — палиндромы
0 — выход
Выбор: 
""");
    if (!int.TryParse(Console.ReadLine(), out int n) || n is < 0 or > 8)
    {
        Console.WriteLine("Неверный пункт меню");
        continue;
    }
    if (n == 0) break;

    switch (n)
    {
        case 1:
            int maxDigits = words.Max(w => w.Count(char.IsDigit));
            Print(groups.Where(g => g.Key.Count(char.IsDigit) == maxDigits));
            break;
        case 2:
            int maxLength = words.Max(w => w.Length);
            Print(groups.Where(g => g.Key.Length == maxLength));
            break;
        case 3:
            Console.WriteLine(Regex.Replace(text, "\\d", m => digits[m.Value[0] - '0']));
            break;
        case 4:
            foreach (char mark in "?!")
            {
                Console.WriteLine(mark == '?' ? "Вопросительные:" : "Восклицательные:");
                foreach (string s in sentences.Where(s => s.EndsWith(mark))) Console.WriteLine(s);
            }
            break;
        case 5:
            foreach (string s in sentences.Where(s => !s.Contains(','))) Console.WriteLine(s);
            break;
        case 6:
            Print(groups.Where(g => char.IsLetter(g.Key[0]) && char.IsLetter(g.Key[^1]) &&
                                    char.ToLowerInvariant(g.Key[0]) == char.ToLowerInvariant(g.Key[^1])));
            break;
        case 7:
            Console.Write("Часть слова: ");
            string part = (Console.ReadLine() ?? "").Trim();
            Print(part.Length == 0 ? [] :
                groups.Where(g => g.Key.Contains(part, StringComparison.OrdinalIgnoreCase)));
            break;
        case 8:
            Print(groups.Where(g => g.Key.Length > 1 &&
                g.Key.Equals(new string(g.Key.Reverse().ToArray()), StringComparison.OrdinalIgnoreCase)));
            break;
    }
}

void Print(IEnumerable<IGrouping<string, string>> found)
{
    string result = string.Join("\n", found.Select(g => $"{g.Key} — {g.Count()} раз"));
    Console.WriteLine(result.Length == 0 ? "Ничего не найдено" : result);
}
