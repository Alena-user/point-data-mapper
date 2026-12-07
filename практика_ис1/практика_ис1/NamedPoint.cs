using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика_ис1
{
    /// <summary>
    /// Представляет точку на плоскости с именем.
    /// </summary>
    public class NamedPoint: Point
    {
        protected string name;

        /// <summary>
        /// Инициализирует новый экземпляр точки.
        /// </summary>
        /// <param name="x">Координата х.</param>
        /// <param name="y">Координата у.</param>
        /// <param name="color">Цвет точки.</param>
        /// <param name="name">Имя точки.</param>
        public NamedPoint(double x, double y, PointColor color, string name) : base(x, y, color)
        {
            this.name = name;
        }

        public string Name {  get { return name; } }

        /// <summary>
        /// Возвращает строковое представление точки с именем.
        /// </summary>
        /// <returns>Строка с данными базовой точки и именем.</returns>
        public override string ToString()
        {
            return base.ToString() + $", name = {name}";
        }

        /// <summary>
        ///  Формирует строковое представление точки для сохранения в файл.
        /// </summary>
        /// <returns>Строка описания объекта <c>NamedPoint</c> для записи в файл.</returns>
        public override string ToFile()
        {
            string x_file = x.ToString();
            string y_file = y.ToString();
            string color_file = color.ToString();
            return $"NamedPoint: X = {x_file}, Y = {y_file}, color = {color_file}, name = {name}";
        }
    }
}
