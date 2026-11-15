using System;
using System.Collections.Generic;
using System.Text;

namespace CP19_var2
{
    public static class MessagePipeline
    {
        public static void Run(List<string> messages)
        {
            Func<string, bool> filter = s => s.Length > 3;
            Func<string, string> addPrefix = s => "[LOG] " + s.ToUpper();

            List<string> history = new();

            Action<string> show = s => Console.WriteLine(s);
            show += s => history.Add(s);

            List<string> filtered = new();

            foreach (string message in messages)
            {
                if (filter(message))
                {
                    filtered.Add(message);
                }
            }

            List<string> converted = new();

            foreach (string message in filtered)
            {
                converted.Add(addPrefix(message));
            }

            Console.WriteLine($"Исходные сообщения: {string.Join(", ", messages)}");
            Console.WriteLine($"Отфильтровано: {string.Join(", ", filtered)}");
            Console.WriteLine($"После преобразования: {string.Join(", ", converted)}");
            Console.WriteLine("Объединённое действие (вывод + сохранение):");

            foreach (string message in converted)
            {
                show(message);
            }

            Console.WriteLine($"Сохранено элементов: {history.Count}");
        }
    }
}
