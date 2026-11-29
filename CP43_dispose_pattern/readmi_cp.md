<img alt="image" src="screen.png" />

<img alt="image" src="keys.png" />

Вариант 1. Соединение с БД (имитация)

Класс DatabaseConnection : IDisposable, IAsyncDisposable с управляемым ресурсом - List<string> лог запросов, и "нативным" ресурсом - int connectionId.
protected virtual void Dispose(bool disposing): лог освобождается только при disposing == true, connectionId закрывается всегда.
Публичный Dispose() вызывает Dispose(true) и GC.SuppressFinalize(this).
Финализатор вызывает Dispose(false).
DisposeAsync() сначала ждёт DisposeAsyncCore() с await Task.Delay(10), потом вызывает Dispose(false) и GC.SuppressFinalize(this).
Показаны оба сценария: using и await using. После каждого вызываются GC.Collect() и GC.WaitForPendingFinalizers(), чтобы проверить, что финализатор не срабатывает. Отдельно создаётся объект без Dispose - его закрывает финализатор.

Во втором блоке номер соединения и текст запроса вводятся с клавиатуры.

Проверочные ключи

using (new DatabaseConnection()) - синхронная очистка: лог и connectionId закрыты
await using (new DatabaseConnection()) - асинхронная очистка: DisposeAsyncCore выполнен, затем нативный хэндл
GC.SuppressFinalize - после явного Dispose финализатор не вызывается, GC.WaitForPendingFinalizers() тихий
финализатор без Dispose - выводит только нативные ресурсы, не управляемые
