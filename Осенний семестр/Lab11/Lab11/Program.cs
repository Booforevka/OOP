using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;

namespace ReflectionLab
{
 
    public static class Reflector
    {
        
        public static string GetAssemblyName(string className)
        {
            Type type = Type.GetType(className);
            if (type == null)
            {
 
                type = AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(a => a.GetTypes())
                    .FirstOrDefault(t => t.FullName == className || t.Name == className);
            }

            return type?.Assembly.GetName().Name ?? "Тип не найден";
        }

 
        public static bool HasPublicConstructors(string className)
        {
            Type type = GetTypeByName(className);
            if (type == null) return false;

            var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            return constructors.Length > 0;
        }

        
        public static IEnumerable<string> GetPublicMethods(string className)
        {
            Type type = GetTypeByName(className);
            if (type == null) return Enumerable.Empty<string>();

            return type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Select(m => $"{m.ReturnType.Name} {m.Name}({string.Join(", ", m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"))})");
        }

        
        public static IEnumerable<string> GetFieldsAndProperties(string className)
        {
            Type type = GetTypeByName(className);
            if (type == null) return Enumerable.Empty<string>();
            
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Select(f => $"Field: {f.FieldType.Name} {f.Name}");

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Select(p => $"Property: {p.PropertyType.Name} {p.Name}");

            return fields.Concat(properties);
        }

        
        public static IEnumerable<string> GetImplementedInterfaces(string className)
        {
            Type type = GetTypeByName(className);
            if (type == null) return Enumerable.Empty<string>();

            return type.GetInterfaces().Select(i => i.Name);
        }

        
        public static IEnumerable<string> GetMethodsByParameterType(string className, string parameterTypeName)
        {
            Type type = GetTypeByName(className);
            if (type == null) return Enumerable.Empty<string>();

            return type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Where(m => m.GetParameters().Any(p => p.ParameterType.Name == parameterTypeName || p.ParameterType.FullName == parameterTypeName))
                .Select(m => m.Name);
        }

        
        public static object Invoke(object obj, string methodName, string parametersFilePath)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            Type type = obj.GetType();
            MethodInfo method = type.GetMethod(methodName);

            if (method == null)
                throw new InvalidOperationException($"Метод {methodName} не найден в классе {type.Name}");

            var parameters = method.GetParameters();
            object[] paramValues = new object[parameters.Length];

            if (File.Exists(parametersFilePath))
            {
                var lines = File.ReadAllLines(parametersFilePath);
                for (int i = 0; i < parameters.Length && i < lines.Length; i++)
                {
                    paramValues[i] = Convert.ChangeType(lines[i], parameters[i].ParameterType);
                }
            }
            else
            {
                
                paramValues = GenerateParameters(parameters);
            }

            return method.Invoke(obj, paramValues);
        }

        
        public static object Invoke(object obj, string methodName, object[] parameters)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));

            Type type = obj.GetType();
            MethodInfo method = type.GetMethod(methodName);

            if (method == null)
                throw new InvalidOperationException($"Метод {methodName} не найден");

            return method.Invoke(obj, parameters);
        }

        
        public static T Create<T>() where T : class
        {
            Type type = typeof(T);
            var constructor = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance).FirstOrDefault();

            if (constructor == null)
                throw new InvalidOperationException($"Не найден публичный конструктор для типа {type.Name}");

            var parameters = constructor.GetParameters();
            object[] paramValues = GenerateParameters(parameters);

            return (T)constructor.Invoke(paramValues);
        }

        
        public static object Create(string className)
        {
            Type type = GetTypeByName(className);
            if (type == null)
                throw new InvalidOperationException($"Тип {className} не найден");

            var constructor = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance).FirstOrDefault();

            if (constructor == null)
                throw new InvalidOperationException($"Не найден публичный конструктор для типа {type.Name}");

            var parameters = constructor.GetParameters();
            object[] paramValues = GenerateParameters(parameters);

            return constructor.Invoke(paramValues);
        }

        
        public static void SaveToJson(string className, string filePath)
        {
            var info = new
            {
                ClassName = className,
                AssemblyName = GetAssemblyName(className),
                HasPublicConstructors = HasPublicConstructors(className),
                PublicMethods = GetPublicMethods(className),
                FieldsAndProperties = GetFieldsAndProperties(className),
                Interfaces = GetImplementedInterfaces(className)
            };

            var json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        
        private static Type GetTypeByName(string className)
        {
            Type type = Type.GetType(className);
            if (type != null) return type;

            return AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .FirstOrDefault(t => t.FullName == className || t.Name == className);
        }

        private static object[] GenerateParameters(ParameterInfo[] parameters)
        {
            object[] values = new object[parameters.Length];
            Random rand = new Random();

            for (int i = 0; i < parameters.Length; i++)
            {
                Type paramType = parameters[i].ParameterType;

                if (paramType == typeof(int))
                    values[i] = rand.Next(1, 100);
                else if (paramType == typeof(double))
                    values[i] = rand.NextDouble() * 100;
                else if (paramType == typeof(string))
                    values[i] = $"Generated_{rand.Next(1000)}";
                else if (paramType == typeof(bool))
                    values[i] = rand.Next(2) == 1;
                else if (paramType == typeof(DateTime))
                    values[i] = DateTime.Now.AddDays(rand.Next(-365, 365));
                else
                    values[i] = paramType.IsValueType ? Activator.CreateInstance(paramType) : null;
            }

            return values;
        }
    }

    
    public class Student : IComparable<Student>
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double GPA { get; set; }

        public Student() { }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public Student(string name, int age, double gpa)
        {
            Name = name;
            Age = age;
            GPA = gpa;
        }

        public void Study(string subject)
        {
            Console.WriteLine($"{Name} изучает {subject}");
        }

        public double CalculateAverageGrade(int courses)
        {
            return GPA / courses;
        }

        public string GetInfo()
        {
            return $"Студент: {Name}, Возраст: {Age}, Средний балл: {GPA}";
        }

        public int CompareTo(Student other)
        {
            return GPA.CompareTo(other.GPA);
        }

        public override string ToString()
        {
            return GetInfo();
        }
    }

    public class Book
    {
        public string Title;
        public string Author { get; set; }
        public int Pages { get; set; }
        public decimal Price { get; set; }

        public Book() { }

        public Book(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        public void Read()
        {
            Console.WriteLine($"Читаю книгу: {Title}");
        }

        public int CalculateReadingTime(int pagesPerHour)
        {
            return Pages / pagesPerHour;
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            

            
            TestReflector("ReflectionLab.Student");
            

            
            TestReflector("ReflectionLab.Book");
            

            
            TestReflector("System.String");
            

            
            DemonstrateInvoke();
            

            
            DemonstrateCreate();
            
            
        }

        static void TestReflector(string className)
        {
            Console.WriteLine($"Исследование класса: {className}\n");

            
            Console.WriteLine($"1. Сборка: {Reflector.GetAssemblyName(className)}");

            
            Console.WriteLine($"2. Есть публичные конструкторы: {Reflector.HasPublicConstructors(className)}");

            
            Console.WriteLine("\n3. Публичные методы:");
            foreach (var method in Reflector.GetPublicMethods(className).Take(10))
            {
                Console.WriteLine($"   {method}");
            }

            
            Console.WriteLine("\n4. Поля и свойства:");
            foreach (var member in Reflector.GetFieldsAndProperties(className))
            {
                Console.WriteLine($"   {member}");
            }

            
            Console.WriteLine("\n5. Реализованные интерфейсы:");
            var interfaces = Reflector.GetImplementedInterfaces(className).ToList();
            if (interfaces.Any())
            {
                foreach (var iface in interfaces)
                {
                    Console.WriteLine($"   {iface}");
                }
            }
            else
            {
                Console.WriteLine("   Интерфейсы не реализованы");
            }

            
            Console.WriteLine("\n6. Методы с параметром типа String:");
            foreach (var method in Reflector.GetMethodsByParameterType(className, "String").Take(5))
            {
                Console.WriteLine($"   {method}");
            }

            
            string jsonPath = $"{className.Replace(".", "_")}_info.json";
            Reflector.SaveToJson(className, jsonPath);
            Console.WriteLine($"\n7. Информация сохранена в файл: {jsonPath}");
        }

        static void DemonstrateInvoke()
        {
            Console.WriteLine("ДЕМОНСТРАЦИЯ МЕТОДА INVOKE:\n");

            
            var student = new Student("Иван", 20, 4.5);

            
            Console.WriteLine("Вызов метода Study:");
            Reflector.Invoke(student, "Study", new object[] { "Математика" });

            Console.WriteLine("\nВызов метода CalculateAverageGrade:");
            var result = Reflector.Invoke(student, "CalculateAverageGrade", new object[] { 5 });
            Console.WriteLine($"Результат: {result}");

            Console.WriteLine("\nВызов метода GetInfo:");
            var info = Reflector.Invoke(student, "GetInfo", new object[] { });
            Console.WriteLine($"Результат: {info}");
        }

        static void DemonstrateCreate()
        {
            Console.WriteLine("ДЕМОНСТРАЦИЯ МЕТОДА CREATE:\n");

            
            Console.WriteLine("1. Создание объекта Student через Create<T>():");
            var student = Reflector.Create<Student>();
            Console.WriteLine($"   Создан объект: {student.GetType().Name}");

            
            Console.WriteLine("\n2. Создание объекта Book через Create(string):");
            var book = Reflector.Create("ReflectionLab.Book");
            Console.WriteLine($"   Создан объект: {book.GetType().Name}");

            
            Console.WriteLine("\n3. Создание объекта List<int>:");
            var list = Reflector.Create<List<int>>();
            Console.WriteLine($"   Создан объект: {list.GetType().Name}");
        }
    }
}