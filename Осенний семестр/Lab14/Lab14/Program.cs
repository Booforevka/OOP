using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace ThreadsLab
{
    class Program
    {
        private static object lockObject = new object();
        private static int sharedCounter = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nЛАБОРАТОРНАЯ РАБОТА: РАБОТА С ПОТОКАМИ ");
                Console.WriteLine("1. Информация о процессах");
                Console.WriteLine("2. Исследование доменов приложения");
                Console.WriteLine("3. Вычисление простых чисел в отдельном потоке");
                Console.WriteLine("4. Два потока: четные и нечетные числа");
                Console.WriteLine("5. Задача на основе Timer");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите задание: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1_ProcessInfo();
                        break;
                    case "2":
                        Task2_AppDomainInfo();
                        break;
                    case "3":
                        Task3_PrimeNumbers();
                        break;
                    case "4":
                        Task4_EvenOddThreads();
                        break;
                    case "5":
                        Task5_TimerTask();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        
        static void Task1_ProcessInfo()
        {
           

            string fileName = "processes.txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                Process[] processes = Process.GetProcesses();

                Console.WriteLine($"Всего процессов: {processes.Length}\n");
                writer.WriteLine($"Всего процессов: {processes.Length}\n");
                writer.WriteLine(new string('=', 100));

                int count = 0;
                foreach (Process process in processes.OrderBy(p => p.Id))
                {
                    try
                    {
                        string info = $"ID: {process.Id,-8} | " +
                                    $"Имя: {process.ProcessName,-30} | " +
                                    $"Приоритет: {process.BasePriority,-3} | " +
                                    $"Время старта: {(process.StartTime.ToString("HH:mm:ss") ?? "N/A"),-10} | " +
                                    $"CPU время: {process.TotalProcessorTime.ToString(@"hh\:mm\:ss")}";

                        if (count < 20) 
                        {
                            Console.WriteLine(info);
                        }
                        writer.WriteLine(info);
                        count++;
                    }
                    catch
                    {
                        
                    }
                }
            }

            Console.WriteLine($"\n(Показаны первые 20 процессов, полный список в файле {fileName})");
        }

        
        static void Task2_AppDomainInfo()
        {
            

            
            AppDomain currentDomain = AppDomain.CurrentDomain;

            Console.WriteLine("ИНФОРМАЦИЯ О ТЕКУЩЕМ ДОМЕНЕ:");
            Console.WriteLine($"Имя домена: {currentDomain.FriendlyName}");
            Console.WriteLine($"Базовая директория: {currentDomain.BaseDirectory}");
            Console.WriteLine($"ID домена: {currentDomain.Id}");

            Console.WriteLine("\nКОНФИГУРАЦИЯ:");
            Console.WriteLine($"Конфигурационный файл: {currentDomain.SetupInformation.ConfigurationFile ?? "Не задан"}");
            Console.WriteLine($"Application Base: {currentDomain.SetupInformation.ApplicationBase}");

            Console.WriteLine("\nЗАГРУЖЕННЫЕ СБОРКИ:");
            Assembly[] assemblies = currentDomain.GetAssemblies();
            int count = 0;
            foreach (Assembly assembly in assemblies)
            {
                Console.WriteLine($"  {++count}. {assembly.GetName().Name} (версия: {assembly.GetName().Version})");
                if (count >= 10) 
                {
                    Console.WriteLine($"  ... и еще {assemblies.Length - count} сборок");
                    break;
                }
            }

            
            Console.WriteLine("\n[ПРИМЕЧАНИЕ] В .NET Core/.NET 5+ создание новых AppDomain не поддерживается.");
            Console.WriteLine("Эта функциональность была заменена на AssemblyLoadContext.");
        }

        
        static void Task3_PrimeNumbers()
        {
            

            Console.Write("Введите максимальное число n: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 2)
            {
                Console.WriteLine("Некорректное значение!");
                return;
            }

            Thread primeThread = new Thread(() => CalculatePrimes(n));
            primeThread.Name = "PrimeCalculator";
            primeThread.Priority = ThreadPriority.Normal;

            Console.WriteLine("\nИНФОРМАЦИЯ О ПОТОКЕ:");
            Console.WriteLine($"Имя: {primeThread.Name}");
            Console.WriteLine($"Приоритет: {primeThread.Priority}");
            Console.WriteLine($"Статус: {primeThread.ThreadState}");
            Console.WriteLine($"ID: {primeThread.ManagedThreadId}");
            Console.WriteLine($"Фоновый: {primeThread.IsBackground}");

            Console.WriteLine("\nЗапуск потока...");
            primeThread.Start();

            
            Thread.Sleep(1000);

            Console.WriteLine($"\nСтатус во время выполнения: {primeThread.ThreadState}");

            
            primeThread.Join();

            Console.WriteLine($"\nПоток завершен. Финальный статус: {primeThread.ThreadState}");
        }

        static void CalculatePrimes(int n)
        {
            string fileName = "primes.txt";
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                Console.WriteLine("\nПростые числа:");
                writer.WriteLine($"Простые числа от 1 до {n}:");

                int count = 0;
                for (int num = 2; num <= n; num++)
                {
                    if (IsPrime(num))
                    {
                        Console.Write($"{num} ");
                        writer.Write($"{num} ");
                        count++;

                        if (count % 10 == 0)
                        {
                            Console.WriteLine();
                            writer.WriteLine();
                        }

                        Thread.Sleep(50); 
                    }
                }

                Console.WriteLine($"\n\nНайдено простых чисел: {count}");
                writer.WriteLine($"\n\nНайдено простых чисел: {count}");
            }
        }

        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        
        static void Task4_EvenOddThreads()
        {
            

            Console.Write("Введите максимальное число n: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 1)
            {
                Console.WriteLine("Некорректное значение!");
                return;
            }

            Console.WriteLine("\nВыберите режим:");
            Console.WriteLine("1. Без синхронизации (разные приоритеты)");
            Console.WriteLine("2. Сначала четные, потом нечетные");
            Console.WriteLine("3. Последовательно четное-нечетное");
            Console.Write("Режим: ");

            string mode = Console.ReadLine();

            switch (mode)
            {
                case "1":
                    Mode1_NoPriority(n);
                    break;
                case "2":
                    Mode2_EvenThenOdd(n);
                    break;
                case "3":
                    Mode3_Alternating(n);
                    break;
                default:
                    Console.WriteLine("Неверный режим!");
                    break;
            }
        }

        static void Mode1_NoPriority(int n)
        {
            string fileName = "numbers_mode1.txt";
            File.WriteAllText(fileName, "");

            Thread evenThread = new Thread(() => WriteEvenNumbers(n, fileName));
            Thread oddThread = new Thread(() => WriteOddNumbers(n, fileName));

            evenThread.Name = "EvenThread";
            oddThread.Name = "OddThread";

            
            evenThread.Priority = ThreadPriority.Highest;
            oddThread.Priority = ThreadPriority.Lowest;

            Console.WriteLine($"Приоритет четных: {evenThread.Priority}");
            Console.WriteLine($"Приоритет нечетных: {oddThread.Priority}");

            evenThread.Start();
            oddThread.Start();

            evenThread.Join();
            oddThread.Join();

            Console.WriteLine($"\nРезультат записан в {fileName}");
        }

        static void WriteEvenNumbers(int n, string fileName)
        {
            for (int i = 2; i <= n; i += 2)
            {
                lock (lockObject)
                {
                    Console.Write($"{i} ");
                    File.AppendAllText(fileName, $"{i} ");
                }
                Thread.Sleep(100);
            }
        }

        static void WriteOddNumbers(int n, string fileName)
        {
            for (int i = 1; i <= n; i += 2)
            {
                lock (lockObject)
                {
                    Console.Write($"{i} ");
                    File.AppendAllText(fileName, $"{i} ");
                }
                Thread.Sleep(150);
            }
        }

        static void Mode2_EvenThenOdd(int n)
        {
            string fileName = "numbers_mode2.txt";
            File.WriteAllText(fileName, "");

            ManualResetEvent evenDone = new ManualResetEvent(false);

            Thread evenThread = new Thread(() =>
            {
                Console.WriteLine("Четные числа:");
                for (int i = 2; i <= n; i += 2)
                {
                    Console.Write($"{i} ");
                    File.AppendAllText(fileName, $"{i} ");
                    Thread.Sleep(50);
                }
                Console.WriteLine("\n");
                evenDone.Set();
            });

            Thread oddThread = new Thread(() =>
            {
                evenDone.WaitOne(); 
                Console.WriteLine("Нечетные числа:");
                for (int i = 1; i <= n; i += 2)
                {
                    Console.Write($"{i} ");
                    File.AppendAllText(fileName, $"{i} ");
                    Thread.Sleep(50);
                }
                Console.WriteLine();
            });

            evenThread.Start();
            oddThread.Start();

            evenThread.Join();
            oddThread.Join();

            Console.WriteLine($"\nРезультат записан в {fileName}");
        }

        static void Mode3_Alternating(int n)
        {
            string fileName = "numbers_mode3.txt";
            File.WriteAllText(fileName, "");

            AutoResetEvent evenEvent = new AutoResetEvent(true);
            AutoResetEvent oddEvent = new AutoResetEvent(false);

            Thread evenThread = new Thread(() =>
            {
                for (int i = 2; i <= n; i += 2)
                {
                    evenEvent.WaitOne();
                    Console.Write($"{i} ");
                    File.AppendAllText(fileName, $"{i} ");
                    Thread.Sleep(100);
                    oddEvent.Set();
                }
            });

            Thread oddThread = new Thread(() =>
            {
                for (int i = 1; i <= n; i += 2)
                {
                    oddEvent.WaitOne();
                    Console.Write($"{i} ");
                    File.AppendAllText(fileName, $"{i} ");
                    Thread.Sleep(100);
                    evenEvent.Set();
                }
            });

            evenThread.Start();
            oddThread.Start();

            evenThread.Join();
            oddThread.Join();

            Console.WriteLine($"\n\nРезультат записан в {fileName}");
        }

        
        static void Task5_TimerTask()
        {
            
            Console.WriteLine("Таймер будет выводить текущее время каждые 2 секунды");
            Console.WriteLine("Нажмите Enter для остановки...\n");

            int counter = 0;
            System.Threading.Timer timer = new System.Threading.Timer(
                callback: (state) =>
                {
                    counter++;
                    DateTime now = DateTime.Now;
                    string message = $"[{counter}] Текущее время: {now:HH:mm:ss} | " +
                                   $"Поток ID: {Thread.CurrentThread.ManagedThreadId}";
                    Console.WriteLine(message);

                    
                    File.AppendAllText("timer_log.txt", message + Environment.NewLine);
                },
                state: null,
                dueTime: 0,
                period: 2000
            );

            Console.ReadLine();

            timer.Dispose();
            Console.WriteLine("\nТаймер остановлен. Лог сохранен в timer_log.txt");
        }
    }
}