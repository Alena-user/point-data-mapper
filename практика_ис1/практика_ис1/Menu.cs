using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace практика_ис1
{
    /// <summary>
    /// Управляет консольным меню и взаимодействием пользователя с фабрикой объектов и файлами.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class Menu
    {
        private Factory factory;
        private FileManager fileManager;
        private List<MenuItem> menuItems;
        private bool isRunning = true;

        /// <summary>
        /// Инициализирует меню с указанными фабрикой объектов и файловым менеджером.
        /// </summary>
        /// <param name="factory">Фабрика для создания и хранения точек.</param>
        /// <param name="fileManager">Менеджер для чтения и записи файлов.</param>
        public Menu(Factory factory, FileManager fileManager)
        {
            this.factory = factory;
            this.fileManager = fileManager;
            InitializeMenu();
        }

        private void InitializeMenu()
        {
            
            menuItems = new List<MenuItem>
        {
            new MenuItem(1, "Добавление объекта через консоль", ReadFromConsole),
            new MenuItem(2, "Вывод списка всех объектов", factory.PrintAll), 
            new MenuItem(3, "Чтение из файла", LoadFromFile),
            new MenuItem(4, "Запись в файл", SaveToFile),
            new MenuItem(5, "Выход", Stop) 
        };
        }

        /// <summary>
        /// Запускает основной цикл работы консольного меню до выбора пункта выхода.
        /// </summary>
        public void Run()
        {
            while (isRunning)
            {
                PrintMenu();
                if (!TryGetChoice(out int choice))
                {
                    Console.WriteLine("Введите число от 1 до 5");
                    continue;
                }
                MenuItem selectedItem = menuItems.Find(item=>item.Id==choice);
                if (selectedItem != null)
                {
                    selectedItem.Method();
                }
                else 
                {
                    Console.WriteLine("Такого пункта нет в меню");
                }
            }
        }

        /// <summary>
        /// Выводит в консоль список пунктов меню и приглашение к выбору.
        /// </summary>
        private void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите пункт из меню:");
            foreach (MenuItem item in menuItems)
            {
                Console.WriteLine($"{item.Id}. {item.Name}");
            }
            Console.Write("Ваш выбор: ");
        }

        private bool TryGetChoice(out int choice)
        {
            try
            {
                choice = int.Parse(Console.ReadLine());
                return true;
            }
            catch(FormatException)
            {
                choice = -1;
                return false;
            }
        }

        /// <summary>
        /// Останавливает цикл работы меню.
        /// </summary>
        private void Stop()
        {
            isRunning = false;
        }

        /// <summary>
        /// Считывает описание точки из консоли, создаёт объект и добавляет его в коллекцию.
        /// </summary>
        private void ReadFromConsole()
        {
            Console.Write("Введите данные через пробел в формате: тип точки(Point/ NamedPoint/ DatedPoint/ Point3D), x, y, color, name(для NamedPoint), date(для DatedPoint), (z, id, isSelected) - для Point3D: ");
            string description = Console.ReadLine();
            try
            {
                factory.AddObject(factory.CreateObject(description));
                Console.WriteLine("Объект успешно добавлен");
            }
            catch (FormatException e)
            {
                Logger.Instance.LogError("Ошибка формата: " + e.Message);
                //Console.WriteLine("Ошибка формата: " + e.Message);
            }
            catch (ArgumentException e)
            {
                Logger.Instance.LogError("Ошибка значения: " + e.Message);
                //Console.WriteLine("Ошибка значения: " + e.Message);
            }
            
        }

        /// <summary>
        /// Загружает строки из указанного файла и добавляет корректные объекты точек в коллекцию.
        /// </summary>
        private void LoadFromFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Путь не должен быть пустым");
                return;
            }
            try
            {
                string[] lines = fileManager.ReadLinesFromFile(path);
                int loaded = 0, skipped = 0;
                foreach (string line in lines)
                {
                    if (line.Trim() == "")
                        continue;
                    try
                    {
                        factory.AddObject(factory.CreateObject(line));
                        loaded++;
                    }
                    catch (FormatException e)
                    {
                        Logger.Instance.LogError("Строка пропущена, так как:" + e.Message);
                        //Console.WriteLine("Строка пропущена, так как: " + e.Message);
                        skipped++;
                    }
                    catch (ArgumentException e)
                    {
                        Logger.Instance.LogError("Строка пропущена, так как:" + e.Message);
                        //Console.WriteLine("Строка пропущена, так как: " + e.Message);
                        skipped++;
                    }
                }
                Console.WriteLine($"Удалось загрузить {loaded} строк, пропущено {skipped} строк");
            }
            catch (FileNotFoundException)
            {
                Logger.Instance.LogError("По этому пути файл не найден");
                //Console.WriteLine("По этому пути файл не найден");
            }
            catch (IOException e)
            {
                Logger.Instance.LogError("Ошибка чтения файла: " + e.Message);
                //Console.WriteLine("Ошибка чтения файла: " + e.Message);
            }
        }

        /// <summary>
        /// Преобразует сохранённые точки в текстовый формат и записывает их в указанный файл.
        /// </summary>
        private void SaveToFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Путь не должен быть пустым");
                return;
            }
            try 
            {
                List<string> infomationForFile = new List<string>();

                foreach (Point p in factory.points)
                {
                    infomationForFile.Add(p.ToFile());
                }
                fileManager.WriteLinesToFile(path, infomationForFile);
                Console.WriteLine("Данные записаны в файл успешно");
            }
            catch (UnauthorizedAccessException e)
            {
                Logger.Instance.LogError("Нет прав на запись: " + e.Message);
                //Console.WriteLine("Нет прав на запись: " + e.Message);
            }
            catch (IOException e)
            {
                Logger.Instance.LogError("Ошибка записи в файл: " + e.Message);
                //Console.WriteLine("Ошибка записи в файл: " + e.Message);
            }
        }
        public static int GetSum(List<int> nums)
        {
            throw new NotImplementedException();
        }

    }
}
