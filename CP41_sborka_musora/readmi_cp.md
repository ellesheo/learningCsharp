<img width="1015" height="744" alt="image" src="screen.png" />

<img width="1297" height="268" alt="image" src="keys.png" />

Вариант 1. Симуляция нагрузки

Метод ShortLived(): 300 000 итераций с new byte[200], ссылки не удерживаются.
Метод LongLived(): List<byte[]> с 5 000 массивов по 512 байт, список остаётся жить.
Метод HeavyLoh(): 20 объектов byte[100_000], удерживаются в List.
Для каждого метода зафиксировано время выполнения и изменения счётчиков Gen0/Gen1/Gen2 до и после, результаты выведены таблицей.
Принудительный блокирующий GC.Collect(2, blocking: true) запущен отдельно, его пауза измерена через Stopwatch.

Проверочные ключи

ShortLived() - много сборок Gen0, мало или 0 Gen2
LongLived() - меньше Gen0, рост Gen2 со временем
HeavyLoh() - Gen2 растёт быстрее (LOH - часть Gen2)
GC.Collect(2, blocking: true) - пауза видна на Stopwatch
