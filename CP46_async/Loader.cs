using System;
using System.Collections.Generic;
using System.Text;

namespace CP46_async
{
    public static class Loader
    {
        public static async Task<string> LoadWeatherAsync(CancellationToken ct = default)
        {
            await Task.Delay(100, ct);
            return "Погода: +5, облачно";
        }

        public static async Task<string> LoadNewsAsync(CancellationToken ct = default)
        {
            await Task.Delay(200, ct);
            return "Новости: 3 новых статьи";
        }

        public static async Task<string> LoadStockAsync(CancellationToken ct = default)
        {
            await Task.Delay(300, ct);

            if (DateTime.Now.Second % 2 == 0)
                throw new HttpRequestException("Биржа недоступна");

            return "Акции: курс 250";
        }

        public static async Task<string> LoadUserProfileAsync(CancellationToken ct = default)
        {
            await Task.Delay(450, ct);
            return "Профиль: Алина";
        }

        public static async Task<string> LoadNotificationsAsync(CancellationToken ct = default)
        {
            await Task.Delay(500, ct);
            return "Уведомления: 2";
        }
    }
}
