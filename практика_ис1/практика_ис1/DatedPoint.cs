using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace практика_ис1
{
    /// <summary>
    /// Представляет точку на плоскости с привязкой к дате.
    /// </summary>
    public class DatedPoint: Point
    {
        protected DateTime date;

        /// <summary>
        /// Инициализирует новый экземпляр точки.
        /// </summary>
        /// <param name="x">Координата х.</param>
        /// <param name="y">Координата y.</param>
        /// <param name="color">Цвет точки.</param>
        /// <param name="date">Дата точки.</param>
        public DatedPoint(double x, double y, PointColor color, DateTime date) : base(x, y, color)
        {
            this.date = date;
        }

        public DateTime Date{  get{ return date; } }

        /// <summary>
        /// Возвращает строковое представление точки с датой.
        /// </summary>
        /// <returns>Строка с данными базовой точки и датой в формате <c>yyyy.MM.dd</c>.</returns>
        public override string ToString()
        {
            return base.ToString() + $", date = {date: yyyy.MM.dd}";
        }
        /// <summary>
        /// Формирует строковое представление точки для сохранения в файл.
        /// </summary>
        /// <returns>Строка описания объекта <c>DatedPoint</c> для записи в файл.</returns>
        public override string ToFile()
        {
            string x_file = x.ToString();
            string y_file = y.ToString();
            string color_file = color.ToString();
            return $"DatedPoint: X = {x_file}, Y = {y_file}, color = {color_file}, date = {date: yyyy.MM.dd}";
        }
    }
}
