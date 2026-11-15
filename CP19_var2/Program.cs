namespace CP19_var2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MessagePipeline.Run(new List<string> { "hi", "привет", "ok", "до свидания" });

            Console.WriteLine();
            Console.WriteLine("Свой ввод:");
            Console.WriteLine();

            List<string> messages = ReadMessages();

            Console.WriteLine();
            MessagePipeline.Run(messages);
        }

        static List<string> ReadMessages()
        {
            Console.Write("Сообщения через запятую (например: hi, привет, ok, до свидания): ");
            string[] parts = (Console.ReadLine() ?? "").Split(',');

            List<string> result = new();

            foreach (string part in parts)
                result.Add(part.Trim());

            return result;
        }
    }
}