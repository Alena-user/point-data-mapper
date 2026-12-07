using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace практика_ис1
{
    /// <summary>
    /// Представляет точку в пространстве с id и информацией о посещении этой точки.
    /// </summary>
    public class Point3D: Point
    {
        protected double z;
        protected bool isSelected;
        protected int id;

        /// <summary>
        /// Инициализирует новый экземпляр точки.
        /// </summary>
        /// <param name="x">Координата х.</param>
        /// <param name="y">Координата у.</param>
        /// <param name="color">Цвет точки.</param>
        /// <param name="z">Координата z.</param>
        /// <param name="isSelected">Посещена ли точка.</param>
        /// <param name="id">Id точки.</param>
        public Point3D(double x, double y, PointColor color, double z, bool isSelected, int id) : base(x, y, color)
        {
            this.z = z;
            this.isSelected = isSelected;
            this.id = id;
        }
        public double Z { get { return z; } }
        public bool IsSelected { get { return isSelected; } }
        public int Id { get { return id; } }

        /// <summary>
        /// Возвращает строковое представление точки в пространстве.
        /// </summary>
        /// <returns>Строка с данными базовой точки и координатой z, маркером посещения и id.</returns>
        public override string ToString()
        {
            return base.ToString() + $", Z = {z}, IsSelected = {isSelected}, ID = {id}";
        }

        /// <summary>
        /// Формирует строковое представление точки для сохранения в файл.
        /// </summary>
        /// <returns>Строка описания объекта <c>Point3D</c> для записи в файл.</returns>
        public override string ToFile()
        {
            string x_file = x.ToString();
            string y_file = y.ToString();
            string z_file = z.ToString();
            string id_file = id.ToString();
            string color_file = color.ToString();
            return $"Point3D: X = {x_file}, Y = {y_file}, Z = {z_file}, color = {color_file}, isSelected = {isSelected}, id = {id_file}";
        }
    }
}
