using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace практика_ис1
{
    /// <summary>
    /// Предоставляет методы для чтения и записи текстовых строк в файл.
    /// </summary>
    public class FileManager
    {
        /// <summary>
        /// Считывает все строки с данными из указанного файла.
        /// </summary>
        /// <param name="path">Путь к файлу.</param>
        /// <returns>Массив строк файла.</returns>
        public string[] ReadLinesFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            return lines;
        }

        /// <summary>
        /// Записывает список строк в указанный файл, перезаписывая его содержимое.
        /// </summary>
        /// <param name="path">путь к файлу.</param>
        /// <param name="lines">Список строк с данными для записи.</param>
        public void WriteLinesToFile(string path, List<string> lines)
        {
            File.WriteAllLines(path, lines);
        }
    }
}
