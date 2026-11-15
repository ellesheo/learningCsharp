namespace CP41_sborka_musora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LoadTest.Run(300_000, 5_000, 20);

            Console.WriteLine();
            Console.WriteLine("Свои значения:");
            Console.WriteLine();

            int shortCount = ReadInt("Итераций ShortLived: ");
            int longCount = ReadInt("Массивов в LongLived: ");
            int lohCount = ReadInt("Массивов в HeavyLoh: ");

            Console.WriteLine();
            LoadTest.Run(shortCount, longCount, lohCount);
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