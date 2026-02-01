using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;


public delegate void UpgradeEventHandler(string newVersion);
public delegate void WorkEventHandler(string task);


public class User
{
    public string Name { get; set; }

    
    public event UpgradeEventHandler Upgrade;
    public event WorkEventHandler Work;

    public User(string name)
    {
        Name = name;
    }

    
    public void TriggerUpgrade(string version) => Upgrade?.Invoke(version);
    public void TriggerWork(string task) => Work?.Invoke(task);
}


public class Software
{
    public string Name { get; set; }
    public string Version { get; set; }
    public List<string> Messages { get; set; }
    public bool IsRunning { get; set; }

    public Software(string name, string version)
    {
        Name = name;
        Version = version;
        Messages = new List<string>();
        IsRunning = false;
    }

    
    public void OnUpgrade(string newVersion)
    {
        Console.WriteLine($" {Name}: Версия обновлена с {Version} на {newVersion}");
        Version = newVersion;
        Messages.Add($"[{Name}] Обновлено до версии {newVersion}");
        
    }

    public void OnWork(string task)
    {
        IsRunning = true;
        Messages.Add($"[{Name}] Выполняется задача: {task}");
        Console.WriteLine($" {Name}: Выполняется '{task}'");
    }

    public void DisplayStatus()
    {
        Console.WriteLine($"\nСостояние {Name}");
        Console.WriteLine($"Версия: {Version}");
        Console.WriteLine($"Статус: {(IsRunning ? "Работает" : "Остановлено")}");
        Console.WriteLine($"История сообщений ({Messages.Count}):");
        Messages.ForEach(m => Console.WriteLine($"  {m}"));
    }
}

public class Program
{

    static string RemovePunctuation(string input) =>
        new string(input.Where(c => !char.IsPunctuation(c)).ToArray());

    
   static Func<string,string> ToUpperCase = input => input.ToUpper();

    
    static string RemoveExtraSpaces(string input) =>
        string.Join(" ", input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));

    
    static string AddBrackets(string input) => $"[{input}]";

    
    static string ReplaceVowels(string input) =>
        input.Replace('А', '*').Replace('Е', '*').Replace('И', '*')
             .Replace('О', '*').Replace('У', '*').Replace('Ы', '*');

    public static void Main()
    {
        Console.WriteLine("ЗАДАНИЕ 1: СОБЫТИЯ И ДЕЛЕГАТЫ\n");

        
        var user = new User("Администратор");

        
        var software1 = new Software("Антивирус", "1.0");
        var software2 = new Software("Браузер", "1.5");
        var software3 = new Software("IDE", "3.1");
        var software4 = new Software("Медиаплеер", "1.8");

        
        
        user.Upgrade += software1.OnUpgrade;

        user.Upgrade += software2.OnUpgrade;
        user.Work += software2.OnWork;

        
        user.Work += software3.OnWork;

        

        Console.WriteLine("Подписки настроены:");
        Console.WriteLine(" Антивирус: только Upgrade");
        Console.WriteLine(" Браузер: Upgrade и Work");
        Console.WriteLine(" IDE: только Work");
        Console.WriteLine(" Медиаплеер: без подписок\n");

        Console.WriteLine("--- Событие: Upgrade v2.5 ---");
        user.TriggerUpgrade("2.5");

        Console.WriteLine("\n--- Событие: Work 'Анализ данных' ---");
        user.TriggerWork("Анализ данных");

        Console.WriteLine("\n--- Событие: Upgrade v3.0 ---");
        user.TriggerUpgrade("3.5");

        Console.WriteLine("\n--- Событие: Work 'Резервное копирование' ---");
        user.TriggerWork("Резервное копирование");

        
        Console.WriteLine("\n\n=== ИТОГОВЫЕ СОСТОЯНИЯ ПО ===");
        software1.DisplayStatus();
        software2.DisplayStatus();
        software3.DisplayStatus();
        software4.DisplayStatus();

       
        Console.WriteLine("\n\nЗАДАНИЕ 2: ОБРАБОТКА СТРОК\n");

        string testString = "Какая-то    рандомная строка, для примера.";
        Console.WriteLine($"Исходная строка: \"{testString}\"");

        
        Func<string, string> processingPipeline =
            RemovePunctuation;
        processingPipeline += RemoveExtraSpaces;
        processingPipeline += ToUpperCase;
        processingPipeline += AddBrackets;
        processingPipeline += ReplaceVowels;

        string string2 = processingPipeline(testString);

        string result = testString;

        var functions = new List<Func<string, string>>
        {
            RemovePunctuation,
            RemoveExtraSpaces,
            ToUpperCase,
            AddBrackets,
            ReplaceVowels
        };

        Console.WriteLine("\nПоследовательная обработка:");
        int step = 1;
        foreach (var func in functions)
        {
            result = func(result);
            Console.WriteLine($"{step++}. {func.Method.Name}: \"{result}\"");
        }

        
        Predicate<string> hasSpaces = s => s.Contains(" ");
        Predicate<string> isUpperCase = s => s.Any(char.IsUpper);
        Predicate<string> hasBrackets = s => s.StartsWith("[") && s.EndsWith("]");

        Console.WriteLine("\nПроверки результата");
        Console.WriteLine($"Содержит пробелы: {hasSpaces(result)}");
        Console.WriteLine($"Содержит заглавные: {isUpperCase(result)}");
        Console.WriteLine($"В скобках: {hasBrackets(result)}");

        
        Action<string> printInfo = text =>
            Console.WriteLine($"\nФинальный результат:\n  Длина: {text.Length}\n  Текст: \"{text}\"");

        printInfo(result);

    }
}