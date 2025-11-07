using ReadingList.Domain.Models;
using ReadingList.Domain.Enums;
using System.Text;
using System.Globalization;

namespace ReadingList.Infrastructure.Export
{
    public class CsvExporter
    {
        public async Task ExportAsync(IEnumerable<Book> books, string filePath, bool overwrite = false)
        {
            if (File.Exists(filePath) && !overwrite)
                throw new InvalidOperationException($"File {filePath} already exists. Set overwrite=true to overwrite it.");

            var sb = new StringBuilder();

            sb.AppendLine("Id,Title,Author,Year,Pages,Genre,Finished,Rating");

            foreach (var book in books)
            {
                var line = string.Join(",",
                    book.Id,
                    EscapeCsv(book.Title),
                    EscapeCsv(book.Author),
                    book.Year,
                    book.Pages,
                    book.Genre.ToString(),
                    book.Finished ? "yes" : "no",
                    book.Rating.ToString(CultureInfo.InvariantCulture)
                );

                sb.AppendLine(line);
            }

            await File.WriteAllTextAsync(filePath, sb.ToString());
        }

        private string EscapeCsv(string value)
        {
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }
    }
}
