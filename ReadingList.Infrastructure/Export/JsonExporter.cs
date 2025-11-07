using System.Text.Json;
using ReadingList.Domain.Models;

namespace ReadingList.Infrastructure.Export
{
    public class JsonExporter
    {
        public async Task ExportAsync(IEnumerable<Book> books, string filePath, bool overwrite = false)
        {
            if (File.Exists(filePath) && !overwrite)
                throw new InvalidOperationException($"File {filePath} already exists. Set overwrite=true to overwrite it.");

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            using (var stream = File.Create(filePath))
            {
                await JsonSerializer.SerializeAsync(stream, books, options);
            }
        }
    }
}
