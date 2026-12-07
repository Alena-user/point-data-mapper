using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace практика_ис1
{
    /// <summary>
    /// Представляет один пункт консольного меню и привязанное к нему действие.
    /// </summary>
    public class MenuItem
    {
        /// <summary>
        /// Уникальный номер пункта меню.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Отображаемое название пункта меню.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Делегат действия, выполняемого при выборе этого пункта.
        /// </summary>
        public Action Method { get; }
        
       /// <summary>
       /// Инизиализирует новый пункт меню.
       /// </summary>
       /// <param name="id">Номер пункта.</param>
       /// <param name="name">Название пункта.</param>
       /// <param name="method">Реализуемый метод.</param>
        public MenuItem(int id, string name, Action method)
        {
            Id = id;
            Name = name;
            Method = method;
            
        }

    }
}
