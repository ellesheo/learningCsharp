<img alt="image" src="screen.png" />

<img alt="image" src="keys.png" />

Вариант 1. Параллельные загрузки

Пять async-методов: LoadWeatherAsync(), LoadNewsAsync(), LoadStockAsync(), LoadUserProfileAsync(), LoadNotificationsAsync() - каждый с Task.Delay разной длительности, возвращает строку.
Все пять запускаются через Task.WhenAll, замеряется время.
В LoadStockAsync() имитация ошибки: на чётной секунде бросается HttpRequestException("Биржа недоступна"). Она обрабатывается через try/catch вокруг await Task.WhenAll, показываются упавшие задачи.
Отмена через CancellationToken: если ожидание превышает 400 мс, незавершённые загрузки отменяются и выводится сообщение.

Во втором блоке время отмены вводится с клавиатуры.

Проверочные ключи

Task.WhenAll время - примерно максимальная из 5 задержек, не их сумма
ошибка в LoadStockAsync - обрабатывается без краша программы, другие результаты всё равно выводятся
CancellationToken 400 мс - задачи, не успевшие завершиться, прерываются с OperationCanceledException
