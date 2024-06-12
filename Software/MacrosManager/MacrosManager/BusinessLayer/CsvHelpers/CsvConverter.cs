using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace BusinessLayer.CsvConverters
{
    public static class CsvConverter<T>
    {
        /// <summary>
        /// Converts a list of objects of type T to a CSV string. (vdraganic21)
        /// </summary>
        /// <param name="objects">List of objects to convert.</param>
        /// <param name="columnNames">Array of column names corresponding to the properties to include in CSV.</param>
        /// <param name="delimiter">CSV delimiter character (default is ',').</param>
        /// <returns>CSV string representation of the objects.</returns>
        public static string Convert(List<T> objects, string[] columnNames, char delimiter = ',')
        {
            if (objects == null || objects.Count == 0)
                throw new ArgumentException("Object list cannot be null or empty.");

            StringBuilder csvBuilder = new StringBuilder();

            csvBuilder.AppendLine(string.Join(delimiter.ToString(), columnNames));

            foreach (var obj in objects)
            {
                var values = GetPropertyValues(obj, columnNames);
                csvBuilder.AppendLine(string.Join(delimiter.ToString(), values));
            }

            return csvBuilder.ToString();
        }

        /// <summary>
        /// Retrieves property values from an object based on given column names.
        /// </summary>
        /// <param name="obj">Object from which to retrieve property values.</param>
        /// <param name="columnNames">Array of column names corresponding to the properties to include in CSV.</param>
        /// <returns>Array of property values.</returns>
        private static string[] GetPropertyValues(T obj, string[] columnNames)
        {
            List<string> values = new List<string>();

            Type type = typeof(T);
            foreach (var columnName in columnNames)
            {
                var property = type.GetProperty(columnName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (property != null)
                {
                    object value = property.GetValue(obj);
                    string formattedValue = FormatValue(value);
                    values.Add(formattedValue);
                }
                else
                {
                    values.Add(string.Empty);
                }
            }

            return values.ToArray();
        }

        /// <summary>
        /// Formats the property value to string. Add custom formatting logic if needed.
        /// </summary>
        /// <param name="value">Property value to format.</param>
        /// <returns>Formatted string representation of the value.</returns>
        private static string FormatValue(object value)
        {
            if (value == null)
                return string.Empty;

            if (value is DateTime)
            {
                return ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }
            else if (value is decimal || value is float || value is double)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0:0.##}", value);
            }

            return value.ToString();
        }
    }
}
