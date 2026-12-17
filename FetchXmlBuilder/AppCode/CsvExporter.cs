using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Rappen.XTB.FetchXmlBuilder.AppCode
{
    /// <summary>
    /// Writes tabular data as comma-separated values, independent of the regional settings of the computer.
    /// </summary>
    public static class CsvExporter
    {
        private const string DefaultDateFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// Writes the headers and rows to a file, replacing any existing file.
        /// </summary>
        public static void WriteFile(string path, IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
        {
            // Excel only recognizes the file as UTF-8 if it starts with a byte order mark
            using (var writer = new StreamWriter(path, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
            {
                Write(writer, headers, rows);
            }
        }

        /// <summary>
        /// Writes the headers and rows to a writer, which is left open.
        /// </summary>
        public static void Write(TextWriter writer, IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
        {
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture, leaveOpen: true))
            {
                WriteRow(csv, headers);
                foreach (var row in rows)
                {
                    WriteRow(csv, row);
                }
            }
        }

        /// <summary>
        /// Converts a value to text that does not depend on the regional settings of the computer.
        /// </summary>
        /// <param name="value">The value to convert. Null and DBNull give an empty string.</param>
        /// <param name="dateFormat">Optional format for dates.</param>
        public static string FormatValue(object value, string dateFormat = null)
        {
            switch (value)
            {
                case null:
                case DBNull _:
                    return string.Empty;

                case DateTime date:
                    return date.ToString(string.IsNullOrEmpty(dateFormat) ? DefaultDateFormat : dateFormat, CultureInfo.InvariantCulture);

                case IFormattable formattable:
                    return formattable.ToString(null, CultureInfo.InvariantCulture);

                default:
                    return value.ToString();
            }
        }

        private static void WriteRow(CsvWriter csv, IEnumerable<string> values)
        {
            foreach (var value in values)
            {
                csv.WriteField(value);
            }
            csv.NextRecord();
        }
    }
}
