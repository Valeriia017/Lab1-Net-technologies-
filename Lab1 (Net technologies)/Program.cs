using System;
using System.Threading.Tasks;  // Необхідно для використання Task та Task.Run()
using System.Diagnostics;      // Необхідно для використання Stopwatch (вимірювання часу)
using System.Text;

    class Program
    {
        // Головна точка входу
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine(new string('-', 40) + "\n");

            // Завдання 1: Послідовне виконання
            await SequentialAsyncMethod();

            Console.WriteLine("\n" + new string('-', 40) + "\n");

            // Завдання 2: Паралельне виконання
            await ParallelAsyncTaskMethod();

            Console.WriteLine("\n --Роботу завершено--");
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();   // Зупиняємо консоль, щоб результат не зник відразу
    }

        // 1. Асинхронний метод з послідовним виконанням через await
        static async Task SequentialAsyncMethod()
        {
            Console.WriteLine("[Послідовне виконання]: Початок...");
            Stopwatch sw = Stopwatch.StartNew(); // Запускаємо таймер

            // Методи виконуються послідовно (один за одним) ("Завдання Б" не почнеться, поки не завершиться "Завдання А")
            await DoWorkAsync("Завдання А", 2000);
            await DoWorkAsync("Завдання Б", 2000);

            sw.Stop();// Зупиняємо таймер  |  Загальний час буде близько 4000 мс (2000 + 2000)
        Console.WriteLine($"[Послідовне виконання]: Завершено за {sw.ElapsedMilliseconds} мс.");
        }

        // 2. Асинхронний метод з паралельним виконанням через Task.Run()
        static async Task ParallelAsyncTaskMethod()
        {
            Console.WriteLine("[Паралельне виконання]: Початок...");
            Stopwatch sw = Stopwatch.StartNew();

            // Функції запускаються паралельно
            // Task.Run() відразу запускає функцію у фоновому потоці процесора
            // Обидва завдання починають працювати одночасно
            Task task1 = Task.Run(() => LongRunningWork("Завдання 1", 2000));
            Task task2 = Task.Run(() => LongRunningWork("Завдання 2", 2000));

            // Очікуємо завершення обох
            await Task.WhenAll(task1, task2);

            sw.Stop();
            // Загальний час буде близько 2000 мс, бо завдання виконувалися в різних потоках паралельно
            Console.WriteLine($"[Паралельне виконання]: Завершено за {sw.ElapsedMilliseconds} мс.");
        }

        // Допоміжний асинхронний метод для імітації роботи через Task.Delay
        static async Task DoWorkAsync(string name, int delay)
        {
            Console.WriteLine($"  --> {name} розпочато...");
            // Асинхронне очікування, яке не блокує потік програми
            await Task.Delay(delay);
            Console.WriteLine($"  <-- {name} завершено.");
        }

        // Звичайний метод для виконання у фоновому потоці через Task.Run
        static void LongRunningWork(string name, int delay)
        {
            Console.WriteLine($"  --> {name} (фоновий потік) розпочато...");
            // Блокуємо тільки цей конкретний фоновий потік на вказаний час
            System.Threading.Thread.Sleep(delay);
            Console.WriteLine($"  <-- {name} завершено.");
        }
    }