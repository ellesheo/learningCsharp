namespace CP43_dispose_pattern
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await Demo(1, "SELECT * FROM users");

            Console.WriteLine();
            Console.WriteLine("Свой ввод:");
            Console.WriteLine();

            int id = ReadInt("Номер соединения: ");
            Console.Write("Запрос: ");
            string query = Console.ReadLine() ?? "";

            Console.WriteLine();
            await Demo(id, query);
        }

        static async Task Demo(int id, string query)
        {
            Console.WriteLine("using:");
            UseSync(id, query);
            CheckFinalizer();

            Console.WriteLine();
            Console.WriteLine("await using:");
            await UseAsync(id + 1, query);
            CheckFinalizer();

            Console.WriteLine();
            Console.WriteLine("Без Dispose:");
            Forget(id + 2, query);
            CheckFinalizer();
        }

        static void UseSync(int id, string query)
        {
            using (DatabaseConnection db = new(id))
            {
                db.Execute(query);
            }
        }

        static async Task UseAsync(int id, string query)
        {
            await using (DatabaseConnection db = new(id))
            {
                db.Execute(query);
            }
        }

        static void Forget(int id, string query)
        {
            DatabaseConnection db = new(id);
            db.Execute(query);
        }

        static void CheckFinalizer()
        {
            Console.WriteLine("Проверка финализатора:");
            GC.Collect();
            GC.WaitForPendingFinalizers();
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