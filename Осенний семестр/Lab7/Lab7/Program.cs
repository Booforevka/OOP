using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.Json;

namespace GenericCollectionTask
{
    
    public interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        void View();
    }

    
    public class Production
    {
        public int Id { get; set; }
        public string OrganizationName { get; set; }

        public Production() { }

        public Production(int id, string organizationName)
        {
            Id = id;
            OrganizationName = organizationName;
        }

        public override string ToString()
        {
            return $"Production [Id: {Id}, Organization: {OrganizationName}]";
        }

        public override bool Equals(object obj)
        {
            if (obj is Production other)
                return Id == other.Id && OrganizationName == other.OrganizationName;
            return false;
        }

    }

    public class Developer
    {
        public string FullName { get; set; }
        public int Id { get; set; }
        public string Department { get; set; }

        public Developer() { }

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

        public override bool Equals(object obj)
        {
            if (obj is Developer other)
                return Id == other.Id && FullName == other.FullName && Department == other.Department;
            return false;
        }

    }

    
    public class CollectionType<T> : IRepository<T> where T : class
    {
        private List<T> items;
        public Production ProductionInfo { get; set; }
        public Developer DeveloperInfo { get; set; }

        // Конструкторы
        public CollectionType()
        {
            items = new List<T>();
            ProductionInfo = new Production(1, "Default Organization");
            DeveloperInfo = new Developer("Default Developer", 1, "IT");
        }

        public CollectionType(params T[] elements)
        {
            items = new List<T>(elements);
            ProductionInfo = new Production(1, "Default Organization");
            DeveloperInfo = new Developer("Default Developer", 1, "IT");
        }

        public CollectionType(List<T> list)
        {
            items = new List<T>(list);
            ProductionInfo = new Production(1, "Default Organization");
            DeveloperInfo = new Developer("Default Developer", 1, "IT");
        }

        
        public T this[int index]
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

        
        public void Add(T item)
        {
            try
            {
                if (item == null)
                    throw new ArgumentNullException(nameof(item), "Элемент не может быть null");

                items.Add(item);
                Console.WriteLine($"Элемент успешно добавлен: {item}");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при добавлении: {ex.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Операция добавления завершена.");
            }
        }

        public void Remove(T item)
        {
            try
            {
                if (item == null)
                    throw new ArgumentNullException(nameof(item), "Элемент не может быть null");

                bool removed = items.Remove(item);
                if (removed)
                    Console.WriteLine($"Элемент успешно удален: {item}");
                else
                    Console.WriteLine($"Элемент не найден: {item}");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при удалении: {ex.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Операция удаления завершена.");
            }
        }

        public void View()
        {
            try
            {
                if (items.Count == 0)
                {
                    Console.WriteLine("Коллекция пуста.");
                    return;
                }

                Console.WriteLine("Содержимое коллекции:");
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"[{i}]: {items[i]}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при просмотре: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"Всего элементов: {items.Count}");
            }
        }

        
        public List<T> FindByPredicate(Predicate<T> predicate)
        {
            try
            {
                if (predicate == null)
                    throw new ArgumentNullException(nameof(predicate), "Предикат не может быть null");

                List<T> result = items.FindAll(predicate);
                Console.WriteLine($"Найдено элементов: {result.Count}");
                return result;
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске: {ex.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Операция поиска завершена.");
            }
        }

        
        public static CollectionType<T> operator +(CollectionType<T> collection, T item)
        {
            collection.items.Add(item);
            return collection;
        }

        public static CollectionType<T> operator --(CollectionType<T> collection)
        {
            if (collection.items.Count > 0)
                collection.items.RemoveAt(collection.items.Count - 1);
            return collection;
        }

        
        public void SaveToJsonFile(string filename)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true,Encoder= System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                string jsonString = JsonSerializer.Serialize(items, options);
                File.WriteAllText(filename, jsonString);
                Console.WriteLine($"Коллекция успешно сохранена в файл: {filename}");
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Ошибка при сохранении в файл: {ex.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Операция сохранения завершена.");
            }
        }

        public void LoadFromJsonFile(string filename)
        {
            try
            {
                if (!File.Exists(filename))
                    throw new FileNotFoundException($"Файл не найден: {filename}");

                string jsonString = File.ReadAllText(filename);
                var loadedItems = JsonSerializer.Deserialize<List<T>>(jsonString);

                if (loadedItems != null)
                {
                    items = loadedItems;
                    Console.WriteLine($"Коллекция успешно загружена из файла: {filename}");
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке из файла: {ex.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Операция загрузки завершена.");
            }
        }

        
        public override string ToString()
        {
            return $"[{string.Join(", ", items)}]";
        }

        public List<T> GetItems()
        {
            return new List<T>(items);
        }
    }

    
    public static class StatisticOperation
    {
        
        public static int Sum<T>(CollectionType<T> collection) where T : class
        {
            int sum = 0;
            try
            {
                for (int i = 0; i < collection.Count; i++)
                {
                    
                    if (collection[i] is int value)
                        sum += value;
                }
                return sum;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при подсчете суммы: {ex.Message}");
                throw;
            }
            finally
            {
                Console.WriteLine("Операция подсчета суммы завершена.");
            }
        }

        public static int CountElements<T>(CollectionType<T> collection) where T : class
        {
            return collection.Count;
        }

        
        public static int CountWords(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;

            return str.Split(new[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            

            
            Console.WriteLine("ТЕСТ 1: Работа со стандартными типами (string)");
             

            var stringCollection = new CollectionType<string>("С++", "JS", "C#", "Python");
            stringCollection.ProductionInfo = new Production(101, "FIT BSTU");
            stringCollection.DeveloperInfo = new Developer("Носович Арсений Иванович", 2025, "Backend");
            Console.WriteLine("\nИнформация о Production:");
            Console.WriteLine(stringCollection.ProductionInfo);

            Console.WriteLine("\nИнформация о Developer:");
            Console.WriteLine(stringCollection.DeveloperInfo);

            Console.WriteLine("\nСодержимое коллекции строк:");
            stringCollection.View();

            Console.WriteLine("\nДобавление элемента:");
            stringCollection.Add("Assembler");

            Console.WriteLine("\nПоиск строк длиной > 5 символов:");
            var foundStrings = stringCollection.FindByPredicate(s => s.Length > 5);
            foreach (var str in foundStrings)
            {
                Console.WriteLine($"  - {str}");
            }

            
            Console.WriteLine("ТЕСТ 2: Работа с пользовательским типом Production");
             

            var productionCollection = new CollectionType<Production>(
                new Production(1, "Microsoft"),
                new Production(2, "Google"),
                new Production(3, "Apple")
            );

            Console.WriteLine("\nСодержимое коллекции Production:");
            productionCollection.View();

            Console.WriteLine("\nДобавление нового Production:");
            productionCollection.Add(new Production(4, "Amazon"));

            Console.WriteLine("\nПоиск Production с Id > 2:");
            var foundProductions = productionCollection.FindByPredicate(p => p.Id > 2);
            foreach (var prod in foundProductions)
            {
                Console.WriteLine($"  - {prod}");
            }

            Console.WriteLine("\nУдаление элемента:");
            productionCollection.Remove(new Production(2, "Google"));

            Console.WriteLine("\nФинальное содержимое:");
            productionCollection.View();

           
            Console.WriteLine("ТЕСТ 3: Работа с пользовательским типом Developer");
             

            var developerCollection = new CollectionType<Developer>(
                new Developer("Иванов Иван", 32, "Frontend"),
                new Developer("Петров Петр", 53, "Backend"),
                new Developer("Сидорова Анна", 12, "DevOps")
            );

            Console.WriteLine("\nСодержимое коллекции Developer:");
            developerCollection.View();

            Console.WriteLine("\nДобавление нового Developer:");
            developerCollection.Add(new Developer("Смирнов Олег", 104, "QA"));
            Console.WriteLine("\nПоиск разработчиков из Backend:");
            var backendDevs = developerCollection.FindByPredicate(d => d.Department == "Backend");
            foreach (var dev in backendDevs)
            {
                Console.WriteLine($"  - {dev}");
            }

            
            Console.WriteLine("ТЕСТ 4: Сохранение и загрузка из JSON файла");
             

            string filename = "developers.json";
            Console.WriteLine($"\nСохранение коллекции в файл {filename}:");
            developerCollection.SaveToJsonFile(filename);

            Console.WriteLine($"\nСоздание новой коллекции и загрузка из файла {filename}:");
            var loadedCollection = new CollectionType<Developer>();
            loadedCollection.LoadFromJsonFile(filename);

            Console.WriteLine("\nЗагруженная коллекция:");
            loadedCollection.View();

            
            Console.WriteLine("ТЕСТ 5: Использование перегруженных операторов");
             

            var testCollection = new CollectionType<string>("A", "B", "C");
            Console.WriteLine("\nИсходная коллекция:");
            testCollection.View();

            testCollection = testCollection + "D";
            Console.WriteLine("\nПосле добавления через оператор +:");
            testCollection.View();

            testCollection--;
            Console.WriteLine("\nПосле удаления через оператор --:");
            testCollection.View();

            
            Console.WriteLine("ТЕСТ 6: Метод расширения для string");
             

            string testString = "Это пример строки для подсчета слов в обобщениях";
            Console.WriteLine($"\nСтрока: '{testString}'");
            Console.WriteLine($"Количество слов: {testString.CountWords()}");

             
            Console.WriteLine("ВСЕ ТЕСТЫ ЗАВЕРШЕНЫ");
             

            Console.ReadKey();
        }
    }
}