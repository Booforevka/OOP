using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TPL_Lab
{
    class Program
    {
        static async Task Main(string[] args)
        {
           
            Console.WriteLine("--- Задание 1: Поиск простых чисел (Решето Эратосфена) ---");
            Task1_PrimeNumbers();

            
            Console.WriteLine("\n--- Задание 2: Задача с CancellationToken ---");
            await Task2_CancellationToken();

            
            Console.WriteLine("\n--- Задание 3: Задачи с возвратом результата ---");
            await Task3_TasksWithResults();

            
            Console.WriteLine("\n--- Задание 4: Continuation Tasks ---");
            await Task4_ContinuationTasks();

            
            Console.WriteLine("\n--- Задание 5: Parallel.For и ForEach ---");
            Task5_ParallelLoops();

            
            Console.WriteLine("\n--- Задание 6: Parallel.Invoke ---");
            Task6_ParallelInvoke();

            
            Console.WriteLine("\n--- Задание 7: BlockingCollection (Склад) ---");
            await Task7_BlockingCollection();

            
            Console.WriteLine("\n--- Задание 8: Асинхронное выполнение с async/await ---");
            await Task8_AsyncAwait();

            Console.WriteLine("\n=== Лабораторная работа завершена ===");
        }

        
        static void Task1_PrimeNumbers()
        {
            int limit = 1000000;
            
            var task = Task.Run(() => SieveOfEratosthenes(limit));

            Console.WriteLine($"ID задачи: {task.Id}");
            Console.WriteLine($"Задача завершена? {task.IsCompleted}");
            Console.WriteLine($"Статус задачи: {task.Status}");

            var sw = Stopwatch.StartNew();
            var primes = task.Result;
            sw.Stop();

            Console.WriteLine($"Найдено простых чисел: {primes.Count()}");
            Console.WriteLine($"Время выполнения (параллельно): {sw.ElapsedMilliseconds} мс");
            Console.WriteLine($"Статус после завершения: {task.Status}");

            
            sw.Restart();
            var primesSeq = SieveOfEratosthenesSequential(limit);
            sw.Stop();
            Console.WriteLine($"Время выполнения (последовательно): {sw.ElapsedMilliseconds} мс");

            
            Console.WriteLine("\nДополнительные прогоны (параллельно):");
            for (int i = 0; i < 3; i++)
            {
                sw.Restart();
                Task.Run(() => SieveOfEratosthenes(limit)).Wait();
                sw.Stop();
                Console.WriteLine($"Прогон {i + 1}: {sw.ElapsedMilliseconds} мс");
            }
        }

        static int[] SieveOfEratosthenes(int limit)
        {
            bool[] isPrime = Enumerable.Repeat(true, limit + 1).ToArray();
            isPrime[0] = isPrime[1] = false;

            for (int i = 2; i * i <= limit; i++)
            {
                if (isPrime[i])
                {
                    for (int j = i * i; j <= limit; j += i)
                        isPrime[j] = false;
                }
            }

            return Enumerable.Range(2, limit - 1).Where(i => isPrime[i]).ToArray();
        }

        static int[] SieveOfEratosthenesSequential(int limit)
        {
            bool[] isPrime = Enumerable.Repeat(true, limit + 1).ToArray();

            isPrime[0] = isPrime[1] = false;

            for (int i = 2; i * i <= limit; i++)
            {
                if (isPrime[i])
                {
                    for (int j = i * i; j <= limit; j += i)
                        isPrime[j] = false;
                }
            }

            return Enumerable.Range(2, limit - 1).Where(i => isPrime[i]).ToArray();
        }

        
        static async Task Task2_CancellationToken()
        {
            var cts = new CancellationTokenSource();

            var task = Task.Run(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        Console.WriteLine("Задача отменена!");
                        cts.Token.ThrowIfCancellationRequested();
                    }

                    Thread.Sleep(50);
                    Console.WriteLine($"Итерация {i}");

                    if (i == 10)
                    {
                        Console.WriteLine("Отменяем задачу...");
                        cts.Cancel();
                    }
                }
            }, cts.Token);

            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Обработано исключение OperationCanceledException");
            }

            Console.WriteLine($"Статус задачи: {task.Status}");
        }

        
        static async Task Task3_TasksWithResults()
        {
            
            var task1 = Task.Run(() =>
            {
                Thread.Sleep(500);
                Console.WriteLine("Задача 1: вычисляем a = 10");
                return 10;
            });

            var task2 = Task.Run(() =>
            {
                Thread.Sleep(300);
                Console.WriteLine("Задача 2: вычисляем b = 20");
                return 20;
            });

            var task3 = Task.Run(() =>
            {
                Thread.Sleep(400);
                Console.WriteLine("Задача 3: вычисляем c = 5");
                return 5;
            });

            
            await Task.WhenAll(task1, task2, task3);

            
            var task4 = Task.Run(() =>
            {
                int a = task1.Result;
                int b = task2.Result;
                int c = task3.Result;
                int result = (a + b) * c; 
                Console.WriteLine($"Задача 4: результат формулы (a+b)*c = ({a}+{b})*{c} = {result}");
                return result;
            });

            int finalResult = await task4;
            Console.WriteLine($"Итоговый результат: {finalResult}");
        }

        
        static async Task Task4_ContinuationTasks()
        {
            Console.WriteLine("Вариант 1: ContinueWith");

            var task1 = Task.Run(() =>
            {
                Thread.Sleep(500);
                Console.WriteLine("Задача 1 завершена");
                return 100;
            });

            var task2 = Task.Run(() =>
            {
                Thread.Sleep(300);
                Console.WriteLine("Задача 2 завершена");
                return 200;
            });


            var continuation = Task.WhenAll(task1, task2).ContinueWith(tasks =>
            {
                int sum = task1.Result + task2.Result;
                Console.WriteLine($"Продолжение (ContinueWith): сумма = {sum}");
                return sum;
            });

            await continuation;

            Console.WriteLine("\nВариант 2: GetAwaiter() и GetResult()");

            var task3 = Task.Run(() =>
            {
                Thread.Sleep(400);
                Console.WriteLine("Задача 3 завершена");
                return 50;
            });

            var awaiter = task3.GetAwaiter();
            awaiter.OnCompleted(() =>
            {
                int result = awaiter.GetResult();
                Console.WriteLine($"Продолжение (GetAwaiter): результат = {result}");
            });

            await task3;
            Thread.Sleep(100); 
        }

        
        static void Task5_ParallelLoops()
        {
            int size = 10000000;
            int[] array = new int[size];
            Random rand = new Random();

            
            for (int i = 0; i < size; i++)
                array[i] = rand.Next(1, 100);

            
            var sw = Stopwatch.StartNew();
            long sum1 = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum1 += array[i] * 2;
            }
            sw.Stop();
            Console.WriteLine($"Обычный For: {sw.ElapsedMilliseconds} мс, сумма: {sum1}");

            
            sw.Restart();
            long sum2 = 0;
            object lockObj = new object();
            Parallel.For(0, array.Length, i =>
            {
                long temp = array[i] * 2;
                lock (lockObj)
                {
                    sum2 += temp;
                }
            });
            sw.Stop();
            Console.WriteLine($"Parallel.For: {sw.ElapsedMilliseconds} мс, сумма: {sum2}");

            
            sw.Restart();
            long sum3 = 0;
            foreach (var item in array)
            {
                sum3 += item * 2;
            }
            sw.Stop();
            Console.WriteLine($"Обычный ForEach: {sw.ElapsedMilliseconds} мс, сумма: {sum3}");

            
            sw.Restart();
            long sum4 = 0;
            Parallel.ForEach(array, item =>
            {
                long temp = item * 2;
                lock (lockObj)
                {
                    sum4 += temp;
                }
            });
            sw.Stop();
            Console.WriteLine($"Parallel.ForEach: {sw.ElapsedMilliseconds} мс, сумма: {sum4}");
        }


        static void Task6_ParallelInvoke()
        {
            Console.WriteLine("Параллельное выполнение блока операций:");

            var sw = Stopwatch.StartNew();

            Parallel.Invoke(
                () =>
                {
                    Console.WriteLine($"Операция 1 начата (поток {Thread.CurrentThread.ManagedThreadId})");
                    Thread.Sleep(1000);
                    Console.WriteLine("Операция 1 завершена");
                },
                () =>
                {
                    Console.WriteLine($"Операция 2 начата (поток {Thread.CurrentThread.ManagedThreadId})");
                    Thread.Sleep(800);
                    Console.WriteLine("Операция 2 завершена");
                },
                () =>
                {
                    Console.WriteLine($"Операция 3 начата (поток {Thread.CurrentThread.ManagedThreadId})");
                    Thread.Sleep(600);
                    Console.WriteLine("Операция 3 завершена");
                },
                () =>
                {
                    Console.WriteLine($"Операция 4 начата (поток {Thread.CurrentThread.ManagedThreadId})");
                    Thread.Sleep(500);
                    Console.WriteLine("Операция 4 завершена");
                }
            );

            sw.Stop();
            Console.WriteLine($"Все операции завершены за {sw.ElapsedMilliseconds} мс");
        }

        
        static async Task Task7_BlockingCollection()
        {
            var warehouse = new BlockingCollection<string>(boundedCapacity: 5);
            var cts = new CancellationTokenSource();

            string[] products = { "Телевизор", "Холодильник", "Стиральная машина", "Микроволновка", "Пылесос" };
            int[] supplierSpeeds = { 1000, 1500, 800, 1200, 900 };

            
            var suppliers = new Task[5];
            for (int i = 0; i < 5; i++)
            {
                int supplierId = i;
                suppliers[i] = Task.Run(async () =>
                {
                    await Task.Delay(supplierSpeeds[supplierId]);
                    if (warehouse.TryAdd(products[supplierId]))
                    {
                        Console.WriteLine($"Поставщик {supplierId + 1} завез: {products[supplierId]}");
                        PrintWarehouse(warehouse);
                    }
                });
            }

            
            var buyers = new Task[10];
            for (int i = 0; i < 10; i++)
            {
                int buyerId = i;
                buyers[i] = Task.Run(() =>
                {
                    Thread.Sleep(500 + buyerId * 100);
                    if (warehouse.TryTake(out string product, 100))
                    {
                        Console.WriteLine($"Покупатель {buyerId + 1} купил: {product}");
                        PrintWarehouse(warehouse);
                    }
                    else
                    {
                        Console.WriteLine($"Покупатель {buyerId + 1} ушел (товара нет)");
                    }
                });
            }

            await Task.WhenAll(suppliers);
            await Task.WhenAll(buyers);

            Console.WriteLine("\nОперации на складе завершены");
            PrintWarehouse(warehouse);
        }

        static void PrintWarehouse(BlockingCollection<string> warehouse)
        {
            var items = warehouse.ToArray();
            Console.WriteLine($"Склад ({items.Length} товаров): [{string.Join(", ", items)}]");
        }

        
        static async Task Task8_AsyncAwait()
        {
            Console.WriteLine("Начало асинхронной операции");

            string result = await PerformAsyncOperation();

            Console.WriteLine($"Результат: {result}");
            Console.WriteLine("Асинхронная операция завершена");
        }

        static async Task<string> PerformAsyncOperation()
        {
            Console.WriteLine("Выполняется длительная операция...");
            await Task.Delay(2000); 
            Console.WriteLine("Операция завершена");
            return "Данные получены успешно!";
        }
    }
}