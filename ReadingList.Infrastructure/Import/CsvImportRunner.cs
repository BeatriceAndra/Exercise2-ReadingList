using ReadingList.Domain.Common.Results;
using System.Collections.Concurrent;

namespace ReadingList.Infrastructure.Import
{
    public class CsvImportRunner
    {
        public async Task<IEnumerable<BookResult>> ParseFilesAsync(IEnumerable<string> filePaths)
        {
            var results = new ConcurrentBag<BookResult>();

            var tasks = filePaths.Select(file => Task.Run(() =>
            {
                foreach (var line in File.ReadLines(file).Skip(1))
                {
                    var book = CsvBookParser.ParseLine(line);
                    if (book == null)
                        results.Add(BookResult.Fail($"Malformed line in {file}: {line}"));
                    else
                        results.Add(BookResult.Ok(book));
                }
            }));

            await Task.WhenAll(tasks);

            return results;
        }
    }
}
