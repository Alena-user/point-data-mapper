using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace практика_ис1
{
    /// <summary>
    /// Представляет базовую точку на плоскости.
    /// </summary>
    public class Point
    {
        protected double x;
        protected double y;
        protected PointColor color;

        /// <summary>
        /// Инициализирует новый экземпляр точки.
        /// </summary>
        /// <param name="x">Координата х.</param>
        /// <param name="y">Координата у.</param>
        /// <param name="color">Цвет точки.</param>
        public Point(double x, double y, PointColor color)
        {
            this.x = x;
            this.y = y;
            this.color = color;
        }

        public double X { get{ return x; } }
        public double Y { get { return y; } }
        public PointColor Color { get { return color; } }

        /// <summary>
        /// Возвращает строковое представление точки.
        /// </summary>
        /// <returns>Строка с данными базовой точки.</returns>
        public override string ToString()
        {
            return $"X = {x}, Y = {y}, color = {color}";
        }

        /// <summary>
        /// Формирует строковое представление точки для сохранения в файл.
        /// </summary>
        /// <returns>Строка описания объекта <c>Point</c> для записи в файл.</returns>
        public virtual string ToFile() 
        {
            string x_file = x.ToString();
            string y_file = y.ToString();
            string color_file = color.ToString();
            return $"Point: X = {x_file}, Y = {y_file}, color = {color_file}";
        }
    }
}
