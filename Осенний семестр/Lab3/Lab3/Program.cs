using System;
using System.Collections.Generic;
using System.Linq;

namespace ListClassTask
{
    public class Production
    {
        public int Id { get; set; }
        public string OrganizationName { get; set; }

        public Production(int id, string organizationName)
        {
            Id = id;
            OrganizationName = organizationName;
        }

        public override string ToString()
        {
            return $"Production [Id: {Id}, Organization: {OrganizationName}]";
        }
    }

    
    public class MyList
    {
        private List<int> items;
        public Production ProductionInfo { get; set; }

        public class Developer
        {
            public string FullName { get; set; }
            public int Id { get; set; }
            public string Department { get; set; }

            public Developer(string fullName, int id, string department)
            {
                FullName = fullName;
                Id = id;
                Department = department;
            }

            public override string ToString()
            {
                return $"Developer [Name: {FullName}, Id: {Id}, Department: {Department}]";
            }
        }

        public Developer DeveloperInfo { get; set; }

        public MyList()
        {
            items = new List<int>();
            ProductionInfo = new Production(1, "Default Organization");
            DeveloperInfo = new Developer("Default Developer", 1, "IT");
        }

        public MyList(params int[] elements)
        {
            items = new List<int>(elements);
            ProductionInfo = new Production(1, "Default Organization");
            DeveloperInfo = new Developer("Default Developer", 1, "IT");
        }

