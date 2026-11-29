using System;
using System.Collections.Generic;
using System.Text;

namespace CP43_dispose_pattern
{
    public class DatabaseConnection : IDisposable, IAsyncDisposable
    {
        private bool disposed;
        private List<string>? queries = new();
        private int connectionId;

        public DatabaseConnection(int id)
        {
            connectionId = id;
        }

        public void Execute(string query)
        {
            queries?.Add(query);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public async ValueTask DisposeAsync()
        {
            await DisposeAsyncCore();
            Dispose(disposing: false);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed) return;
            disposed = true;

            if (disposing)
            {
                Console.WriteLine($"Лог закрыт, запросов: {queries?.Count}");
                queries = null;
            }

            if (connectionId != 0)
            {
                Console.WriteLine($"Соединение {connectionId} закрыто");
                connectionId = 0;
            }
        }

        protected virtual async ValueTask DisposeAsyncCore()
        {
            if (queries != null)
            {
                await Task.Delay(10);
                Console.WriteLine($"Лог закрыт (async), запросов: {queries.Count}");
                queries = null;
            }
        }

        ~DatabaseConnection()
        {
            Console.WriteLine("Вызван финализатор");
            Dispose(disposing: false);
        }
    }
}
