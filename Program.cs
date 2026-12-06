using System.Collections.Generic;
// Dictionary<string, int> frequencies = new Dictionary<string, int>();
// frequencies.Add("код", 2);
// frequencies.Add("тест", 1);
// Console.WriteLine(frequencies.Count);
// Console.WriteLine(frequencies["код"]);

// frequencies["код"] = 3;
// frequencies["план"] = 1;
// Console.WriteLine(frequencies["код"]);
// Console.WriteLine(frequencies.Count);

// Dictionary<string, int> repeated = new Dictionary<string, int>();
// repeated.Add("код", 1);
// repeated["код"] = 2;
// Console.WriteLine(repeated["код"]);
// Console.WriteLine(repeated.Count);

// Dictionary<string, int> lookup = new Dictionary<string, int>
// {
//     { "код", 2},
//     {"тест", 1}
// };
// Console.WriteLine(lookup.ContainsKey("код"));
// Console.WriteLine(lookup.ContainsKey("план"));

// if (lookup.TryGetValue("код", out int count))
// {
//     Console.WriteLine($"Найдено: {count}");
// }
// else
// {
//     Console.WriteLine("Слово не найдено");
// }

// void PrintFrequencies(Dictionary<string, int> frequencies)
// {
//     if (frequencies.Count == 0)
//     {
//         Console.WriteLine("Нет слов для анализа");
//         return;
//     }

//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         Console.WriteLine($"{entry.Key}: {entry.Value}");
//     }
// }
// PrintFrequencies(lookup);
// Console.WriteLine(lookup.Remove("тест"));
// Console.WriteLine(lookup.Remove("план"));
// Console.WriteLine(lookup.Count);

// lookup.Clear();
// Console.WriteLine(lookup.Count);

// Dictionary<string, int> checkedWords = new Dictionary<string, int>
// {
//     { "код", 2 }
// };

// if (checkedWords.TryGetValue("план", out int planCount))
// {
//     Console.WriteLine($"Найдено: {planCount}");
// } else
// {
//     Console.WriteLine("Слово не найдено");
// }

// if (checkedWords.TryGetValue("код", out int codeCount))
// {
//     Console.WriteLine($"Найдено: {codeCount}");
// } else
// {
//     Console.WriteLine("Слово не найдено");
// }

// HashSet<string> uniqueWords = new HashSet<string>();
// Console.WriteLine(uniqueWords.Add("код"));
// Console.WriteLine(uniqueWords.Add("тест"));
// Console.WriteLine(uniqueWords.Add("код"));
// Console.WriteLine(uniqueWords.Count);

// Console.WriteLine(uniqueWords.Contains("код"));
// Console.WriteLine(uniqueWords.Contains("план"));
// Console.WriteLine(uniqueWords.Remove("тест"));
// Console.WriteLine(uniqueWords.Remove("план"));
// Console.WriteLine(uniqueWords.Count);
// uniqueWords.Clear();
// Console.WriteLine(uniqueWords.Count);

// string[] words = { "код", "код", "тест" };
// HashSet<string> unique = new HashSet<string>(words);
// Console.WriteLine($"Всего слов: {words.Length}");
// Console.WriteLine($"Разных слов: {unique.Count}");


// void AddWord(Dictionary<string, int> frequencies, string word)
// {
//     if (frequencies.TryGetValue(word, out int count))
//     {
//         frequencies[word] = count + 1;
//     }
//     else
//     {
//         frequencies.Add(word, 1);
//     }
// }
// Dictionary<string, int> testFrequencies = new Dictionary<string, int>();
// AddWord(testFrequencies, "код");
// AddWord(testFrequencies, "тест");
// AddWord(testFrequencies, "код");
// PrintFrequencies(testFrequencies);
// Console.WriteLine(testFrequencies.Count);

// int SumFrequencies(Dictionary<string, int> frequencies)
// {
//     int sum = 0;

//     foreach (KeyValuePair<string, int> entry in frequencies)
//     {
//         sum += entry.Value;
//     }

//     return sum;
// }
// Console.WriteLine(SumFrequencies(testFrequencies));
// Console.WriteLine(SumFrequencies(new Dictionary<string, int>()));


// HashSet<string> first = new HashSet<string> { "код", "тест" };
// HashSet<string> second = new HashSet<string> { "тест", "план" };

// HashSet<string> union = new HashSet<string>(first);
// union.UnionWith(second);

// HashSet<string> intersection = new HashSet<string>(first);
// intersection.IntersectWith(second);

// HashSet<string> difference = new HashSet<string>(first);
// difference.ExceptWith(second);
// foreach (string word in union)
// {
//     Console.WriteLine(word);
// }
// foreach (string word in intersection)
// {
//     Console.WriteLine(word);
// }
// foreach (string word in difference)
// {
//     Console.WriteLine(word);
// }

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };
Console.Write("Введите слово для добавления в исключения: ");
string wordAdd = Console.ReadLine();
wordAdd = wordAdd.Trim().ToLowerInvariant();
if (excludedWords.Add(wordAdd))
{
    Console.WriteLine("Исключение добавлено");
} else
{
    Console.WriteLine("Такое исключение уже есть");
}
Console.Write("Введите слово для удаления из исключений: ");
string wordRemove = Console.ReadLine();
wordRemove = wordRemove.Trim().ToLowerInvariant();
if (excludedWords.Remove(wordRemove))
{
    Console.WriteLine("Исключение удалено");
} else
{
    Console.WriteLine("Такого исключения нет");
}
Console.WriteLine($"Количество исключений: {excludedWords.Count}");
Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";
string lowerText = text.ToLowerInvariant();
string[] words = lowerText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
Dictionary<string, int> frequencies = new Dictionary<string, int>();
foreach (string word in words)
{
    if (excludedWords.Contains(word) == false)
    {
        AddWord(frequencies, word);
    }
}
int totalWords = words.Length;
int countedWords = SumFrequencies(frequencies);
int skippedWords = totalWords - countedWords;
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {totalWords}");
Console.WriteLine($"Пропущено слов: {skippedWords}");
Console.WriteLine($"Учтено слов: {countedWords}");
Console.WriteLine($"Разных учтённых слов: {frequencies.Count}");
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);
Console.Write("Введите слово для поиска: ");
string searchWord = Console.ReadLine();
searchWord = searchWord.Trim().ToLowerInvariant();
if (frequencies.TryGetValue(searchWord, out int count))
{
    Console.WriteLine($"Количество вхождений: {count}");
} else
{
    Console.WriteLine("Слово не найдено");
}
void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    } else
    {
        frequencies.Add(word, 1);
    }
}
int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;
    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }
    return sum;
}
void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }
     foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}
Console.Write("Введите частоту(от 1 до 100): ");
string input = Console.ReadLine();
int limit = int.Parse(input);
int CountFrequentWords(Dictionary<string, int> frequencies, int limit)
{
    int count = 0;
    foreach (KeyValuePair<string, int> item in frequencies)
    {
        if (item.Value >= limit)
        {
            count++;
        }
    }
    return count;
}
int result = CountFrequentWords(frequencies, limit);
Console.WriteLine($"Количество слов с частотой не меньше {limit}: {result}");