        public MyList(List<int> list)
        {
            items = new List<int>(list);
            ProductionInfo = new Production(1, "Default Organization");
            DeveloperInfo = new Developer("Default Developer", 1, "IT");
        }

        
        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Count)
                    throw new IndexOutOfRangeException("Индекс вне диапазона");
                return items[index];
            }
            set
            {
                if (index < 0 || index >= items.Count)
                    throw new IndexOutOfRangeException("Индекс вне диапазона");
                items[index] = value;
            }
        }

        
        public int Count => items.Count;

        
        public static MyList operator +(MyList list, int item)
        {
            list.items.Add(item);
            return list;
        }

        
        public static MyList operator --(MyList list)
        {
            if (list.items.Count > 0)
                list.items.RemoveAt(list.items.Count - 1);
            return list;
        }

        
        public static bool operator !=(MyList list1, MyList list2)
        {
            return !(list1 == list2);
        }

        
        public static bool operator ==(MyList list1, MyList list2)
        {
            if (ReferenceEquals(list1, list2)) return true;
            if (list1 is null || list2 is null) return false;
            if (list1.Count != list2.Count) return false;

            for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i] != list2[i])
                    return false;
            }
            return true;
        }

        
        public static bool operator true(MyList list)
        {
            return list.IsOrdered();
        }

        
        public static bool operator false(MyList list)
        {
            return !list.IsOrdered();
        }

        
        private bool IsOrdered()
        {
            if (items.Count <= 1) return true;

            for (int i = 0; i < items.Count - 1; i++)
            {
                if (items[i] > items[i + 1])
                    return false;
            }
            return true;
        }

        
        public override bool Equals(object obj)
        {
            if (obj is MyList other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return items.GetHashCode();
        }

        
        public override string ToString()
        {
            return $"[{string.Join(", ", items)}]";
        }

        
        public List<int> GetItems()
        {
            return new List<int>(items);
        }
    }

    
    public static class StatisticOperation
    {
        
        public static int Sum(MyList list)
        {
            int sum = 0;
            for (int i = 0; i < list.Count; i++)
            {
                sum += list[i];
            }
            return sum;
        }

        
        public static int Difference(MyList list)
        {
            if (list.Count == 0)
                throw new InvalidOperationException("Список пуст");

            int max = list[0];
            int min = list[0];

            for (int i = 1; i < list.Count; i++)
            {
                if (list[i] > max) max = list[i];
                if (list[i] < min) min = list[i];
            }

            return max - min;
        }

        
        public static int CountElements(MyList list)
        {
            return list.Count;
        }

        
        public static int CountWords(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            return str.Split(new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries).Length;
        }

        
        public static bool HasZeroElements(this MyList list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == 0)
                    return true;
            }
            return false;
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ТЕСТИРОВАНИЕ КЛАССА MyList ===\n");

            
            Console.WriteLine("1. Создание списков:");
            MyList list1 = new MyList(1, 2, 3, 4, 5);
            MyList list2 = new MyList(10, 20, 30);
            MyList list3 = new MyList();
            Console.WriteLine($"list1: {list1}");
            Console.WriteLine($"list2: {list2}");
            Console.WriteLine($"list3: {list3}");

            
            Console.WriteLine("\n2. Информация о Production:");
            list1.ProductionInfo = new Production(101, "FIT BSTU");
            Console.WriteLine(list1.ProductionInfo);         
            
            Console.WriteLine("\n3. Информация о Developer:");
            list1.DeveloperInfo = new MyList.Developer("Носович Арсений Иванович", 2025, "Backend");
            Console.WriteLine(list1.DeveloperInfo);

            Console.WriteLine("\n4. Тестирование индексатора:");
            Console.WriteLine($"list1[0] = {list1[0]}");
            Console.WriteLine($"list1[2] = {list1[2]}");
            list1[2] = 100;
            Console.WriteLine($"После изменения list1[2] = 100: {list1}");

            
            Console.WriteLine("\n5. Тестирование оператора + (добавление):");
            Console.WriteLine($"До добавления: {list1}");
            list1 = list1 + 50;
            list1 = list1 + 60;
            Console.WriteLine($"После добавления 50 и 60: {list1}");

            
            Console.WriteLine("\n6. Тестирование оператора -- (удаление):");
            Console.WriteLine($"До удаления: {list1}");
            list1--;
            Console.WriteLine($"После удаления одного элемента: {list1}");

            
            Console.WriteLine("\n7. Тестирование оператора != (неравенство):");
            MyList list4 = new MyList(1, 2, 100, 4, 5, 50);
            Console.WriteLine($"list1: {list1}");
            Console.WriteLine($"list2: {list2}");
            Console.WriteLine($"list4: {list4}");
            Console.WriteLine($"list1 != list2: {list1 != list2}");
            Console.WriteLine($"list1 != list4: {list1 != list4}");

            
            Console.WriteLine("\n8. Тестирование оператора true (упорядоченность):");
            MyList orderedList = new MyList(1, 2, 3, 4, 5);
            MyList unorderedList = new MyList(5, 2, 8, 1, 3);
            Console.WriteLine($"orderedList: {orderedList}");
            Console.WriteLine($"Упорядочен: {(orderedList ? "Да" : "Нет")}");
            Console.WriteLine($"unorderedList: {unorderedList}");
            Console.WriteLine($"Упорядочен: {(unorderedList ? "Да" : "Нет")}");

            
            Console.WriteLine("\n9. Тестирование StatisticOperation:");
            Console.WriteLine($"Список: {orderedList}");
            Console.WriteLine($"Сумма элементов: {StatisticOperation.Sum(orderedList)}");
            Console.WriteLine($"Разница (макс - мин): {StatisticOperation.Difference(orderedList)}");
            Console.WriteLine($"Количество элементов: {StatisticOperation.CountElements(orderedList)}");

            
            Console.WriteLine("\n10. Тестирование метода расширения CountWords для string:");
            string testString = "Это пример строки для подсчета слов";
            Console.WriteLine($"Строка: '{testString}'");
            Console.WriteLine($"Количество слов: {testString.CountWords()}");

            
            Console.WriteLine("\n11. Тестирование метода расширения HasZeroElements для MyList:");
            MyList listWithZero = new MyList(1, 0, 3, 4);
            MyList listWithoutZero = new MyList(1, 2, 3, 4);
            Console.WriteLine($"Список с нулем: {listWithZero}");
            Console.WriteLine($"Содержит нулевые элементы: {listWithZero.HasZeroElements()}");
            Console.WriteLine($"Список без нуля: {listWithoutZero}");
            Console.WriteLine($"Содержит нулевые элементы: {listWithoutZero.HasZeroElements()}");
            Console.ReadKey();
        }
    }
}