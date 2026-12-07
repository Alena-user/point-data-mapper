using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.CodeDom;
using Microsoft.SqlServer.Server;

namespace практика_ис1
{
    /// <summary>
    /// Фабрика для создания объектов точек по их текстовому описанию и управления коллекцией.
    /// </summary>
    public class Factory
    {
        /// <summary>
        /// Список созданных объектов точек.
        /// </summary>
        public List<Point> points = new List<Point>();

        /// <summary>
        /// Создает экземпляр точки нужного типа на основе строки параметров.
        /// </summary>
        /// <param name="line">Строка с типом объекта и его характеристиками через пробел.</param>
        /// <returns>Созданный объект типа <see cref="Point"/> или его наследника.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если передана строка <c>null</c>.</exception>
        /// <exception cref="FormatException">Выбрасывается при пустой строке, нехватке полей или неизвестном типе.</exception>
        public Point CreateObject(string line)
        {
            if (line == null)
                throw new ArgumentNullException(nameof(line), "Строка не может быть null");
            line = CleanSpaces(line).Trim();
            if (line.Trim() == "")
                throw new FormatException("Пустая строка");
            string[] characteristic = line.Split(' ');
            if (characteristic.Length < 4)
                throw new FormatException("Введено недостаточно полей для создания");

            string type = characteristic[0];

            if (type == "NamedPoint") return CreateNamedPoint(characteristic);
            if (type == "DatedPoint") return CreateDatedPoint(characteristic);
            if (type == "Point3D") return CreatePoint3D(characteristic);
            if (type == "Point") return CreatePoint(characteristic);
            throw new FormatException("Не существует такого типа объекта");
        }

        /// <summary>
        /// Извлекает базовые параметры (x, y, color), характерные для всех видов точек, из массива.
        /// </summary>
        /// <param name="characteristic">Массив характеристик точки.</param>
        /// <returns>Кортеж с координатами <c>x</c>, <c>y</c> и цветом <see cref="PointColor"/>.</returns>
        private (double x, double y, PointColor color) ParseBase(string[] characteristic)
        {
            double x = double.Parse(characteristic[1], CultureInfo.InvariantCulture);
            double y = double.Parse(characteristic[2], CultureInfo.InvariantCulture);
            PointColor color = (PointColor) Enum.Parse(typeof(PointColor),characteristic[3].Trim('"'), true);
            return (x, y, color);
        }

        private Point CreatePoint(string[] characteristic)
        { 
            var (x, y, color) = ParseBase(characteristic);
            return new Point(x, y, color);
        }

        private NamedPoint CreateNamedPoint(string[] characteristic)
        {
            if (characteristic.Length < 5)
                throw new FormatException("NamedPoint требуется 5 полей");
            string name = characteristic[4].Trim('"');
            var (x, y, color) = ParseBase(characteristic);
            return new NamedPoint(x, y, color, name);
        }

        private DatedPoint CreateDatedPoint(string[] characteristic)
        {
            if (characteristic.Length < 5)
                throw new FormatException("DatedPoint требуется 5 полей");
            DateTime date = DateTime.ParseExact(characteristic[4], "yyyy.MM.dd", CultureInfo.InvariantCulture);
            var (x, y, color) = ParseBase(characteristic);
            return new DatedPoint(x, y, color, date);
        }

        private Point3D CreatePoint3D(string[] characteristic)
        {
            if (characteristic.Length < 7)
                throw new FormatException("Point3D требуется 7 полей");
            var (x, y, color) = ParseBase(characteristic);
            double z = double.Parse(characteristic[4], CultureInfo.InvariantCulture);
            int id = int.Parse(characteristic[5], CultureInfo.InvariantCulture);
            bool isSelected = bool.Parse(characteristic[6]);
            return new Point3D(x,y,color, z, isSelected, id);
        }

        /// <summary>
        /// Выводит в консоль информацию о всех созданных объектах.
        /// </summary>
        public void PrintAll()
        {
            foreach (Point p in points)
            {
                Console.WriteLine(p.GetType().BaseType.Name + ":" + p.ToString());
            }
        }

        /// <summary>
        /// Сжимает повторяющиеся пробелы в строке до одиночных.
        /// </summary>
        /// <param name="line">Исходная строка с данными о точке.</param>
        /// <returns>Эта же строка, очищенная от лишних пробелов.</returns>
        private string CleanSpaces(string line) 
        {
            while (line.Contains("  "))
            {
                line = line.Replace("  ", " ");
            }
            return line;
        }

        /// <summary>
        /// Добавляет готовый объект точки в список.
        /// </summary>
        /// <param name="point">Добавляемый объект точки.</param>
        public void AddObject(Point point)
        {
            points.Add(point);
        }

    }
}
