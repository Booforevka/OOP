using System;
using System.Text;

class Program
    {
    static int ReadInt(string prompt = "Введите число: ")
    {
        int number;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out number))
            { return number; }
            Console.WriteLine("Ошибка ввода");
        }
    }
    static (int max, int min, int sum, char firstLetter) ProcessArrayAndString(int[] array, string text)
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("Массив не может быть пустым");

        int max = array[0];
        int min = array[0];
        int sum = 0;

        foreach (int num in array)
        {
            if (num > max) max = num;
            if (num < min) min = num;
            sum += num;
        }

        char firstLetter = string.IsNullOrEmpty(text) ? ' ' : text[0];

        return (max, min, sum, firstLetter);
    }
    static void CheckedFunction()
    {
        try
        {
            checked
            {
                int maxValue = int.MaxValue;
                Console.WriteLine($"Максимальное значение int: {maxValue}");
                int overflow = maxValue + 1; 
                Console.WriteLine($"Результат переполнения в checked: {overflow}");
            }
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Исключение в checked блоке: {ex.Message}");
        }
    }
    static void UncheckedFunction()
    {
        unchecked
        {
            int maxValue = int.MaxValue;
            Console.WriteLine($"Максимальное значение int: {maxValue}");
            int overflow = maxValue + 1; 
            Console.WriteLine($"Результат переполнения в unchecked: {overflow}");
        }
    }
    static void Main()
        {
        bool BoolExample = true;
        byte ByteExample = 255;
        sbyte SbyteExample = -120;
        char CharExample = 'F';
        double DoubleExample = 5.45623;
        float FloatExample = 2.52f;
        int IntExample = ReadInt();

        uint UnsIntExample = 2;
        long LongExample = -24131;
        ulong UlongExample = 4324;
        short ShortExample = -4;
        ushort UshortExample = 5;
        Console.WriteLine($"Bool: {BoolExample}");
        Console.WriteLine($"Byte:{ByteExample}");
        Console.WriteLine($"Sbyte:{SbyteExample}");
        Console.WriteLine($"Char:{CharExample}");
        Console.WriteLine($"Double:{DoubleExample}");
        Console.WriteLine($"Float:{FloatExample}");
        Console.WriteLine($"int:{IntExample}");
        Console.WriteLine($"uint:{UnsIntExample}");
        Console.WriteLine($"long:{LongExample}");
        Console.WriteLine($"ulong:{UlongExample}");
        Console.WriteLine($"short:{ShortExample}");
        Console.WriteLine($"ushort:{UshortExample}");
        Console.WriteLine("Неявные приведения:");
        
        
        int intValue = 100;
        long longFromInt = intValue; 
        float floatFromInt = intValue; 
        double doubleFromFloat = FloatExample; 
        double doubleFromInt = intValue; 
        decimal decimalFromInt = intValue; 

        Console.WriteLine($"int {intValue} -> long {longFromInt}");
        Console.WriteLine($"int {intValue} -> float {floatFromInt}");
        Console.WriteLine($"float {FloatExample} -> double {doubleFromFloat}");
        Console.WriteLine($"int {intValue} -> double {doubleFromInt}");
        Console.WriteLine($"int {intValue} -> decimal {decimalFromInt}");

        Console.WriteLine("\nЯвные приведения:");
        double doubleValue = 123.789;
        int intFromDouble = (int)doubleValue; 
        float floatFromDouble = (float)doubleValue; 
        byte byteFromInt = (byte)intValue; 
        short shortFromInt = (short)intValue; 
        char charFromInt = (char)65; 

        Console.WriteLine($"double {doubleValue} -> int {intFromDouble}");
        Console.WriteLine($"double {doubleValue} -> float {floatFromDouble}");
        Console.WriteLine($"int {intValue} -> byte {byteFromInt}");
        Console.WriteLine($"int {intValue} -> short {shortFromInt}");
        Console.WriteLine($"int 65 -> char '{charFromInt}'");

        Console.WriteLine("\nИспользование класса Convert:");
        string stringNumber = "456";
        int convertedInt = Convert.ToInt32(stringNumber);
        bool convertedBool = Convert.ToBoolean(1);
        double convertedDouble = Convert.ToDouble("123,45");

        Console.WriteLine($"Convert.ToInt32(\"{stringNumber}\") = {convertedInt}");
        Console.WriteLine($"Convert.ToBoolean(1) = {convertedBool}");
        Console.WriteLine($"Convert.ToDouble(\"123.45\") = {convertedDouble}");

        Console.WriteLine("\nУпаковка и распаковка:");
        int valueType = 42;
        object boxedValue = valueType; 
        int unboxedValue = (int)boxedValue;

        Console.WriteLine($"Исходное значение: {valueType}");
        Console.WriteLine($"Упакованное значение: {boxedValue}");
        Console.WriteLine($"Распакованное значение: {unboxedValue}");
        var implicitVar = "Это строка";
        Console.WriteLine($"var переменная: {implicitVar}, тип: {implicitVar.GetType()}");


        Console.WriteLine("\n1e. Nullable переменная:");
        int? nullableInt = null;
        Console.WriteLine($"Nullable int (null): {nullableInt}");
        Console.WriteLine($"HasValue: {nullableInt.HasValue}");

        nullableInt = 100;
        Console.WriteLine($"Nullable int (100): {nullableInt}");
        Console.WriteLine($"HasValue: {nullableInt.HasValue}");
        Console.WriteLine($"Value: {nullableInt.Value}");

        Console.WriteLine("\n1f. Попытка изменить тип var:");
        var varExample = 10;
        Console.WriteLine($"var = {varExample}, тип: {varExample.GetType()}");
        // varExample = "строка"; // Эта строка вызовет ошибку компиляции

        Console.WriteLine("\n2a. Строковые литералы:");
        string literal1 = "Привет";
        string literal2 = "Привет";
        string literal3 = "привет";

        Console.WriteLine($"literal1 == literal2: {literal1 == literal2}");
        Console.WriteLine($"literal1 == literal3: {literal1 == literal3}");
        Console.WriteLine($"ReferenceEquals(literal1, literal2): {ReferenceEquals(literal1, literal2)}");

        
        Console.WriteLine("\n2b. Операции со строками:");
        string str1 = "Программирование";
        string str2 = " на языке";
        string str3 = " C#";

        
        string concatenated = str1 + str2 + str3;
        Console.WriteLine($"Сцепление: {concatenated}");

        
        string copied = string.Copy(str1);
        Console.WriteLine($"Копирование: {copied}");

        
        string substring = str1.Substring(0, 8);
        Console.WriteLine($"Подстрока: {substring}");

        
        string[] words = concatenated.Split(' ');
        Console.WriteLine($"Разделение на слова: [{string.Join(", ", words)}]");

        
        string inserted = str1.Insert(5, "ное ");
        Console.WriteLine($"Вставка: {inserted}");

        
        string removed = str1.Remove(8, 4);
        Console.WriteLine($"Удаление: {removed}");

        
        string name = "Арсений";
        int age = 18;
        string interpolated = $"Меня зовут {name}, мне {age} лет";
        Console.WriteLine($"Интерполирование: {interpolated}");

        
        Console.WriteLine("\n2c. Пустая и null строка:");
        string emptyString = "";
        string nullString = null;

        Console.WriteLine($"string.IsNullOrEmpty(emptyString): {string.IsNullOrEmpty(emptyString)}");
        Console.WriteLine($"string.IsNullOrEmpty(nullString): {string.IsNullOrEmpty(nullString)}");
        Console.WriteLine($"string.IsNullOrWhiteSpace(\"   \"): {string.IsNullOrWhiteSpace("   ")}");

        
        Console.WriteLine("\n2d. StringBuilder:");
        StringBuilder sb = new StringBuilder("Начальная строка");
        Console.WriteLine($"Исходная строка: {sb}");

        sb.Remove(0, 15); 
        Console.WriteLine($"После удаления: {sb}");

        sb.Insert(0, "бебе "); 
        Console.WriteLine($"После вставки в начало: {sb}");

        sb.Append(" ОООО"); 
        Console.WriteLine($"После добавления в конец: {sb}");

        int[,] matrix = {
            {1, 2, 3, 4},
            {5, 6, 7, 8},
            {9, 10, 11, 12}
        };
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }
            Console.WriteLine();
        }
        string[] stringArray = { "1 строка", "2 строка", "3 строка", "4 строка" };

        Console.WriteLine("Содержимое массива:");
        for (int i = 0; i < stringArray.Length; i++)
        {
            Console.WriteLine($"[{i}] {stringArray[i]}");
        }
        Console.WriteLine($"Длина массива: {stringArray.Length}");
        Console.Write("Позиция для изменения: ");
        if (int.TryParse(Console.ReadLine(), out int pos) && pos >= 0 && pos < stringArray.Length)
        {
            Console.Write("Введите новое значение: ");
            stringArray[pos] = Console.ReadLine();
            Console.WriteLine($"Новое значение [{pos}]: {stringArray[pos]}");
        }

        double[][] NerArray = new double[3][];
        NerArray[0] = new double[2];
        NerArray[1] = new double[3];
        NerArray[2] = new double[4];
        Console.WriteLine("Введите значения для ступенчатого массива:");
        for (int i = 0; i < NerArray.Length; i++)
        {
            Console.WriteLine($"Строка {i + 1} ({NerArray[i].Length} элементов):");
            for (int j = 0; j < NerArray[i].Length; j++)
            {
                Console.Write($"Элемент [{i}][{j}]: ");
                if (double.TryParse(Console.ReadLine(), out double value))
                {
                    NerArray[i][j] = value;
                }
            }
        }

        Console.WriteLine("Ступенчатый массив:");
        for (int i = 0; i < NerArray.Length; i++)
        {
            for (int j = 0; j < NerArray[i].Length; j++)
            {
                Console.Write($"{NerArray[i][j],8:F2}");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\n3d. Неявно типизированные переменные:");
        var iArray = new[] { 1, 2, 3, 4, 5 };
        var iString = "Неявно типизированная строка";

        Console.WriteLine($"Массив: [{string.Join(", ", iArray)}], тип: {iArray.GetType()}");
        Console.WriteLine($"Строка: {iString}, тип: {iString.GetType()}");


        var tuple = (42, "Hello", 'A', "World", 1234567890UL);

        
        Console.WriteLine($"Весь кортеж: {tuple}");
        Console.WriteLine($"Элементы 1, 3, 4: {tuple.Item1}, {tuple.Item3}, {tuple.Item4}");

        var (num, txt, sym, nm, bigNum) = tuple;
        Console.WriteLine($"Полная распаковка: {num}, {txt}, {sym}, {nm}, {bigNum}");

        var (num1, _, sym1, _, _) = tuple;
        Console.WriteLine($"Частичная распаковка: {num1}, {sym1}");

        (varExample, literal1, _, _, _) = tuple;
        Console.WriteLine($"В существующие переменные: {varExample},{literal1}");

        var tuple1 = (1, "test", 'A');
        var tuple2 = (1, "test", 'A');
        var tuple3 = (2, "test", 'A');

        Console.WriteLine($"tuple 1 == tuple 2 {tuple1 == tuple2}");
        Console.WriteLine($"tuple 2 == tuple 3 {tuple2 == tuple3}");



        int[] Arr = {1,2, 3, 4,5,52};
        string teststring = "Пример";

        var result = ProcessArrayAndString(Arr, teststring);
        Console.WriteLine($"Результат функции: max={result.max}, min={result.min}, sum={result.sum}, firstLetter='{result.firstLetter}'");

        Console.WriteLine("\nВызов функции с checked:");
        CheckedFunction();

        Console.WriteLine("\nВызов функции с unchecked:");
        UncheckedFunction();


    }
}
