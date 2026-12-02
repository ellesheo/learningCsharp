using System.Diagnostics;

namespace CP46_async
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Без отмены:");
            await LoadAll(CancellationToken.None);

            Console.WriteLine();
            Console.WriteLine("С отменой через 400 мс:");
            using (CancellationTokenSource cts = new(400))
            {
                await LoadAll(cts.Token);
            }

            Console.WriteLine();
            Console.WriteLine("Свой ввод:");
            int timeout = ReadInt("Через сколько мс отменить: ");
            using (CancellationTokenSource cts = new(timeout))
            {
                await LoadAll(cts.Token);
            }
        }

        static async Task LoadAll(CancellationToken ct)
        {
            Stopwatch sw = Stopwatch.StartNew();

            Task<string>[] tasks =
            {
                Loader.LoadWeatherAsync(ct),
                Loader.LoadNewsAsync(ct),
                Loader.LoadStockAsync(ct),
                Loader.LoadUserProfileAsync(ct),
                Loader.LoadNotificationsAsync(ct)
            };

            try
            {
                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Часть загрузок отменена");
            }
            catch (HttpRequestException)
            {
                Console.WriteLine("Часть загрузок завершилась с ошибкой");
            }

            sw.Stop();

            foreach (Task<string> task in tasks)
            {
                if (task.IsFaulted)
                    Console.WriteLine($"Ошибка: {task.Exception!.InnerException!.Message}");
                else if (task.IsCanceled)
                    Console.WriteLine("Отменено");
                else
                    Console.WriteLine(await task);
            }

            Console.WriteLine($"Время: {sw.ElapsedMilliseconds} мс, сумма задержек: 1550 мс");
        }

        static int ReadInt(string text)
        {
            while (true)
            {
                Console.Write(text);

                if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
                    return n;

                Console.WriteLine("Введите целое число больше 0");
            }
        }
    }
}
