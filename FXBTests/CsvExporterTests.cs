using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rappen.XTB.FetchXmlBuilder.AppCode;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace FXBTests
{
    [TestClass]
    public class CsvExporterTests
    {
        private CultureInfo originalCulture;

        [TestInitialize]
        public void UseSwedishCulture()
        {
            // Decimal comma and semicolon list separator, neither of which may affect the file
            originalCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("sv-SE");
        }

        [TestCleanup]
        public void RestoreCulture()
        {
            Thread.CurrentThread.CurrentCulture = originalCulture;
        }

        [TestMethod]
        public void QuotesOnlyWhenNeeded()
        {
            var csv = Write(new[] { "Name", "Notes" }, new[] { "Contoso, Ltd", "say \"hi\"" }, new[] { "plain", "line 1\r\nline 2" });

            Assert.AreEqual("Name,Notes\r\n\"Contoso, Ltd\",\"say \"\"hi\"\"\"\r\nplain,\"line 1\r\nline 2\"\r\n", csv);
        }

        [TestMethod]
        public void EmptyValuesKeepTheirColumn()
        {
            Assert.AreEqual("A,B,C\r\n,,x\r\n", Write(new[] { "A", "B", "C" }, new[] { null, "", "x" }));
        }

        [TestMethod]
        public void NegativeNumbersAndFormulasAreNotAltered()
        {
            Assert.AreEqual("A,B\r\n-1.5,=1+1\r\n", Write(new[] { "A", "B" }, new[] { "-1.5", "=1+1" }));
        }

        [TestMethod]
        public void FormatsValuesIndependentOfCulture()
        {
            var date = new DateTime(2026, 2, 1, 13, 4, 5, 678);

            Assert.AreEqual("1234.5", CsvExporter.FormatValue(1234.5m));
            Assert.AreEqual("-1.5", CsvExporter.FormatValue(-1.5d));
            Assert.AreEqual("2026-02-01 13:04:05", CsvExporter.FormatValue(date));
            Assert.AreEqual("2026-02-01 13:04:05.678", CsvExporter.FormatValue(date, "yyyy-MM-dd HH:mm:ss.fff"));
            Assert.AreEqual("True", CsvExporter.FormatValue(true));
            Assert.AreEqual("", CsvExporter.FormatValue(null));
            Assert.AreEqual("", CsvExporter.FormatValue(DBNull.Value));
        }

        [TestMethod]
        public void FileIsUtf8WithByteOrderMarkAndKeepsAllCharacters()
        {
            var texts = new[] { "åäö", "Łódź", "Клиент", "عميل", "顧客" };
            var path = Path.GetTempFileName();
            try
            {
                CsvExporter.WriteFile(path, new[] { "A", "B", "C", "D", "E" }, new[] { texts });

                CollectionAssert.AreEqual(new byte[] { 0xEF, 0xBB, 0xBF }, File.ReadAllBytes(path).Take(3).ToArray());
                Assert.AreEqual("A,B,C,D,E\r\n" + string.Join(",", texts) + "\r\n", File.ReadAllText(path, Encoding.UTF8));
            }
            finally
            {
                File.Delete(path);
            }
        }

        private static string Write(string[] headers, params string[][] rows)
        {
            var writer = new StringWriter();
            CsvExporter.Write(writer, headers, rows);
            return writer.ToString();
        }
    }
}
