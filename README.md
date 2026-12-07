# Point-data-mapper
Практическая работа по проектированию информационных систем - консольное приложение для создания объектов различных видов точек(Point, Point3D, DatedPoint, NamedPoint) по их текстовому описанию. Программа взаимодействует с пользователем через меню и предоставляет следующие возможности: 
1. Добавление объекта через консоль
2. Вывод списка всех объектов
3. Чтение из файла
4. Запись в файл
5. Выход

## Предварительные требования
* **Среда разработки:** Visual Studio 2026
* **Платформа:** .NET Framework 4.8

## Установка
1. Склонируйте репозиторий на компьютер и перейдите в его корневую папку.
```bash
git clone https://github.com/Alena-user/point-data-mapper.git
cd <имя папки репозитория>
```
2. Для восстановления зависимости и собрать решение.
Для **Debug**:
```bash
dotnet restore "практика_ис1.slnx"
dotnet build "практика_ис1.slnx" --configuration Debug --no-restore
```
Для **Release**:
```bash
dotnet restore "практика_ис1.slnx"
dotnet build "практика_ис1.slnx" --configuration Release --no-restore
```
3. Запустить консольное приложение.
Запуск напрямую через `dotnet run` (укажите нужную конфигурацию — `Debug` или `Release`):
```bash
dotnet run --project "практика_ис1" --configuration Release --no-build
```
4. Запуск тестов из терминала.
Соберите тестовый проект.
```bash
dotnet build "ProjectTests\ProjectTests.csproj" --configuration Release
```
Запустите тесты в консоли.
```bash
dotnet test "ProjectTests/ProjectTests.csproj" --configuration Release --no-build
```

## Через Visual Studio:
1. Клонируйте репозиторий и дважды кликните по файлу 'практика_ис1.slnx' (или откройте его через Visual Studio).
2. Выберите конфигурацию **Debug** или **Release** на панели инструментов.
3. Выполните **Сборка -> Собрать решение**

## Запуск тестов
Модульные тесты на xUnit представлены в проекте ProjectTests.
1. Соберите решение (`Ctrl+Shift+B`).
2. Откройте **Тест -> Обозреватель тестов** (*Test Explorer*) и нажмите **Запустить все тесты**.

## Автор
* **Студент:** Шилова Алена
* **Группа:** КИ25-21Б
* **Вариант:** 4
