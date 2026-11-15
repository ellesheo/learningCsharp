using System.Diagnostics;

namespace CP41_sborka_musora
{
    public static class LoadTest
    {
        static List<byte[]> longLived = new();
        static List<byte[]> lohList = new();

        public static void ShortLived(int count)
        {
            for (int i = 0; i < count; i++)
            {
                byte[] b = new byte[200];
                _ = b;
            }
        }

        public static void LongLived(int count)
        {
            longLived = new List<byte[]>();

            for (int i = 0; i < count; i++)
                longLived.Add(new byte[512]);
        }

        public static void HeavyLoh(int count)
        {
            lohList = new List<byte[]>();

            for (int i = 0; i < count; i++)
                lohList.Add(new byte[100_000]);
        }

        public static void Run(int shortCount, int longCount, int lohCount)
        {
            Console.WriteLine($"{"Метод",-30}{"Время, мс",12}{"Gen0",8}{"Gen1",8}{"Gen2",8}");

            Measure("ShortLived", () => ShortLived(shortCount));
            Measure("LongLived", () => LongLived(longCount));
            Measure("HeavyLoh", () => HeavyLoh(lohCount));

            Console.WriteLine();
            Console.WriteLine($"В списке LongLived: {longLived.Count}, в списке LOH: {lohList.Count}");
            Console.WriteLine();

            Measure("GC.Collect(2, blocking: true)", () => GC.Collect(2, GCCollectionMode.Forced, blocking: true));
        }

        static void Measure(string name, Action action)
        {
            int g0 = GC.CollectionCount(0);
            int g1 = GC.CollectionCount(1);
            int g2 = GC.CollectionCount(2);

            Stopwatch sw = Stopwatch.StartNew();
            action();
            sw.Stop();

            Console.WriteLine($"{name,-30}{sw.Elapsed.TotalMilliseconds,12:F2}{GC.CollectionCount(0) - g0,8}{GC.CollectionCount(1) - g1,8}{GC.CollectionCount(2) - g2,8}");
        }
    }
}